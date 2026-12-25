using System.Linq.Expressions;
using Herzz.Model.Enums;
using Herzz.Services.Database;

namespace Herzz.Services.Appointments;

public static class AppointmentFilters
{
    /// <summary>Termin koji još zauzima vrijeme radnice.</summary>
    public static readonly Expression<Func<Appointment, bool>> IsActive = appointment =>
        appointment.StatusId != AppointmentStatusCode.Cancelled
        && appointment.StatusId != AppointmentStatusCode.Completed;
}
