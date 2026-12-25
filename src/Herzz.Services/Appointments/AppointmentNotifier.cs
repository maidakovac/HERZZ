using Herzz.Model.Constants;
using Herzz.Services.Database;
using Herzz.Services.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Herzz.Services.Appointments;

/// <summary>Obavijesti o terminu u aplikaciji i putem emaila.</summary>
public sealed class AppointmentNotifier(
    HerzzDbContext db, IEmailPublisher emailPublisher, ILogger<AppointmentNotifier> logger)
{
    /// <summary>Dodaje obavijest klijentu. Snima servis koji je pozvao metodu.</summary>
    public void NotifyClient(Appointment appointment, string title, string text) =>
        db.Notifications.Add(Create(appointment, appointment.ClientId, title, text));

    /// <summary>Dodaje obavijest svim administratorima. Snima servis koji je pozvao metodu.</summary>
    public async Task NotifyAdminsAsync(
        Appointment appointment, string title, string text, CancellationToken cancellationToken)
    {
        var adminIds = await db.UserRoles
            .Where(x => x.Role.Name == RoleNames.Admin)
            .Select(x => x.UserId)
            .ToListAsync(cancellationToken);
        db.Notifications.AddRange(adminIds.Select(id => Create(appointment, id, title, text)));
    }

    /// <summary>
    /// Šalje se nakon snimanja. Ako RabbitMQ nije dostupan, promjena termina ostaje važeća, a greška se bilježi.
    /// </summary>
    public async Task SendEmailAsync(
        Appointment appointment, string title, CancellationToken cancellationToken)
    {
        try
        {
            var statusName = await db.AppointmentStatuses
                .Where(x => x.Id == appointment.StatusId)
                .Select(x => x.Name)
                .FirstAsync(cancellationToken);
            await emailPublisher.PublishAsync(
                EmailTemplates.Appointment(appointment, title, statusName), cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError(exception, "Email \"{Title}\" za termin {AppointmentId} nije predat RabbitMQ-u",
                title, appointment.Id);
        }
    }

    private static Notification Create(Appointment appointment, int userId, string title, string text) => new()
    {
        UserId = userId,
        Appointment = appointment,
        Title = title,
        Text = text,
        CreatedAtUtc = DateTime.UtcNow
    };
}
