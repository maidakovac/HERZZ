using Herzz.Model.Enums;
using Herzz.Model.Paging;

namespace Herzz.Model.Payments;

public class PaymentSearch : PagedQuery
{
    public DateOnly? DateFrom { get; init; }
    public DateOnly? DateTo { get; init; }
    public PaymentStatus? Status { get; init; }
    public string? ClientName { get; init; }
}
