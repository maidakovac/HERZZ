using System.ComponentModel.DataAnnotations;
using Herzz.Model.Constants;
using Herzz.Model.Users;

namespace Herzz.Model.Auth;

public class RegisterRequest : ProfileRequest
{
    [Required(ErrorMessage = "Unesite korisničko ime.")]
    [RegularExpression(ValidationPatterns.Username, ErrorMessage = ValidationPatterns.UsernameMessage)]
    public string Username { get; init; } = string.Empty;

    [Required(ErrorMessage = "Unesite lozinku.")]
    [RegularExpression(ValidationPatterns.Password, ErrorMessage = ValidationPatterns.PasswordMessage)]
    public string Password { get; init; } = string.Empty;

    [Required(ErrorMessage = "Potvrdite lozinku.")]
    [Compare(nameof(Password), ErrorMessage = "Lozinke se ne podudaraju.")]
    public string ConfirmPassword { get; init; } = string.Empty;
}
