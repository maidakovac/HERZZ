namespace Herzz.Services.Database;

public class Recommendation
{
    public int Id { get; set; }
    public double Score { get; set; }
    public string Explanation { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;
}
