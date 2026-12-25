namespace Herzz.Services.Database;

public class RevokedToken
{
    public int Id { get; set; }
    public string TokenId { get; set; } = string.Empty;
    public DateTime ExpiresAtUtc { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
