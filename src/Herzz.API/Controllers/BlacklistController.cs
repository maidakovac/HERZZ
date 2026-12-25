using Herzz.Model.Blacklist;
using Herzz.Model.Constants;
using Herzz.Model.Paging;
using Herzz.Services.Blacklist;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.Admin)]
[Route("blacklist")]
public class BlacklistController(BlacklistService blacklistService) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<BlacklistEntryResponse>> Search(
        [FromQuery] BlacklistSearch search, CancellationToken cancellationToken) =>
        blacklistService.SearchAsync(search, cancellationToken);

    [HttpPost]
    public Task<BlacklistEntryResponse> Block(BlockClientRequest request, CancellationToken cancellationToken) =>
        blacklistService.BlockAsync(request, cancellationToken);

    [HttpPost("{id:int}/remove")]
    public Task<BlacklistEntryResponse> Unblock(int id, CancellationToken cancellationToken) =>
        blacklistService.UnblockAsync(id, cancellationToken);
}
