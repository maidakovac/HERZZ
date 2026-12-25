namespace Herzz.Services.Database;

public class City : INamedEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
