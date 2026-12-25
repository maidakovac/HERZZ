namespace Herzz.Model.Schedule;

/// <summary>Početak i kraj rada za jedan dan u sedmici, po lokalnom vremenu salona.</summary>
public sealed record WorkingDay
{
    public required DayOfWeek DayOfWeek { get; init; }
    public required TimeOnly StartsAt { get; init; }
    public required TimeOnly EndsAt { get; init; }
}
