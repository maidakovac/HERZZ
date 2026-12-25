using Herzz.Model.Enums;

namespace Herzz.Services.Database;

public class Appointment
{
    public int Id { get; set; }
    public DateTime StartsAtUtc { get; set; }
    public DateTime EndsAtUtc { get; set; }

    /// <summary>Cijena usluge u trenutku rezervacije.</summary>
    public decimal Price { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal AmountDue => Price - DiscountAmount;

    public string? CancellationNote { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? ReminderSentAtUtc { get; set; }
    public byte[] RowVersion { get; set; } = [];

    public int ClientId { get; set; }
    public User Client { get; set; } = null!;

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;

    public AppointmentStatusCode StatusId { get; set; }
    public AppointmentStatus Status { get; set; } = null!;

    public int? CancellationReasonId { get; set; }
    public CancellationReason? CancellationReason { get; set; }

    public Review? Review { get; set; }
    public ICollection<AppointmentStatusHistoryEntry> StatusHistory { get; set; } = [];
    public ICollection<Payment> Payments { get; set; } = [];
}
