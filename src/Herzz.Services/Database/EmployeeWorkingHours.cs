namespace Herzz.Services.Database;

/// <summary>Smjena radnice za jedan dan u sedmici, po lokalnom vremenu salona.</summary>
public class EmployeeWorkingHours
{
    public int Id { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartsAt { get; set; }
    public TimeOnly EndsAt { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;
}
