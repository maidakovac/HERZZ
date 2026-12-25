namespace Herzz.Services.Database;

public class BlacklistEntry
{
    public int Id { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? RemovedAtUtc { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;

    public int? RemovedByUserId { get; set; }
    public User? RemovedByUser { get; set; }
}
