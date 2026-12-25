using Herzz.Model.Crud;

namespace Herzz.Model.ServiceCategories;

public sealed record ServiceCategoryResponse : ICrudResponse
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required bool IsInUse { get; init; }
}
