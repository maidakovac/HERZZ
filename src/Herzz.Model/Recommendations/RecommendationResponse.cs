namespace Herzz.Model.Recommendations;

public sealed record RecommendationResponse
{
    public required int ServiceId { get; init; }
    public required string ServiceName { get; init; }
    public required string CategoryName { get; init; }
    public required int DurationMinutes { get; init; }
    public required decimal Price { get; init; }
    public required int? ImageId { get; init; }
    public required double Score { get; init; }
    public required string Explanation { get; init; }
}
