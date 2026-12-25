using Herzz.Model.AppointmentStatuses;
using Herzz.Model.Constants;
using Herzz.Model.Enums;
using Herzz.Model.Paging;
using Herzz.Services.AppointmentStatuses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[ApiController]
[Authorize]
[Route("appointment-statuses")]
public class AppointmentStatusesController(AppointmentStatusService statusService) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<AppointmentStatusResponse>> Search(
        [FromQuery] NameSearch search, CancellationToken cancellationToken) =>
        statusService.SearchAsync(search, cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut("{id}")]
    public Task<AppointmentStatusResponse> Update(
        AppointmentStatusCode id, AppointmentStatusRequest request, CancellationToken cancellationToken) =>
        statusService.UpdateAsync(id, request, cancellationToken);
}
