using Herzz.Services.Database;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Herzz.Services.Notifications;

/// <summary>Svaku novu obavijest nakon snimanja odmah šalje njenom vlasniku, bez obzira na to koji ju je servis dodao.</summary>
public sealed class NotificationPushInterceptor(
    IHubContext<NotificationHub> hub, ILogger<NotificationPushInterceptor> logger) : SaveChangesInterceptor
{
    private List<Notification> _added = [];

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        _added = eventData.Context!.ChangeTracker.Entries<Notification>()
            .Where(x => x.State == EntityState.Added)
            .Select(x => x.Entity)
            .ToList();
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
    {
        foreach (var notification in _added)
        {
            try
            {
                await hub.Clients.User(notification.UserId.ToString())
                    .SendAsync(NotificationHub.ReceivedEvent, NotificationMapping.Map(notification), cancellationToken);
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                logger.LogWarning(exception, "Obavijest {NotificationId} nije poslana uživo", notification.Id);
            }
        }

        _added = [];
        return await base.SavedChangesAsync(eventData, result, cancellationToken);
    }
}
