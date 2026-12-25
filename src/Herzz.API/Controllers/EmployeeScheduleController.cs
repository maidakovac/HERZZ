using Herzz.Model.Constants;
using Herzz.Model.Paging;
using Herzz.Model.Schedule;
using Herzz.Services.Schedule;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.Admin)]
[Route("employees/{employeeId:int}")]
public class EmployeeScheduleController(
    EmployeeHoursService hoursService, AbsenceService absenceService) : ControllerBase
{
    [HttpGet("working-hours")]
    public Task<IReadOnlyList<WorkingDay>> GetWorkingHours(int employeeId, CancellationToken cancellationToken) =>
        hoursService.GetAsync(employeeId, cancellationToken);

    [HttpPut("working-hours")]
    public Task<IReadOnlyList<WorkingDay>> UpdateWorkingHours(
        int employeeId, WorkingHoursRequest request, CancellationToken cancellationToken) =>
        hoursService.UpdateAsync(employeeId, request, cancellationToken);

    [HttpGet("absences")]
    public Task<PagedResult<AbsenceResponse>> GetAbsences(
        int employeeId, [FromQuery] PagedQuery paging, CancellationToken cancellationToken) =>
        absenceService.SearchAsync(employeeId, paging, cancellationToken);

    [HttpPost("absences")]
    public Task<AbsenceResponse> CreateAbsence(
        int employeeId, AbsenceRequest request, CancellationToken cancellationToken) =>
        absenceService.CreateAsync(employeeId, request, cancellationToken);

    [HttpPut("absences/{id:int}")]
    public Task<AbsenceResponse> UpdateAbsence(
        int employeeId, int id, AbsenceRequest request, CancellationToken cancellationToken) =>
        absenceService.UpdateAsync(employeeId, id, request, cancellationToken);

    [HttpDelete("absences/{id:int}")]
    public async Task<IActionResult> DeleteAbsence(int employeeId, int id, CancellationToken cancellationToken)
    {
        await absenceService.DeleteAsync(employeeId, id, cancellationToken);
        return NoContent();
    }
}
