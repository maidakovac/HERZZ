using System.Linq.Expressions;
using Herzz.Model.Appointments;
using Herzz.Model.Enums;
using Herzz.Services.Database;

namespace Herzz.Services.Appointments;

public static class AppointmentMapping
{
    public static readonly Expression<Func<Appointment, AppointmentResponse>> ToResponse =
        appointment => new AppointmentResponse
        {
            Id = appointment.Id,
            ClientId = appointment.ClientId,
            ClientName = appointment.Client.FirstName + " " + appointment.Client.LastName,
            EmployeeId = appointment.EmployeeId,
            EmployeeName = appointment.Employee.FirstName + " " + appointment.Employee.LastName,
            ServiceId = appointment.ServiceId,
            ServiceName = appointment.Service.Name,
            ServiceImageId = appointment.Service.ImageId,
            StartsAtUtc = appointment.StartsAtUtc,
            EndsAtUtc = appointment.EndsAtUtc,
            StatusId = appointment.StatusId,
            StatusName = appointment.Status.Name,
            Price = appointment.Price,
            DiscountAmount = appointment.DiscountAmount,
            AmountDue = appointment.Price - appointment.DiscountAmount,
            IsPaid = appointment.Payments.Any(x => x.Status == PaymentStatus.Succeeded && x.Refund == null),
            RefundStatus = appointment.Payments
                .Where(x => x.Refund != null)
                .Select(x => (RefundStatus?)x.Refund!.Status)
                .FirstOrDefault(),
            CancellationReasonName = appointment.CancellationReason == null ? null : appointment.CancellationReason.Name,
            CancellationNote = appointment.CancellationNote,
            CreatedAtUtc = appointment.CreatedAtUtc,
            HasReview = appointment.Review != null
        };

    public static readonly Expression<Func<AppointmentStatusHistoryEntry, StatusHistoryItem>> ToHistoryItem =
        entry => new StatusHistoryItem
        {
            StatusName = entry.Status.Name,
            ChangedAtUtc = entry.ChangedAtUtc,
            ChangedByName = entry.ChangedByUser.FirstName + " " + entry.ChangedByUser.LastName,
            Note = entry.Note
        };
}
