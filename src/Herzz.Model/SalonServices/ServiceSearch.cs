using Herzz.Model.Paging;

namespace Herzz.Model.SalonServices;

public class ServiceSearch : NameSearch
{
    public int? CategoryId { get; init; }
    public int? EmployeeId { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public bool? IsActive { get; init; }
}
