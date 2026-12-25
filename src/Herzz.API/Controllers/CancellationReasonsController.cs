using Herzz.Model.CancellationReasons;
using Herzz.Model.Paging;
using Herzz.Services.CancellationReasons;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[Route("cancellation-reasons")]
public class CancellationReasonsController(CancellationReasonService service)
    : CrudController<CancellationReasonResponse, NameSearch, CancellationReasonRequest>(service);
