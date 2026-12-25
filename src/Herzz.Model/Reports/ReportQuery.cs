using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Reports;

public class ReportQuery : IValidatableObject
{
    [Required(ErrorMessage = "Odaberite početni datum.")]
    public DateOnly? DateFrom { get; init; }

    [Required(ErrorMessage = "Odaberite krajnji datum.")]
    public DateOnly? DateTo { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateTo < DateFrom)
        {
            yield return new ValidationResult("Krajnji datum ne može biti prije početnog.", [nameof(DateTo)]);
        }
    }
}
