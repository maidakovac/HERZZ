using System.ComponentModel.DataAnnotations;
using Herzz.Model.Constants;

namespace Herzz.Model.Employees;

public class EmployeeRequest
{
    [Required(ErrorMessage = "Unesite ime.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Ime ima 2 do 50 znakova.")]
    public string FirstName { get; init; } = string.Empty;

    [Required(ErrorMessage = "Unesite prezime.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Prezime ima 2 do 50 znakova.")]
    public string LastName { get; init; } = string.Empty;

    [Required(ErrorMessage = "Unesite telefon.")]
    [RegularExpression(ValidationPatterns.Phone, ErrorMessage = ValidationPatterns.PhoneMessage)]
    public string PhoneNumber { get; init; } = string.Empty;

    [Required(ErrorMessage = "Unesite biografiju.")]
    [StringLength(1000, ErrorMessage = "Biografija ima najviše 1000 znakova.")]
    public string Biography { get; init; } = string.Empty;

    public bool IsActive { get; init; }

    [Required(ErrorMessage = "Odaberite najmanje jednu uslugu.")]
    [MinLength(1, ErrorMessage = "Odaberite najmanje jednu uslugu.")]
    public List<int> ServiceIds { get; init; } = [];
}
