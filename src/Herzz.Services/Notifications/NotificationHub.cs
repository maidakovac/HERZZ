using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Herzz.Services.Notifications;

/// <summary>Server šalje obavijest samo njenom vlasniku. Klijenti ne mogu slati poruke.</summary>
[Authorize]
public sealed class NotificationHub : Hub
{
    public const string Path = "/hubs/notifications";
    public const string ReceivedEvent = "notificationReceived";
}
