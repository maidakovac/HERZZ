using System.ComponentModel.DataAnnotations;

namespace Herzz.Services.Auth;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    [MinLength(32, ErrorMessage = "JWT_KEY u .env fajlu mora imati najmanje 32 znaka.")]
    public string Key { get; init; } = string.Empty;

    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    [Range(1, 1440)]
    public int ExpiresMinutes { get; init; }
}
