using Herzz.Model.Enums;

namespace Herzz.Model.Appointments;

public sealed record AppointmentResponse
{
    public required int Id { get; init; }
    public required int ClientId { get; init; }
    public required string ClientName { get; init; }
    public required int EmployeeId { get; init; }
    public required string EmployeeName { get; init; }
    public required int ServiceId { get; init; }
    public required string ServiceName { get; init; }
    public required int? ServiceImageId { get; init; }
    public required DateTime StartsAtUtc { get; init; }
    public required DateTime EndsAtUtc { get; init; }
    public required AppointmentStatusCode StatusId { get; init; }
    public required string StatusName { get; init; }
    public required decimal Price { get; init; }
    public required decimal DiscountAmount { get; init; }
    public required decimal AmountDue { get; init; }
    public required bool IsPaid { get; init; }
    public required RefundStatus? RefundStatus { get; init; }
    public required string? CancellationReasonName { get; init; }
    public required string? CancellationNote { get; init; }
    public required DateTime CreatedAtUtc { get; init; }

    /// <summary>Zašto prijavljeni korisnik ne može otkazati termin; null ako može.</summary>
    public string? CancelBlockReason { get; init; }

    /// <summary>Termin je potvrđen, nije plaćen i nije počeo.</summary>
    public bool CanPay { get; init; }

    public required bool HasReview { get; init; }
    public bool CanReview => StatusId == AppointmentStatusCode.Completed && !HasReview;
}
