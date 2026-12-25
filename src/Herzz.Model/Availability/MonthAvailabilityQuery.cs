using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Availability;

public class MonthAvailabilityQuery
{
    [Range(1, int.MaxValue, ErrorMessage = "Odaberite uslugu.")]
    public int ServiceId { get; init; }

    [Range(1, int.MaxValue, ErrorMessage = "Odaberite radnicu.")]
    public int EmployeeId { get; init; }

    [Range(2020, 2100, ErrorMessage = "Godina mora biti između 2020 i 2100.")]
    public int Year { get; init; }

    [Range(1, 12, ErrorMessage = "Mjesec mora biti između 1 i 12.")]
    public int Month { get; init; }
}
