using Herzz.Model.Constants;
using Herzz.Model.Recommendations;
using Herzz.Services.Recommendations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.Client)]
[Route("recommendations")]
public class RecommendationsController(RecommendationService recommendationService) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<RecommendationResponse>> Get(CancellationToken cancellationToken) =>
        recommendationService.GetAsync(cancellationToken);

    /// <summary>Mobilna aplikacija poziva kada klijent otvori detalje usluge.</summary>
    [HttpPost("views/{serviceId:int}")]
    public async Task<IActionResult> RecordView(int serviceId, CancellationToken cancellationToken)
    {
        await recommendationService.RecordViewAsync(serviceId, cancellationToken);
        return NoContent();
    }
}
