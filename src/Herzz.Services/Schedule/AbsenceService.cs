using System.Linq.Expressions;
using Herzz.Model.Exceptions;
using Herzz.Model.Paging;
using Herzz.Model.Schedule;
using Herzz.Services.Appointments;
using Herzz.Services.Database;
using Herzz.Services.Paging;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Schedule;

public sealed class AbsenceService(HerzzDbContext db)
{
    private static readonly Expression<Func<EmployeeAbsence, AbsenceResponse>> ToResponse =
        absence => new AbsenceResponse
        {
            Id = absence.Id,
            StartDate = absence.StartDate,
            EndDate = absence.EndDate,
            Reason = absence.Reason
        };

    public Task<PagedResult<AbsenceResponse>> SearchAsync(
        int employeeId, PagedQuery paging, CancellationToken cancellationToken) =>
        db.EmployeeAbsences
            .Where(x => x.EmployeeId == employeeId)
            .OrderByDescending(x => x.StartDate)
            .Select(ToResponse)
            .ToPagedResultAsync(paging, cancellationToken);

    public async Task<AbsenceResponse> CreateAsync(
        int employeeId, AbsenceRequest request, CancellationToken cancellationToken)
    {
        if (!await db.Employees.AnyAsync(x => x.Id == employeeId, cancellationToken))
        {
            throw new NotFoundException("Radnica nije pronađena.");
        }

        var absence = new EmployeeAbsence { EmployeeId = employeeId };
        await ApplyAsync(absence, request, cancellationToken);
        db.EmployeeAbsences.Add(absence);
        await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(absence.Id, cancellationToken);
    }

    public async Task<AbsenceResponse> UpdateAsync(
        int employeeId, int id, AbsenceRequest request, CancellationToken cancellationToken)
    {
        var absence = await FindAsync(employeeId, id, cancellationToken);
        await ApplyAsync(absence, request, cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(int employeeId, int id, CancellationToken cancellationToken)
    {
        db.EmployeeAbsences.Remove(await FindAsync(employeeId, id, cancellationToken));
        await db.SaveChangesAsync(cancellationToken);
    }

    private Task<AbsenceResponse> GetAsync(int id, CancellationToken cancellationToken) =>
        db.EmployeeAbsences.Where(x => x.Id == id).Select(ToResponse).FirstAsync(cancellationToken);

    private async Task<EmployeeAbsence> FindAsync(int employeeId, int id, CancellationToken cancellationToken) =>
        await db.EmployeeAbsences.FirstOrDefaultAsync(
            x => x.Id == id && x.EmployeeId == employeeId, cancellationToken)
        ?? throw new NotFoundException("Odsustvo nije pronađeno.");

    private async Task ApplyAsync(EmployeeAbsence absence, AbsenceRequest request, CancellationToken cancellationToken)
    {
        var overlaps = await db.EmployeeAbsences.AnyAsync(
            x => x.EmployeeId == absence.EmployeeId
                && x.Id != absence.Id
                && x.StartDate <= request.EndDate
                && x.EndDate >= request.StartDate,
            cancellationToken);
        if (overlaps)
        {
            throw new BusinessException("Radnica već ima odsustvo u odabranom periodu.");
        }

        var from = SalonClock.ToUtc(request.StartDate, TimeOnly.MinValue);
        var to = SalonClock.ToUtc(request.EndDate.AddDays(1), TimeOnly.MinValue);
        var appointmentCount = await db.Appointments
            .Where(AppointmentFilters.IsActive)
            .CountAsync(
                x => x.EmployeeId == absence.EmployeeId && x.StartsAtUtc < to && x.EndsAtUtc > from,
                cancellationToken);
        if (appointmentCount > 0)
        {
            throw new BusinessException(
                $"Odsustvo nije moguće: broj aktivnih termina u tom periodu je {appointmentCount}. Prvo ih otkažite.");
        }

        absence.StartDate = request.StartDate;
        absence.EndDate = request.EndDate;
        absence.Reason = request.Reason.Trim();
    }
}
