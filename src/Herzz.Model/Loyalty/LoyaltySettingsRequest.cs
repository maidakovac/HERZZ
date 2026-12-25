using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Loyalty;

public class LoyaltySettingsRequest
{
    [Range(0.5, 1000.0, ErrorMessage = "Iznos za jedan bod mora biti između 0,50 i 1000 KM.")]
    public decimal AmountPerPoint { get; init; }

    [Range(1, 100000, ErrorMessage = "Broj bodova za popust mora biti između 1 i 100000.")]
    public int PointsForDiscount { get; init; }

    [Range(1.0, 90.0, ErrorMessage = "Popust mora biti između 1 i 90 %.")]
    public decimal DiscountPercent { get; init; }
}
