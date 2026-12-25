using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Reviews;

public class UpdateReviewRequest
{
    [Range(1, 5, ErrorMessage = "Odaberite ocjenu od 1 do 5.")]
    public int Rating { get; init; }

    [StringLength(1000, ErrorMessage = "Komentar ima najviše 1000 znakova.")]
    public string? Comment { get; init; }
}
