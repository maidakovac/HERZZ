using Herzz.Model.Enums;
using Herzz.Model.Paging;

namespace Herzz.Model.Appointments;

public class AppointmentSearch : PagedQuery
{
    public DateOnly? DateFrom { get; init; }
    public DateOnly? DateTo { get; init; }
    public int? ServiceId { get; init; }
    public int? EmployeeId { get; init; }
    public AppointmentStatusCode? StatusId { get; init; }

    /// <summary>Koristi ga administrator; klijent uvijek vidi samo svoje termine.</summary>
    public string? ClientName { get; init; }
}
