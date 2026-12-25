using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Availability;

public class DayAvailabilityQuery
{
    [Range(1, int.MaxValue, ErrorMessage = "Odaberite uslugu.")]
    public int ServiceId { get; init; }

    [Range(1, int.MaxValue, ErrorMessage = "Odaberite radnicu.")]
    public int EmployeeId { get; init; }

    [Required(ErrorMessage = "Odaberite datum.")]
    public DateOnly? Date { get; init; }
}
