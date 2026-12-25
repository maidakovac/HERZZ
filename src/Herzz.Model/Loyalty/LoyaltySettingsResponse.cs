namespace Herzz.Model.Loyalty;

public sealed record LoyaltySettingsResponse
{
    public required decimal AmountPerPoint { get; init; }
    public required int PointsForDiscount { get; init; }
    public required decimal DiscountPercent { get; init; }
    public required DateTime UpdatedAtUtc { get; init; }
    public required string UpdatedByName { get; init; }
}
