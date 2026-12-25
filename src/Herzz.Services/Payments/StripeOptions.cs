using System.ComponentModel.DataAnnotations;

namespace Herzz.Services.Payments;

public sealed class StripeOptions
{
    public const string SectionName = "Stripe";

    [Required(ErrorMessage = "Popunite STRIPE_SECRET_KEY u .env fajlu.")]
    [RegularExpression("^(sk|rk)_test_.+$", ErrorMessage = "STRIPE_SECRET_KEY mora biti testni ključ (sk_test_...).")]
    public string SecretKey { get; init; } = string.Empty;

    /// <summary>Adresa na koju Stripe vraća klijenta nakon plaćanja, tj. deep link mobilne aplikacije.</summary>
    [Required(ErrorMessage = "Popunite STRIPE_RETURN_URL u .env fajlu.")]
    public string ReturnUrl { get; init; } = string.Empty;
}
