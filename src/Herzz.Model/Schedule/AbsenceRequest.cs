using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Schedule;

public class AbsenceRequest : IValidatableObject
{
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }

    [Required(ErrorMessage = "Unesite razlog odsustva.")]
    [StringLength(200, MinimumLength = 3, ErrorMessage = "Razlog ima 3 do 200 znakova.")]
    public string Reason { get; init; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate == default)
        {
            yield return new ValidationResult("Odaberite početni datum.", [nameof(StartDate)]);
        }

        if (EndDate < StartDate)
        {
            yield return new ValidationResult("Krajnji datum ne može biti prije početnog.", [nameof(EndDate)]);
        }
    }
}
