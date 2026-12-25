using Herzz.Model.Crud;

namespace Herzz.Model.Employees;

public sealed record EmployeeResponse : ICrudResponse
{
    public required int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }

    /// <summary>Vidi ga samo administrator.</summary>
    public required string? PhoneNumber { get; init; }
    public required string Biography { get; init; }
    public required bool IsActive { get; init; }
    public required int? ImageId { get; init; }
    public required IReadOnlyList<EmployeeServiceItem> Services { get; init; }
    public required bool IsInUse { get; init; }
}
