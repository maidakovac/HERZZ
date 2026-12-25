using Herzz.Model.Appointments;
using Herzz.Model.Constants;
using Herzz.Model.Paging;
using Herzz.Services.Appointments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Herzz.API.Controllers;

[ApiController]
[Authorize]
[Route("appointments")]
public class AppointmentsController(AppointmentService appointmentService) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<AppointmentResponse>> Search(
        [FromQuery] AppointmentSearch search, CancellationToken cancellationToken) =>
        appointmentService.SearchAsync(search, cancellationToken);

    [HttpGet("{id:int}")]
    public Task<AppointmentDetailsResponse> Get(int id, CancellationToken cancellationToken) =>
        appointmentService.GetAsync(id, cancellationToken);

    [Authorize(Roles = RoleNames.Client)]
    [HttpPost]
    public Task<AppointmentDetailsResponse> Book(
        BookAppointmentRequest request, CancellationToken cancellationToken) =>
        appointmentService.BookAsync(request, cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost("for-client")]
    public Task<AppointmentDetailsResponse> BookForClient(
        BookForClientRequest request, CancellationToken cancellationToken) =>
        appointmentService.BookForClientAsync(request, cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPut("{id:int}/schedule")]
    public Task<AppointmentDetailsResponse> Reschedule(
        int id, RescheduleAppointmentRequest request, CancellationToken cancellationToken) =>
        appointmentService.RescheduleAsync(id, request, cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost("{id:int}/confirm")]
    public Task<AppointmentDetailsResponse> Confirm(int id, CancellationToken cancellationToken) =>
        appointmentService.ConfirmAsync(id, cancellationToken);

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost("{id:int}/complete")]
    public Task<AppointmentDetailsResponse> Complete(int id, CancellationToken cancellationToken) =>
        appointmentService.CompleteAsync(id, cancellationToken);

    [HttpPost("{id:int}/cancel")]
    public Task<AppointmentDetailsResponse> Cancel(
        int id, CancelAppointmentRequest request, CancellationToken cancellationToken) =>
        appointmentService.CancelAsync(id, request, cancellationToken);
}
