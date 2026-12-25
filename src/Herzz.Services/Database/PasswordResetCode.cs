namespace Herzz.Services.Database;

public class PasswordResetCode
{
    public int Id { get; set; }
    public string CodeHash { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }
    public DateTime? UsedAtUtc { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
