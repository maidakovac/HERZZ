using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Appointments;

public class BookForClientRequest : BookAppointmentRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Odaberite klijenta.")]
    public int ClientId { get; init; }
}
