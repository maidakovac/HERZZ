using Herzz.Model.Availability;
using Herzz.Services.Appointments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[ApiController]
[Authorize]
[Route("availability")]
public class AvailabilityController(AvailabilityService availabilityService) : ControllerBase
{
    [HttpGet("days")]
    public Task<IReadOnlyList<DayAvailability>> GetDays(
        [FromQuery] MonthAvailabilityQuery query, CancellationToken cancellationToken) =>
        availabilityService.GetDaysAsync(query, cancellationToken);

    [HttpGet("slots")]
    public Task<IReadOnlyList<TimeSlot>> GetSlots(
        [FromQuery] DayAvailabilityQuery query, CancellationToken cancellationToken) =>
        availabilityService.GetSlotsAsync(query, cancellationToken);
}
