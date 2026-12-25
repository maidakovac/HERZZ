using System.ComponentModel.DataAnnotations;
using Herzz.Model.Constants;

namespace Herzz.Model.Users;

public class ChangePasswordRequest
{
    [Required(ErrorMessage = "Unesite trenutnu lozinku.")]
    public string CurrentPassword { get; init; } = string.Empty;

    [Required(ErrorMessage = "Unesite novu lozinku.")]
    [RegularExpression(ValidationPatterns.Password, ErrorMessage = ValidationPatterns.PasswordMessage)]
    public string NewPassword { get; init; } = string.Empty;

    [Required(ErrorMessage = "Potvrdite novu lozinku.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Lozinke se ne podudaraju.")]
    public string ConfirmPassword { get; init; } = string.Empty;
}
