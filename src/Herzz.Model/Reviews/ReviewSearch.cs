using Herzz.Model.Paging;

namespace Herzz.Model.Reviews;

public class ReviewSearch : PagedQuery
{
    public int? ServiceId { get; init; }
    public int? EmployeeId { get; init; }
    public int? Rating { get; init; }
}
