using System.ComponentModel.DataAnnotations;
using Herzz.Model.Constants;

namespace Herzz.Model.Users;

public class ProfileRequest
{
    [Required(ErrorMessage = "Unesite ime.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Ime ima 2 do 50 znakova.")]
    public string FirstName { get; init; } = string.Empty;

    [Required(ErrorMessage = "Unesite prezime.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Prezime ima 2 do 50 znakova.")]
    public string LastName { get; init; } = string.Empty;

    [Required(ErrorMessage = "Unesite email.")]
    [StringLength(200, ErrorMessage = "Email ima najviše 200 znakova.")]
    [RegularExpression(ValidationPatterns.Email, ErrorMessage = ValidationPatterns.EmailMessage)]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "Unesite telefon.")]
    [RegularExpression(ValidationPatterns.Phone, ErrorMessage = ValidationPatterns.PhoneMessage)]
    public string PhoneNumber { get; init; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Odaberite grad.")]
    public int CityId { get; init; }
}
