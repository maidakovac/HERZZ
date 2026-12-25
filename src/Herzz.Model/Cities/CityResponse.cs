using Herzz.Model.Crud;

namespace Herzz.Model.Cities;

public sealed record CityResponse : ICrudResponse
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required bool IsInUse { get; init; }
}
