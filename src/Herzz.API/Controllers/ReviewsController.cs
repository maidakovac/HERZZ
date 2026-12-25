using Herzz.Model.Constants;
using Herzz.Model.Paging;
using Herzz.Model.Reviews;
using Herzz.Services.Reviews;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[ApiController]
[Authorize]
[Route("reviews")]
public class ReviewsController(ReviewService reviewService) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<ReviewResponse>> Search(
        [FromQuery] ReviewSearch search, CancellationToken cancellationToken) =>
        reviewService.SearchAsync(search, cancellationToken);

    [Authorize(Roles = RoleNames.Client)]
    [HttpPost]
    public Task<ReviewResponse> Create(CreateReviewRequest request, CancellationToken cancellationToken) =>
        reviewService.CreateAsync(request, cancellationToken);

    [Authorize(Roles = RoleNames.Client)]
    [HttpPut("{id:int}")]
    public Task<ReviewResponse> Update(int id, UpdateReviewRequest request, CancellationToken cancellationToken) =>
        reviewService.UpdateAsync(id, request, cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await reviewService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
