namespace Herzz.Model.Paging;

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount);
