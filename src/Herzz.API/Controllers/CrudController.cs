using Herzz.Model.Constants;
using Herzz.Model.Paging;
using Herzz.Services.Crud;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

/// <summary>Pregled je za sve prijavljene korisnike, a izmjene samo za administratora.</summary>
[ApiController]
[Authorize]
public abstract class CrudController<TResponse, TSearch, TRequest>(
    ICrudService<TResponse, TSearch, TRequest> service) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<TResponse>> Search([FromQuery] TSearch search, CancellationToken cancellationToken) =>
        service.SearchAsync(search, cancellationToken);

    [HttpGet("{id:int}")]
    public Task<TResponse> Get(int id, CancellationToken cancellationToken) =>
        service.GetAsync(id, cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost]
    public Task<TResponse> Create([FromBody] TRequest request, CancellationToken cancellationToken) =>
        service.CreateAsync(request, cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut("{id:int}")]
    public Task<TResponse> Update(int id, [FromBody] TRequest request, CancellationToken cancellationToken) =>
        service.UpdateAsync(id, request, cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
