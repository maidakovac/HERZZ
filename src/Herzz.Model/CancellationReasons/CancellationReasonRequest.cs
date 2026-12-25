using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.CancellationReasons;

public class CancellationReasonRequest
{
    [Required(ErrorMessage = "Unesite razlog otkazivanja.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Razlog ima 3 do 100 znakova.")]
    public string Name { get; init; } = string.Empty;

    public bool IsNoShow { get; init; }
}
