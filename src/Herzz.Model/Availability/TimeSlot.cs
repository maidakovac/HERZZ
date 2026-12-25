namespace Herzz.Model.Availability;

/// <summary>LocalTime je vrijeme za prikaz, a StartsAtUtc se šalje pri rezervaciji.</summary>
public sealed record TimeSlot(DateTime StartsAtUtc, TimeOnly LocalTime, bool IsAvailable);
