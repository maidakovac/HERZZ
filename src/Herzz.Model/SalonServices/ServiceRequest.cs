using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.SalonServices;

public class ServiceRequest
{
    [Required(ErrorMessage = "Unesite naziv usluge.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Naziv ima 2 do 100 znakova.")]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Unesite opis.")]
    [StringLength(1000, ErrorMessage = "Opis ima najviše 1000 znakova.")]
    public string Description { get; init; } = string.Empty;

    [Range(5, 480, ErrorMessage = "Trajanje mora biti između 5 i 480 minuta.")]
    public int DurationMinutes { get; init; }

    [Range(1.0, 10000.0, ErrorMessage = "Cijena mora biti između 1 i 10000 KM.")]
    public decimal Price { get; init; }

    [Range(1, int.MaxValue, ErrorMessage = "Odaberite vrstu usluge.")]
    public int CategoryId { get; init; }

    public bool IsActive { get; init; }
}
