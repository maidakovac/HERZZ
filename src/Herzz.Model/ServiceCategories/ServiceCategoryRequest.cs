using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.ServiceCategories;

public class ServiceCategoryRequest
{
    [Required(ErrorMessage = "Unesite naziv vrste usluge.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Naziv ima 2 do 100 znakova.")]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Unesite opis.")]
    [StringLength(500, ErrorMessage = "Opis ima najviše 500 znakova.")]
    public string Description { get; init; } = string.Empty;
}
