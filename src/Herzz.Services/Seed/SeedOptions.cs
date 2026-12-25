namespace Herzz.Services.Seed;

public sealed class SeedOptions
{
    public const string SectionName = "Seed";

    /// <summary>Sandučić u koji stižu emailovi svih testnih korisnika (adresa+korisnik@domena).</summary>
    public string Mailbox { get; init; } = string.Empty;
}
