using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Appointments;

public class RescheduleAppointmentRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Odaberite radnicu.")]
    public int EmployeeId { get; init; }

    [Required(ErrorMessage = "Odaberite termin.")]
    public DateTimeOffset? StartsAt { get; init; }
}
