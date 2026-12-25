using Herzz.Model.Paging;

namespace Herzz.Model.Blacklist;

public class BlacklistSearch : PagedQuery
{
    public string? ClientName { get; init; }

    /// <summary>true: trenutno blokirani; false: ranije blokade; bez vrijednosti: sve.</summary>
    public bool? IsActive { get; init; }
}
