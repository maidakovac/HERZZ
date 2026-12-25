using Herzz.Model.Availability;
using Herzz.Model.Enums;
using Herzz.Model.Exceptions;
using Herzz.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Appointments;

public sealed class AvailabilityService(HerzzDbContext db)
{
    public async Task<IReadOnlyList<DayAvailability>> GetDaysAsync(
        MonthAvailabilityQuery query, CancellationToken cancellationToken)
    {
        var firstDay = new DateOnly(query.Year, query.Month, 1);
        var dayCount = DateTime.DaysInMonth(query.Year, query.Month);
        var calendar = await LoadCalendarAsync(
            query.ServiceId, query.EmployeeId, firstDay, firstDay.AddDays(dayCount - 1), null, cancellationToken);

        return [.. Enumerable.Range(0, dayCount)
            .Select(firstDay.AddDays)
            .Select(date => new DayAvailability(date, calendar.GetSlots(date).Any(x => x.IsAvailable)))];
    }

    public async Task<IReadOnlyList<TimeSlot>> GetSlotsAsync(
        DayAvailabilityQuery query, CancellationToken cancellationToken)
    {
        var date = query.Date!.Value;
        var calendar = await LoadCalendarAsync(
            query.ServiceId, query.EmployeeId, date, date, null, cancellationToken);
        return [.. calendar.GetSlots(date)];
    }

    /// <summary>Isto pravilo kao u kalendaru, pa klijent ne može zaobići zauzet termin direktnim pozivom API-ja.</summary>
    public async Task EnsureAvailableAsync(
        int serviceId, int employeeId, DateTime startsAtUtc, int? ignoredAppointmentId, CancellationToken cancellationToken)
    {
        var date = SalonClock.LocalDate(startsAtUtc);
        var calendar = await LoadCalendarAsync(
            serviceId, employeeId, date, date, ignoredAppointmentId, cancellationToken);

        if (!calendar.GetSlots(date).Any(x => x.StartsAtUtc == startsAtUtc && x.IsAvailable))
        {
            throw new BusinessException("Odabrani termin nije slobodan. Odaberite drugi termin.");
        }
    }

    private async Task<EmployeeCalendar> LoadCalendarAsync(
        int serviceId, int employeeId, DateOnly from, DateOnly to, int? ignoredAppointmentId,
        CancellationToken cancellationToken)
    {
        var durationMinutes = await db.EmployeeServices
            .Where(x => x.ServiceId == serviceId && x.Service.IsActive)
            .Where(x => x.EmployeeId == employeeId && x.Employee.IsActive)
            .Select(x => (int?)x.Service.DurationMinutes)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new BusinessException("Odabrana radnica trenutno ne pruža ovu uslugu.");

        var hours = await db.EmployeeWorkingHours
            .Where(x => x.EmployeeId == employeeId)
            .Join(db.SalonWorkingHours, x => x.DayOfWeek, x => x.DayOfWeek,
                (shift, salon) => new { shift.DayOfWeek, shift.StartsAt, shift.EndsAt, salon.OpensAt, salon.ClosesAt })
            .ToListAsync(cancellationToken);
        var shifts = hours.ToDictionary(
            x => x.DayOfWeek,
            x => (Start: x.StartsAt > x.OpensAt ? x.StartsAt : x.OpensAt, End: x.EndsAt < x.ClosesAt ? x.EndsAt : x.ClosesAt));

        var absences = await db.EmployeeAbsences
            .Where(x => x.EmployeeId == employeeId && x.StartDate <= to && x.EndDate >= from)
            .Select(x => new { x.StartDate, x.EndDate })
            .ToListAsync(cancellationToken);

        var fromUtc = SalonClock.ToUtc(from, TimeOnly.MinValue);
        var toUtc = SalonClock.ToUtc(to.AddDays(1), TimeOnly.MinValue);
        var appointments = await db.Appointments
            .Where(x => x.EmployeeId == employeeId && x.StatusId != AppointmentStatusCode.Cancelled)
            .Where(x => x.StartsAtUtc < toUtc && x.EndsAtUtc > fromUtc && x.Id != ignoredAppointmentId)
            .Select(x => new { x.StartsAtUtc, x.EndsAtUtc })
            .ToListAsync(cancellationToken);

        return new EmployeeCalendar(
            shifts,
            [.. absences.Select(x => (x.StartDate, x.EndDate))],
            [.. appointments.Select(x => (x.StartsAtUtc, x.EndsAtUtc))],
            TimeSpan.FromMinutes(durationMinutes),
            DateTime.UtcNow);
    }
}
