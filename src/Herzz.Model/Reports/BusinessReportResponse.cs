namespace Herzz.Model.Reports;

public sealed record BusinessReportResponse
{
    public required decimal TotalRevenue { get; init; }
    public required int AppointmentCount { get; init; }
    public required int CompletedCount { get; init; }
    public required int CancelledCount { get; init; }
    public required IReadOnlyList<RevenueItem> RevenueByCategory { get; init; }
    public required IReadOnlyList<RevenueItem> RevenueByService { get; init; }
    public required IReadOnlyList<RevenueItem> RevenueByEmployee { get; init; }
    public required IReadOnlyList<ServiceUsageItem> TopServices { get; init; }
}
