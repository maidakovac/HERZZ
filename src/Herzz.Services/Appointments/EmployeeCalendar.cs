using Herzz.Model.Availability;

namespace Herzz.Services.Appointments;

/// <summary>Računa slobodne i zauzete termine iz već učitanog rasporeda jedne radnice.</summary>
internal sealed class EmployeeCalendar(
    IReadOnlyDictionary<DayOfWeek, (TimeOnly Start, TimeOnly End)> shifts,
    IReadOnlyList<(DateOnly Start, DateOnly End)> absences,
    IReadOnlyList<(DateTime Start, DateTime End)> busyPeriods,
    TimeSpan serviceDuration,
    DateTime now)
{
    public IEnumerable<TimeSlot> GetSlots(DateOnly date)
    {
        if (!shifts.TryGetValue(date.DayOfWeek, out var shift)
            || absences.Any(x => x.Start <= date && x.End >= date))
        {
            yield break;
        }

        var lastStart = shift.End.ToTimeSpan() - serviceDuration;
        for (var time = shift.Start.ToTimeSpan(); time <= lastStart; time += BookingRules.SlotStep)
        {
            var localTime = TimeOnly.FromTimeSpan(time);
            var start = SalonClock.ToUtc(date, localTime);
            yield return new TimeSlot(start, localTime, IsFree(start, start + serviceDuration));
        }
    }

    private bool IsFree(DateTime start, DateTime end) =>
        start > now
        && start <= now.AddDays(BookingRules.BookingHorizonDays)
        && !busyPeriods.Any(x => x.Start < end && x.End > start);
}
