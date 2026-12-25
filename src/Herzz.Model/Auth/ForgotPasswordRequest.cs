using System.ComponentModel.DataAnnotations;
using Herzz.Model.Constants;

namespace Herzz.Model.Auth;

public class ForgotPasswordRequest
{
    [Required(ErrorMessage = "Unesite email.")]
    [RegularExpression(ValidationPatterns.Email, ErrorMessage = ValidationPatterns.EmailMessage)]
    public string Email { get; init; } = string.Empty;
}
