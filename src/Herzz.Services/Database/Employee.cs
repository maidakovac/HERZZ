namespace Herzz.Services.Database;

public class Employee : IEntity, IHasImage
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Biography { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public int? ImageId { get; set; }
    public StoredImage? Image { get; set; }

    public ICollection<EmployeeService> EmployeeServices { get; set; } = [];
    public ICollection<EmployeeWorkingHours> WorkingHours { get; set; } = [];
    public ICollection<EmployeeAbsence> Absences { get; set; } = [];
}
