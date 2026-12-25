namespace Herzz.Model.Blacklist;

public sealed record BlacklistEntryResponse
{
    public required int Id { get; init; }
    public required int ClientId { get; init; }
    public required string ClientName { get; init; }
    public required string Reason { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required string CreatedByName { get; init; }
    public required DateTime? RemovedAtUtc { get; init; }
    public required string? RemovedByName { get; init; }
}
