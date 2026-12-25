using Herzz.Model.Enums;

namespace Herzz.Services.Database;

public class LoyaltyTransaction
{
    public int Id { get; set; }

    /// <summary>Pozitivno za osvojene i vraćene bodove, negativno za iskorištene.</summary>
    public int Points { get; set; }
    public LoyaltyTransactionType Type { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int AppointmentId { get; set; }
    public Appointment Appointment { get; set; } = null!;
}
