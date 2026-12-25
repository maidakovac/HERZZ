using Herzz.Model.Crud;

namespace Herzz.Model.SalonServices;

public sealed record ServiceResponse : ICrudResponse
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required int DurationMinutes { get; init; }
    public required decimal Price { get; init; }
    public required bool IsActive { get; init; }
    public required int CategoryId { get; init; }
    public required string CategoryName { get; init; }
    public required int? ImageId { get; init; }
    public required double? AverageRating { get; init; }
    public required int ReviewCount { get; init; }
    public required bool IsInUse { get; init; }
}
