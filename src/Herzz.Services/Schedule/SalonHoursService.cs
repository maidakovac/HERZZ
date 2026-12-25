using Herzz.Model.Schedule;
using Herzz.Services.Auth;
using Herzz.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Schedule;

public sealed class SalonHoursService(HerzzDbContext db, CurrentUser currentUser)
{
    public async Task<IReadOnlyList<WorkingDay>> GetAsync(CancellationToken cancellationToken) =>
        await db.SalonWorkingHours
            .OrderBy(x => x.DayOfWeek)
            .Select(x => new WorkingDay { DayOfWeek = x.DayOfWeek, StartsAt = x.OpensAt, EndsAt = x.ClosesAt })
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<WorkingDay>> UpdateAsync(
        WorkingHoursRequest request, CancellationToken cancellationToken)
    {
        var userId = currentUser.Id;
        db.SalonWorkingHours.RemoveRange(await db.SalonWorkingHours.ToListAsync(cancellationToken));
        db.SalonWorkingHours.AddRange(request.Days.Select(day => new SalonWorkingHours
        {
            DayOfWeek = day.DayOfWeek,
            OpensAt = day.StartsAt,
            ClosesAt = day.EndsAt,
            UpdatedByUserId = userId
        }));
        await db.SaveChangesAsync(cancellationToken);

        return await GetAsync(cancellationToken);
    }
}
