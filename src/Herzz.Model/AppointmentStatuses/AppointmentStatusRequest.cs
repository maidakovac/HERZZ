using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.AppointmentStatuses;

public class AppointmentStatusRequest
{
    [Required(ErrorMessage = "Unesite naziv statusa.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Naziv ima 2 do 50 znakova.")]
    public string Name { get; init; } = string.Empty;

    [Required(ErrorMessage = "Unesite opis.")]
    [StringLength(200, ErrorMessage = "Opis ima najviše 200 znakova.")]
    public string Description { get; init; } = string.Empty;
}
