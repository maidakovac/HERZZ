using Herzz.Model.Enums;

namespace Herzz.Services.Appointments;

public static class CancellationPolicy
{
    /// <summary>Vraća razlog zbog kojeg otkazivanje nije moguće ili null ako je dozvoljeno.</summary>
    public static string? GetBlockReason(
        AppointmentStatusCode status, DateTime startsAtUtc, bool isAdmin, DateTime now)
    {
        if (status == AppointmentStatusCode.Cancelled)
        {
            return "Termin je već otkazan.";
        }

        if (!AppointmentStateMachine.CanMove(status, AppointmentStatusCode.Cancelled))
        {
            return "Završen termin se ne može otkazati.";
        }

        var deadline = startsAtUtc.AddHours(-BookingRules.CancellationDeadlineHours);
        return !isAdmin && now > deadline
            ? $"Termin se može otkazati najkasnije {BookingRules.CancellationDeadlineHours} sata prije početka. Obratite se salonu."
            : null;
    }
}
