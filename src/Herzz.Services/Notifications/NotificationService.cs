using Herzz.Model.Exceptions;
using Herzz.Model.Notifications;
using Herzz.Model.Paging;
using Herzz.Services.Auth;
using Herzz.Services.Database;
using Herzz.Services.Paging;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Notifications;

public sealed class NotificationService(HerzzDbContext db, CurrentUser currentUser)
{
    public Task<PagedResult<NotificationResponse>> SearchAsync(
        NotificationSearch search, CancellationToken cancellationToken)
    {
        var query = OnlyMine();
        if (search.IsRead is not null)
        {
            query = query.Where(x => x.IsRead == search.IsRead);
        }

        return query
            .OrderByDescending(x => x.Id)
            .Select(NotificationMapping.ToResponse)
            .ToPagedResultAsync(search, cancellationToken);
    }

    public async Task<UnreadCountResponse> GetUnreadCountAsync(CancellationToken cancellationToken) =>
        new(await OnlyMine().CountAsync(x => !x.IsRead, cancellationToken));

    public async Task MarkAsReadAsync(int id, CancellationToken cancellationToken)
    {
        var updated = await OnlyMine()
            .Where(x => x.Id == id)
            .ExecuteUpdateAsync(x => x.SetProperty(notification => notification.IsRead, true), cancellationToken);
        if (updated == 0)
        {
            throw new NotFoundException("Obavijest nije pronađena.");
        }
    }

    public Task MarkAllAsReadAsync(CancellationToken cancellationToken) =>
        OnlyMine()
            .Where(x => !x.IsRead)
            .ExecuteUpdateAsync(x => x.SetProperty(notification => notification.IsRead, true), cancellationToken);

    private IQueryable<Notification> OnlyMine()
    {
        var userId = currentUser.Id;
        return db.Notifications.Where(x => x.UserId == userId);
    }
}
