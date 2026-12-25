using Herzz.Model.Enums;
using Herzz.Model.Exceptions;
using Herzz.Services.Database;

namespace Herzz.Services.Appointments;

/// <summary>Jedino mjesto koje mijenja status termina i upisuje ko je i kada to uradio.</summary>
public static class AppointmentStateMachine
{
    private static readonly Dictionary<AppointmentStatusCode, AppointmentStatusCode[]> AllowedTransitions = new()
    {
        [AppointmentStatusCode.Created] = [AppointmentStatusCode.Confirmed, AppointmentStatusCode.Cancelled],
        [AppointmentStatusCode.Confirmed] = [AppointmentStatusCode.Paid, AppointmentStatusCode.Cancelled],
        [AppointmentStatusCode.Paid] = [AppointmentStatusCode.Completed, AppointmentStatusCode.Cancelled],
        [AppointmentStatusCode.Cancelled] = [],
        [AppointmentStatusCode.Completed] = []
    };

    public static bool CanMove(AppointmentStatusCode from, AppointmentStatusCode to) =>
        Array.IndexOf(AllowedTransitions[from], to) >= 0;

    public static void Start(Appointment appointment, int userId, DateTime now)
    {
        appointment.StatusId = AppointmentStatusCode.Created;
        AddHistory(appointment, userId, now, "Rezervacija je kreirana.");
    }

    public static void Move(
        Appointment appointment, AppointmentStatusCode status, int userId, DateTime now, string note)
    {
        if (!CanMove(appointment.StatusId, status))
        {
            throw new BusinessException("Ova promjena nije dozvoljena za trenutni status termina.");
        }

        appointment.StatusId = status;
        AddHistory(appointment, userId, now, note);
    }

    public static void AddHistory(Appointment appointment, int userId, DateTime now, string note) =>
        appointment.StatusHistory.Add(new AppointmentStatusHistoryEntry
        {
            StatusId = appointment.StatusId,
            ChangedByUserId = userId,
            ChangedAtUtc = now,
            Note = note
        });
}
