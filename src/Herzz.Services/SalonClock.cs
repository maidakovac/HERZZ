using System.Globalization;

namespace Herzz.Services;

/// <summary>Jedino mjesto za prelaz između lokalnog vremena salona i UTC vremena u bazi.</summary>
public static class SalonClock
{
    private static readonly TimeZoneInfo TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Sarajevo");

    public static DateTime ToUtc(DateOnly date, TimeOnly time) =>
        TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(time), TimeZone);

    public static DateOnly LocalDate(DateTime utc) => DateOnly.FromDateTime(ToLocal(utc));

    public static string Format(DateTime utc) =>
        ToLocal(utc).ToString("dd.MM.yyyy. 'u' HH:mm", CultureInfo.InvariantCulture);

    private static DateTime ToLocal(DateTime utc) => TimeZoneInfo.ConvertTimeFromUtc(utc, TimeZone);
}
