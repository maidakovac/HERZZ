using Herzz.Model.Constants;
using Herzz.Model.Reports;
using Herzz.Services.Reports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.Admin)]
[Route("reports")]
public class ReportsController(ReportService reportService) : ControllerBase
{
    [HttpGet("business")]
    public Task<BusinessReportResponse> GetBusinessReport(
        [FromQuery] ReportQuery query, CancellationToken cancellationToken) =>
        reportService.GetAsync(query, cancellationToken);
}
