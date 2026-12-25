using Herzz.Model.Enums;

namespace Herzz.Model.Loyalty;

public sealed record LoyaltyTransactionResponse
{
    public required int Id { get; init; }
    public required int Points { get; init; }
    public required LoyaltyTransactionType Type { get; init; }
    public required string ServiceName { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
}
