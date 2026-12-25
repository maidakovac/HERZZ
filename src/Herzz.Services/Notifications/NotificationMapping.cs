using System.Linq.Expressions;
using Herzz.Model.Notifications;
using Herzz.Services.Database;

namespace Herzz.Services.Notifications;

public static class NotificationMapping
{
    public static readonly Expression<Func<Notification, NotificationResponse>> ToResponse =
        notification => new NotificationResponse
        {
            Id = notification.Id,
            Title = notification.Title,
            Text = notification.Text,
            IsRead = notification.IsRead,
            CreatedAtUtc = notification.CreatedAtUtc,
            AppointmentId = notification.AppointmentId
        };

    public static readonly Func<Notification, NotificationResponse> Map = ToResponse.Compile();
}
