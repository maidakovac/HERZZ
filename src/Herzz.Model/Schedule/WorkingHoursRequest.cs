using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Schedule;

/// <summary>Cijela radna sedmica. Dan koji nije naveden je neradni.</summary>
public class WorkingHoursRequest : IValidatableObject
{
    [Required(ErrorMessage = "Unesite radne dane.")]
    public List<WorkingDay> Days { get; init; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Days.Select(x => x.DayOfWeek).Distinct().Count() != Days.Count)
        {
            yield return new ValidationResult("Svaki dan se može unijeti samo jednom.", [nameof(Days)]);
        }

        if (Days.Any(x => !Enum.IsDefined(x.DayOfWeek)))
        {
            yield return new ValidationResult("Odaberite ispravan dan u sedmici.", [nameof(Days)]);
        }

        if (Days.Any(x => x.EndsAt <= x.StartsAt))
        {
            yield return new ValidationResult("Kraj radnog vremena mora biti nakon početka.", [nameof(Days)]);
        }
    }
}
