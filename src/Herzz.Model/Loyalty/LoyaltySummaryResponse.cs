namespace Herzz.Model.Loyalty;

public sealed record LoyaltySummaryResponse
{
    public required int Balance { get; init; }
    public required int PointsForDiscount { get; init; }
    public required decimal DiscountPercent { get; init; }
    public required decimal AmountPerPoint { get; init; }
    public bool CanUseDiscount => Balance >= PointsForDiscount;
    public int MissingPoints => Math.Max(0, PointsForDiscount - Balance);
}
