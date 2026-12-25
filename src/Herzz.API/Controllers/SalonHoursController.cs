using Herzz.Model.Constants;
using Herzz.Model.Schedule;
using Herzz.Services.Schedule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[ApiController]
[Authorize]
[Route("salon-hours")]
public class SalonHoursController(SalonHoursService salonHoursService) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<WorkingDay>> Get(CancellationToken cancellationToken) =>
        salonHoursService.GetAsync(cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut]
    public Task<IReadOnlyList<WorkingDay>> Update(WorkingHoursRequest request, CancellationToken cancellationToken) =>
        salonHoursService.UpdateAsync(request, cancellationToken);
}
