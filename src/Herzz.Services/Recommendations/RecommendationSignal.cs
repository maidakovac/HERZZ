namespace Herzz.Services.Recommendations;

/// <summary>Jedan razlog za preporuku: vrijednost od 0 do 1, njena težina i objašnjenje za klijenta.</summary>
internal sealed record RecommendationSignal(double Value, double Weight, string Explanation)
{
    public double Contribution => Value * Weight;
}
