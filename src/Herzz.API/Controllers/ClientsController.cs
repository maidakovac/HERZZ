using Herzz.Model.Clients;
using Herzz.Model.Constants;
using Herzz.Model.Paging;
using Herzz.Services.Clients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.Admin)]
[Route("clients")]
public class ClientsController(ClientService clientService) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<ClientResponse>> Search(
        [FromQuery] NameSearch search, CancellationToken cancellationToken) =>
        clientService.SearchAsync(search, cancellationToken);
}
