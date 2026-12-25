using Herzz.Model.Paging;

namespace Herzz.Model.Notifications;

public class NotificationSearch : PagedQuery
{
    public bool? IsRead { get; init; }
}
