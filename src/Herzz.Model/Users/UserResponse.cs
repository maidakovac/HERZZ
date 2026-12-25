namespace Herzz.Model.Users;

public sealed record UserResponse
{
    public required int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Username { get; init; }
    public required string Email { get; init; }
    public required string PhoneNumber { get; init; }
    public required int CityId { get; init; }
    public required string CityName { get; init; }
    public required int? ImageId { get; init; }
    public required IReadOnlyList<string> Roles { get; init; }
}
