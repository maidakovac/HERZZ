namespace Herzz.Model.Appointments;

public sealed record AppointmentDetailsResponse(
    AppointmentResponse Appointment, IReadOnlyList<StatusHistoryItem> StatusHistory);
