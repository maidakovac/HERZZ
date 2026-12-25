using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Reviews;

public class CreateReviewRequest : UpdateReviewRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Odaberite termin.")]
    public int AppointmentId { get; init; }
}
