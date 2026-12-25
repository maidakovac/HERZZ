using System.ComponentModel.DataAnnotations;

namespace Herzz.Model.Paging;

public class PagedQuery
{
    public const int MaxPageSize = 100;

    [Range(1, int.MaxValue, ErrorMessage = "Broj stranice mora biti najmanje 1.")]
    public int Page { get; init; } = 1;

    [Range(1, MaxPageSize, ErrorMessage = "Veličina stranice mora biti između 1 i 100.")]
    public int PageSize { get; init; } = 20;
}
