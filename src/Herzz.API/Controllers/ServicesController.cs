using Herzz.Model.Constants;
using Herzz.Model.SalonServices;
using Herzz.Services.SalonServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[Route("services")]
public class ServicesController(SalonServiceService salonServiceService)
    : CrudController<ServiceResponse, ServiceSearch, ServiceRequest>(salonServiceService)
{
    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut("{id:int}/image")]
    public Task<ServiceResponse> UpdateImage(int id, IFormFile file, CancellationToken cancellationToken) =>
        salonServiceService.UpdateImageAsync(id, file, cancellationToken);
}
