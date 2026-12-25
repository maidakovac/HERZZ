using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Blacklist;

public class BlockClientRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Odaberite klijenta.")]
    public int ClientId { get; init; }

    [Required(ErrorMessage = "Unesite razlog blokade.")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "Razlog ima 5 do 500 znakova.")]
    public string Reason { get; init; } = string.Empty;
}
