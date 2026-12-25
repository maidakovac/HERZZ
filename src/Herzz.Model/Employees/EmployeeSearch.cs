using Herzz.Model.Paging;

namespace Herzz.Model.Employees;

public class EmployeeSearch : PagedQuery
{
    public string? Name { get; init; }
    public int? ServiceId { get; init; }
    public bool? IsActive { get; init; }
}
