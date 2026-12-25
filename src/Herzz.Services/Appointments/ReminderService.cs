using Herzz.Model.Enums;
using Herzz.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Appointments;

/// <summary>Podsjetnik 24 sata prije termina. Termini rezervisani kasnije od toga ga ne dobijaju.</summary>
public sealed class ReminderService(HerzzDbContext db, AppointmentNotifier notifier)
{
    private const int HoursBefore = 24;
    private const string Title = "Podsjetnik na termin";

    public async Task SendDueAsync(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var limit = now.AddHours(HoursBefore);
        var appointments = await db.Appointments
            .Include(x => x.Client)
            .Include(x => x.Employee)
            .Include(x => x.Service)
            .Where(x => x.StatusId == AppointmentStatusCode.Confirmed || x.StatusId == AppointmentStatusCode.Paid)
            .Where(x => x.ReminderSentAtUtc == null && x.StartsAtUtc > now && x.StartsAtUtc <= limit)
            .Where(x => x.CreatedAtUtc <= x.StartsAtUtc.AddHours(-HoursBefore))
            .ToListAsync(cancellationToken);
        if (appointments.Count == 0)
        {
            return;
        }

        foreach (var appointment in appointments)
        {
            appointment.ReminderSentAtUtc = now;
            notifier.NotifyClient(appointment, Title,
                $"Očekujemo Vas {SalonClock.Format(appointment.StartsAtUtc)} za uslugu {appointment.Service.Name}.");
        }

        await db.SaveChangesAsync(cancellationToken);

        foreach (var appointment in appointments)
        {
            await notifier.SendEmailAsync(appointment, Title, cancellationToken);
        }
    }
}
