namespace Herzz.Model.Appointments;

public sealed record StatusHistoryItem
{
    public required string StatusName { get; init; }
    public required DateTime ChangedAtUtc { get; init; }
    public required string ChangedByName { get; init; }
    public required string Note { get; init; }
}
