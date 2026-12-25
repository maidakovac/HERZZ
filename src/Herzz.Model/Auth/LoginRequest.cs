using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Auth;

public class LoginRequest
{
    [Required(ErrorMessage = "Unesite korisničko ime.")]
    public string Username { get; init; } = string.Empty;

    [Required(ErrorMessage = "Unesite lozinku.")]
    public string Password { get; init; } = string.Empty;
}
