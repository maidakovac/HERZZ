namespace Herzz.Services.Database;

public class CancellationReason : INamedEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Nedolazak klijenta: uplata se ne vraća.</summary>
    public bool IsNoShow { get; set; }
}
