using Herzz.Model.Appointments;
using Herzz.Model.Enums;
using Herzz.Model.Exceptions;
using Herzz.Model.Paging;
using Herzz.Model.Payments;
using Herzz.Services.Appointments;
using Herzz.Services.Auth;
using Herzz.Services.Database;
using Herzz.Services.Paging;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Payments;

public sealed class PaymentService(
    HerzzDbContext db,
    CurrentUser currentUser,
    StripeGateway stripe,
    PaymentProcessor paymentProcessor,
    ScheduleLock scheduleLock,
    AppointmentService appointmentService)
{
    /// <summary>
    /// Vraća adresu Stripe Checkout stranice. Iznos određuje server, a dok je jedna uplata otvorena vraća se ista adresa.
    /// </summary>
    public async Task<CheckoutResponse> StartCheckoutAsync(int appointmentId, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await scheduleLock.AcquireAppointmentAsync(appointmentId, cancellationToken);

        var clientId = currentUser.Id;
        var appointment = await db.Appointments
            .Include(x => x.Client)
            .Include(x => x.Service)
            .Include(x => x.Payments)
            .FirstOrDefaultAsync(x => x.Id == appointmentId && x.ClientId == clientId, cancellationToken)
            ?? throw new NotFoundException("Termin nije pronađen.");
        EnsureCanBePaid(appointment);

        foreach (var pending in appointment.Payments.Where(x => x.Status == PaymentStatus.Pending))
        {
            var openSession = await stripe.GetSessionAsync(pending.StripeSessionId, cancellationToken);
            if (openSession.IsPaid)
            {
                throw new BusinessException("Uplata je već izvršena i upravo se potvrđuje.");
            }

            if (openSession is { IsExpired: false, Url: not null })
            {
                return new CheckoutResponse(openSession.Url);
            }
        }

        var session = await stripe.CreateSessionAsync(
            appointment.Id, appointment.Service.Name, appointment.AmountDue, appointment.Client.Email, cancellationToken);
        appointment.Payments.Add(new Payment
        {
            Amount = appointment.AmountDue,
            Currency = StripeGateway.Currency,
            Status = PaymentStatus.Pending,
            StripeSessionId = session.Id,
            CreatedAtUtc = DateTime.UtcNow
        });
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new CheckoutResponse(session.Url!);
    }

    /// <summary>Poziva se nakon povratka sa Stripe stranice. Može se ponoviti bez dodatnih efekata.</summary>
    public async Task<AppointmentDetailsResponse> VerifyAsync(int appointmentId, CancellationToken cancellationToken)
    {
        await appointmentService.GetAsync(appointmentId, cancellationToken);
        try
        {
            await paymentProcessor.SyncAppointmentAsync(appointmentId, cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Pozadinski posao je istu uplatu upravo potvrdio, pa se samo čita novo stanje.
            db.ChangeTracker.Clear();
        }

        return await appointmentService.GetAsync(appointmentId, cancellationToken);
    }

    public Task<PagedResult<PaymentResponse>> SearchAsync(PaymentSearch search, CancellationToken cancellationToken)
    {
        var query = db.Payments.AsQueryable();
        if (search.DateFrom is { } dateFrom)
        {
            var fromUtc = SalonClock.ToUtc(dateFrom, TimeOnly.MinValue);
            query = query.Where(x => x.CreatedAtUtc >= fromUtc);
        }

        if (search.DateTo is { } dateTo)
        {
            var toUtc = SalonClock.ToUtc(dateTo.AddDays(1), TimeOnly.MinValue);
            query = query.Where(x => x.CreatedAtUtc < toUtc);
        }

        if (search.Status is not null)
        {
            query = query.Where(x => x.Status == search.Status);
        }

        if (!string.IsNullOrWhiteSpace(search.ClientName))
        {
            query = query.Where(x => (x.Appointment.Client.FirstName + " " + x.Appointment.Client.LastName)
                .Contains(search.ClientName));
        }

        return query
            .OrderByDescending(x => x.Id)
            .Select(x => new PaymentResponse
            {
                Id = x.Id,
                AppointmentId = x.AppointmentId,
                ClientName = x.Appointment.Client.FirstName + " " + x.Appointment.Client.LastName,
                ServiceName = x.Appointment.Service.Name,
                AppointmentStartsAtUtc = x.Appointment.StartsAtUtc,
                Amount = x.Amount,
                Currency = x.Currency,
                Status = x.Status,
                CreatedAtUtc = x.CreatedAtUtc,
                PaidAtUtc = x.PaidAtUtc,
                RefundAmount = x.Refund == null ? null : (decimal?)x.Refund.Amount,
                RefundStatus = x.Refund == null ? null : (RefundStatus?)x.Refund.Status
            })
            .ToPagedResultAsync(search, cancellationToken);
    }

    public async Task RetryRefundAsync(int paymentId, CancellationToken cancellationToken)
    {
        var refund = await db.Refunds.FirstOrDefaultAsync(x => x.PaymentId == paymentId, cancellationToken)
            ?? throw new NotFoundException("Refund nije pronađen.");
        if (refund.Status != RefundStatus.Failed)
        {
            throw new BusinessException("Ponoviti se može samo neuspio refund.");
        }

        refund.Status = RefundStatus.Pending;
        refund.StripeRefundId = null;
        refund.CreatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        await paymentProcessor.TryProcessRefundAsync(refund.Id, cancellationToken);
    }

    private static void EnsureCanBePaid(Appointment appointment)
    {
        if (appointment.StatusId == AppointmentStatusCode.Paid)
        {
            throw new BusinessException("Termin je već plaćen.");
        }

        if (!PaymentPolicy.CanPay(appointment.StatusId, appointment.StartsAtUtc, DateTime.UtcNow))
        {
            throw new BusinessException("Platiti se može samo potvrđen termin koji još nije počeo.");
        }
    }
}
