using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Cities;

public class CityRequest
{
    [Required(ErrorMessage = "Unesite naziv grada.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Naziv ima 2 do 100 znakova.")]
    public string Name { get; init; } = string.Empty;
}
