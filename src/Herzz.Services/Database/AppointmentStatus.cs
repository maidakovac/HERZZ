using Herzz.Model.Enums;

namespace Herzz.Services.Database;

public class AppointmentStatus
{
    public AppointmentStatusCode Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
