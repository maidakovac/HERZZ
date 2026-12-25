namespace Herzz.Services.Database;

public class Service : INamedEntity, IHasImage
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public decimal Price { get; set; }
    public bool IsActive { get; set; }

    public int CategoryId { get; set; }
    public ServiceCategory Category { get; set; } = null!;

    public int? ImageId { get; set; }
    public StoredImage? Image { get; set; }

    public ICollection<EmployeeService> EmployeeServices { get; set; } = [];
}
