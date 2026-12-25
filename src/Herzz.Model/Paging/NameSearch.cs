namespace Herzz.Model.Paging;

public class NameSearch : PagedQuery
{
    public string? Name { get; init; }

    /// <summary>true: abecedno (za padajuće liste); false: najnoviji zapis je prvi.</summary>
    public bool SortByName { get; init; }
}
