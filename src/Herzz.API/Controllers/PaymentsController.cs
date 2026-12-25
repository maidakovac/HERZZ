using Herzz.Model.Appointments;
using Herzz.Model.Constants;
using Herzz.Model.Paging;
using Herzz.Model.Payments;
using Herzz.Services.Payments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[ApiController]
[Authorize]
[Route("payments")]
public class PaymentsController(PaymentService paymentService) : ControllerBase
{
    [Authorize(Roles = RoleNames.Admin)]
    [HttpGet]
    public Task<PagedResult<PaymentResponse>> Search(
        [FromQuery] PaymentSearch search, CancellationToken cancellationToken) =>
        paymentService.SearchAsync(search, cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost("{id:int}/refund/retry")]
    public async Task<IActionResult> RetryRefund(int id, CancellationToken cancellationToken)
    {
        await paymentService.RetryRefundAsync(id, cancellationToken);
        return NoContent();
    }

    [Authorize(Roles = RoleNames.Client)]
    [HttpPost("appointments/{appointmentId:int}/checkout")]
    public Task<CheckoutResponse> StartCheckout(int appointmentId, CancellationToken cancellationToken) =>
        paymentService.StartCheckoutAsync(appointmentId, cancellationToken);

    [HttpPost("appointments/{appointmentId:int}/verify")]
    public Task<AppointmentDetailsResponse> Verify(int appointmentId, CancellationToken cancellationToken) =>
        paymentService.VerifyAsync(appointmentId, cancellationToken);
}
