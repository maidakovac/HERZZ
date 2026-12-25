using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Appointments;

public class CancelAppointmentRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Odaberite razlog otkazivanja.")]
    public int CancellationReasonId { get; init; }

    [StringLength(500, ErrorMessage = "Napomena ima najviše 500 znakova.")]
    public string? Note { get; init; }
}
