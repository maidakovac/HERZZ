namespace Herzz.Services.Database;

public class Review
{
    public int Id { get; set; }
    public int Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAtUtc { get; set; }

    public int AppointmentId { get; set; }
    public Appointment Appointment { get; set; } = null!;
}
