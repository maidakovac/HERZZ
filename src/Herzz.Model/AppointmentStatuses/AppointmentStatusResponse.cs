using Herzz.Model.Enums;

namespace Herzz.Model.AppointmentStatuses;

public sealed record AppointmentStatusResponse
{
    public required AppointmentStatusCode Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
}
