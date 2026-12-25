namespace Herzz.Model.Reviews;

public sealed record ReviewResponse
{
    public required int Id { get; init; }
    public required int AppointmentId { get; init; }

    /// <summary>Drugi klijenti vide samo ime i prvo slovo prezimena.</summary>
    public required string ClientName { get; init; }
    public required string ServiceName { get; init; }
    public required string EmployeeName { get; init; }
    public required int Rating { get; init; }
    public required string? Comment { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required bool IsMine { get; init; }
}
