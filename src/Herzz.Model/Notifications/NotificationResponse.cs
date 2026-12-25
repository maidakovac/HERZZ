namespace Herzz.Model.Notifications;

public sealed record NotificationResponse
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required string Text { get; init; }
    public required bool IsRead { get; init; }
    public required DateTime CreatedAtUtc { get; init; }
    public required int? AppointmentId { get; init; }
}
