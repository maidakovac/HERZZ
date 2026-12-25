namespace Herzz.Services.Recommendations;

/// <summary>Podaci o usluzi na nivou cijelog salona.</summary>
internal sealed record ServiceStatistics(int CompletedCount, decimal Revenue, double? AverageRating);
