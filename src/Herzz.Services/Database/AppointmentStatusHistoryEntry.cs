using Herzz.Model.Enums;

namespace Herzz.Services.Database;

public class AppointmentStatusHistoryEntry
{
    public int Id { get; set; }
    public DateTime ChangedAtUtc { get; set; }
    public string Note { get; set; } = string.Empty;

    public int AppointmentId { get; set; }
    public Appointment Appointment { get; set; } = null!;

    public AppointmentStatusCode StatusId { get; set; }
    public AppointmentStatus Status { get; set; } = null!;

    public int ChangedByUserId { get; set; }
    public User ChangedByUser { get; set; } = null!;
}
