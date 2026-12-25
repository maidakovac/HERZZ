namespace Herzz.Model.Clients;

public sealed record ClientResponse
{
    public required int Id { get; init; }
    public required string FullName { get; init; }
    public required string Email { get; init; }
    public required string PhoneNumber { get; init; }
    public required int? ImageId { get; init; }
    public required bool IsBlocked { get; init; }
    public required int CancelledCount { get; init; }
    public required int NoShowCount { get; init; }
}
