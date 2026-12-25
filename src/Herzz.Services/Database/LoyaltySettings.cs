namespace Herzz.Services.Database;

public class LoyaltySettings
{
    public int Id { get; set; }

    /// <summary>Iznos u KM koji donosi jedan bod.</summary>
    public decimal AmountPerPoint { get; set; }
    public int PointsForDiscount { get; set; }
    public decimal DiscountPercent { get; set; }
    public DateTime UpdatedAtUtc { get; set; }

    public int UpdatedByUserId { get; set; }
    public User UpdatedByUser { get; set; } = null!;
}
