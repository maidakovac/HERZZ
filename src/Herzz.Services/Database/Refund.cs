using Herzz.Model.Enums;

namespace Herzz.Services.Database;

public class Refund
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public RefundStatus Status { get; set; }
    public string? StripeRefundId { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public int PaymentId { get; set; }
    public Payment Payment { get; set; } = null!;

    public int RequestedByUserId { get; set; }
    public User RequestedByUser { get; set; } = null!;
}
