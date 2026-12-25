namespace Herzz.Services.Payments;

public sealed record CheckoutSession
{
    public required string Id { get; init; }
    public required string? Url { get; init; }
    public required bool IsPaid { get; init; }
    public required bool IsExpired { get; init; }
    public required decimal PaidAmount { get; init; }
    public required string? PaymentIntentId { get; init; }
}
