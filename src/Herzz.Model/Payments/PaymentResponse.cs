using Herzz.Model.Enums;

namespace Herzz.Model.Payments;

public sealed record PaymentResponse
{
    public required int Id { get; init; }
    public required int AppointmentId { get; init; }
    public required string ClientName { get; init; }
    public required string ServiceName { get; init; }
    public required DateTime AppointmentStartsAtUtc { get; init; }
    public required decimal Amount { get; init; }
    public required string Currency { get; init; }
    public required PaymentStatus Status { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required DateTime? PaidAtUtc { get; init; }
    public required decimal? RefundAmount { get; init; }
    public required RefundStatus? RefundStatus { get; init; }
}
