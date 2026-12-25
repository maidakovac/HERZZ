using Herzz.Model.Cities;
using Herzz.Model.Paging;
using Herzz.Services.Cities;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[Route("cities")]
public class CitiesController(CityService service)
    : CrudController<CityResponse, NameSearch, CityRequest>(service);
