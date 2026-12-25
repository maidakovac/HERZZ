using Herzz.Model.Exceptions;
using Herzz.Model.Schedule;
using Herzz.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Schedule;

public sealed class EmployeeHoursService(HerzzDbContext db)
{
    public async Task<IReadOnlyList<WorkingDay>> GetAsync(int employeeId, CancellationToken cancellationToken)
    {
        await EnsureEmployeeExistsAsync(employeeId, cancellationToken);
        return await db.EmployeeWorkingHours
            .Where(x => x.EmployeeId == employeeId)
            .OrderBy(x => x.DayOfWeek)
            .Select(x => new WorkingDay { DayOfWeek = x.DayOfWeek, StartsAt = x.StartsAt, EndsAt = x.EndsAt })
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<WorkingDay>> UpdateAsync(
        int employeeId, WorkingHoursRequest request, CancellationToken cancellationToken)
    {
        await EnsureEmployeeExistsAsync(employeeId, cancellationToken);
        await EnsureWithinSalonHoursAsync(request, cancellationToken);

        var current = await db.EmployeeWorkingHours
            .Where(x => x.EmployeeId == employeeId)
            .ToListAsync(cancellationToken);
        db.EmployeeWorkingHours.RemoveRange(current);
        db.EmployeeWorkingHours.AddRange(request.Days.Select(day => new EmployeeWorkingHours
        {
            EmployeeId = employeeId,
            DayOfWeek = day.DayOfWeek,
            StartsAt = day.StartsAt,
            EndsAt = day.EndsAt
        }));
        await db.SaveChangesAsync(cancellationToken);

        return await GetAsync(employeeId, cancellationToken);
    }

    private async Task EnsureEmployeeExistsAsync(int employeeId, CancellationToken cancellationToken)
    {
        if (!await db.Employees.AnyAsync(x => x.Id == employeeId, cancellationToken))
        {
            throw new NotFoundException("Radnica nije pronađena.");
        }
    }

    private async Task EnsureWithinSalonHoursAsync(WorkingHoursRequest request, CancellationToken cancellationToken)
    {
        var salonHours = await db.SalonWorkingHours.ToDictionaryAsync(x => x.DayOfWeek, cancellationToken);
        var isOutside = request.Days.Any(day =>
            !salonHours.TryGetValue(day.DayOfWeek, out var salonDay)
            || day.StartsAt < salonDay.OpensAt
            || day.EndsAt > salonDay.ClosesAt);

        if (isOutside)
        {
            throw new FieldValidationException(
                nameof(request.Days), "Smjena radnice mora biti unutar radnog vremena salona.");
        }
    }
}
