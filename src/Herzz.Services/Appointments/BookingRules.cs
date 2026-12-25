namespace Herzz.Services.Appointments;

public static class BookingRules
{
    public const int CancellationDeadlineHours = 24;
    public const int BookingHorizonDays = 90;
    public static readonly TimeSpan SlotStep = TimeSpan.FromMinutes(30);
}
