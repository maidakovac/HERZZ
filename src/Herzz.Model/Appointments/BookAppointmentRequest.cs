using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Appointments;

public class BookAppointmentRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Odaberite uslugu.")]
    public int ServiceId { get; init; }

    [Range(1, int.MaxValue, ErrorMessage = "Odaberite radnicu.")]
    public int EmployeeId { get; init; }

    [Required(ErrorMessage = "Odaberite termin.")]
    public DateTimeOffset? StartsAt { get; init; }

    public bool UseLoyaltyDiscount { get; init; }
}
