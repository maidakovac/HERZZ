using Herzz.Model.Constants;
using Herzz.Model.Loyalty;
using Herzz.Model.Paging;
using Herzz.Services.Loyalty;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[ApiController]
[Authorize]
[Route("loyalty")]
public class LoyaltyController(LoyaltyService loyaltyService) : ControllerBase
{
    [Authorize(Roles = RoleNames.Client)]
    [HttpGet]
    public Task<LoyaltySummaryResponse> GetSummary(CancellationToken cancellationToken) =>
        loyaltyService.GetSummaryAsync(cancellationToken);

    [Authorize(Roles = RoleNames.Client)]
    [HttpGet("transactions")]
    public Task<PagedResult<LoyaltyTransactionResponse>> SearchTransactions(
        [FromQuery] PagedQuery paging, CancellationToken cancellationToken) =>
        loyaltyService.SearchTransactionsAsync(paging, cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpGet("settings")]
    public Task<LoyaltySettingsResponse> GetSettings(CancellationToken cancellationToken) =>
        loyaltyService.GetSettingsAsync(cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut("settings")]
    public Task<LoyaltySettingsResponse> UpdateSettings(
        LoyaltySettingsRequest request, CancellationToken cancellationToken) =>
        loyaltyService.UpdateSettingsAsync(request, cancellationToken);
}
