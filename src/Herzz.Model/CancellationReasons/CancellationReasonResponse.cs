using Herzz.Model.Crud;

namespace Herzz.Model.CancellationReasons;

public sealed record CancellationReasonResponse : ICrudResponse
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required bool IsNoShow { get; init; }
    public required bool IsInUse { get; init; }
}
