namespace Herzz.Services.Database;

public class ServiceCategory : INamedEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
