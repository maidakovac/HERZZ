using System.ComponentModel.DataAnnotations;

namespace Herzz.Worker.Options;

public sealed class SmtpOptions
{
    public const string SectionName = "Smtp";

    [Required(ErrorMessage = "Popunite SMTP_HOST u .env fajlu.")]
    public string Host { get; init; } = string.Empty;

    [Range(1, 65535, ErrorMessage = "SMTP_PORT u .env fajlu mora biti između 1 i 65535.")]
    public int Port { get; init; }

    /// <summary>true: TLS od početka veze (port 465); false: STARTTLS (port 587).</summary>
    public bool UseSsl { get; init; }

    [Required(ErrorMessage = "Popunite SMTP_USERNAME u .env fajlu.")]
    [EmailAddress(ErrorMessage = "SMTP_USERNAME u .env fajlu mora biti email adresa.")]
    public string Username { get; init; } = string.Empty;

    [Required(ErrorMessage = "Popunite SMTP_PASSWORD u .env fajlu.")]
    public string Password { get; init; } = string.Empty;

    [Required(ErrorMessage = "Popunite SMTP_SENDER_NAME u .env fajlu.")]
    public string SenderName { get; init; } = string.Empty;
}
