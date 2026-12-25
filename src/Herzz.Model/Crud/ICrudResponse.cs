namespace Herzz.Model.Crud;

public interface ICrudResponse
{
    int Id { get; }

    /// <summary>Zapis koriste drugi podaci, pa se ne može obrisati.</summary>
    bool IsInUse { get; }
}
