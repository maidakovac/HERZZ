namespace Herzz.Services.Database;

/// <summary>Radno vrijeme salona po lokalnom vremenu. Dan bez zapisa je neradni.</summary>
public class SalonWorkingHours
{
    public int Id { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly OpensAt { get; set; }
    public TimeOnly ClosesAt { get; set; }

    public int UpdatedByUserId { get; set; }
    public User UpdatedByUser { get; set; } = null!;
}
