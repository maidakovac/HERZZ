namespace Herzz.Services.Database;

public class ServiceView
{
    public int Id { get; set; }
    public DateTime ViewedAtUtc { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;
}
