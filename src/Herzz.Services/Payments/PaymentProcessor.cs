using System.Globalization;
using Herzz.Model.Enums;
using Herzz.Model.Exceptions;
using Herzz.Services.Appointments;
using Herzz.Services.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Herzz.Services.Payments;

/// <summary>
/// Usklađuje uplate i refunde sa stvarnim stanjem na Stripe-u. Uplata se priznaje samo ovdje, nikad na riječ klijenta.
/// </summary>
public sealed class PaymentProcessor(
    HerzzDbContext db, StripeGateway stripe, AppointmentNotifier notifier, ILogger<PaymentProcessor> logger)
{
    private const int BatchSize = 50;

    public async Task SyncAppointmentAsync(int appointmentId, CancellationToken cancellationToken)
    {
        var paymentIds = await db.Payments
            .Where(x => x.AppointmentId == appointmentId && x.Status == PaymentStatus.Pending)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);
        foreach (var paymentId in paymentIds)
        {
            await SyncPaymentAsync(paymentId, cancellationToken);
        }
    }

    /// <summary>Obrađuje i uplate čiji se klijent nije vratio u aplikaciju.</summary>
    public async Task SyncAllAsync(CancellationToken cancellationToken)
    {
        var paymentIds = await db.Payments
            .Where(x => x.Status == PaymentStatus.Pending)
            .OrderBy(x => x.Id)
            .Select(x => x.Id)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);
        foreach (var paymentId in paymentIds)
        {
            await RunSafelyAsync(() => SyncPaymentAsync(paymentId, cancellationToken), "uplate", paymentId);
        }

        var refundIds = await db.Refunds
            .Where(x => x.Status == RefundStatus.Pending)
            .OrderBy(x => x.Id)
            .Select(x => x.Id)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);
        foreach (var refundId in refundIds)
        {
            await TryProcessRefundAsync(refundId, cancellationToken);
        }
    }

    /// <summary>Ako Stripe nije dostupan, refund ostaje na čekanju i pozadinski posao ga ponavlja.</summary>
    public Task TryProcessRefundAsync(int refundId, CancellationToken cancellationToken) =>
        RunSafelyAsync(() => ProcessRefundAsync(refundId, cancellationToken), "refunda", refundId);

    private async Task SyncPaymentAsync(int paymentId, CancellationToken cancellationToken)
    {
        var payment = await db.Payments
            .Include(x => x.Appointment).ThenInclude(x => x.Client)
            .Include(x => x.Appointment).ThenInclude(x => x.Employee)
            .Include(x => x.Appointment).ThenInclude(x => x.Service)
            .Include(x => x.Appointment).ThenInclude(x => x.CancellationReason)
            .FirstOrDefaultAsync(x => x.Id == paymentId && x.Status == PaymentStatus.Pending, cancellationToken);
        if (payment is null)
        {
            return;
        }

        var canBePaid = AppointmentStateMachine.CanMove(payment.Appointment.StatusId, AppointmentStatusCode.Paid);
        var session = await stripe.GetSessionAsync(payment.StripeSessionId, cancellationToken);
        if (!session.IsPaid && !session.IsExpired && !canBePaid)
        {
            session = await stripe.ExpireSessionAsync(payment.StripeSessionId, cancellationToken);
        }

        if (session.IsPaid)
        {
            await CompletePaymentAsync(payment, session, canBePaid, cancellationToken);
        }
        else if (session.IsExpired)
        {
            payment.Status = PaymentStatus.Expired;
            await db.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task CompletePaymentAsync(
        Payment payment, CheckoutSession session, bool canBePaid, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var appointment = payment.Appointment;
        var amount = payment.Amount.ToString("0.00", CultureInfo.InvariantCulture);
        payment.Status = PaymentStatus.Succeeded;
        payment.Amount = session.PaidAmount;
        payment.StripePaymentIntentId = session.PaymentIntentId;
        payment.PaidAtUtc = now;

        if (canBePaid)
        {
            AppointmentStateMachine.Move(
                appointment, AppointmentStatusCode.Paid, appointment.ClientId, now, "Termin je plaćen online.");
            notifier.NotifyClient(appointment, "Uplata je potvrđena",
                $"Primili smo uplatu od {amount} KM za uslugu {appointment.Service.Name}.");
            await notifier.NotifyAdminsAsync(appointment, "Nova uplata",
                $"{appointment.Client.FirstName} {appointment.Client.LastName}: {amount} KM za uslugu {appointment.Service.Name}.",
                cancellationToken);
            await db.SaveChangesAsync(cancellationToken);
            await notifier.SendEmailAsync(appointment, "Uplata je potvrđena", cancellationToken);
            return;
        }

        payment.Refund = new Refund
        {
            Amount = payment.Amount,
            Status = RefundStatus.Pending,
            CreatedAtUtc = now,
            RequestedByUserId = appointment.ClientId
        };
        notifier.NotifyClient(appointment, "Uplata se vraća",
            $"Termin je otkazan prije uplate, pa Vam vraćamo {amount} KM na karticu.");
        await db.SaveChangesAsync(cancellationToken);
        await TryProcessRefundAsync(payment.Refund.Id, cancellationToken);
    }

    private async Task ProcessRefundAsync(int refundId, CancellationToken cancellationToken)
    {
        var refund = await db.Refunds
            .Include(x => x.Payment).ThenInclude(x => x.Appointment).ThenInclude(x => x.Client)
            .FirstOrDefaultAsync(x => x.Id == refundId && x.Status == RefundStatus.Pending, cancellationToken);
        if (refund?.Payment.StripePaymentIntentId is null)
        {
            return;
        }

        (refund.StripeRefundId, refund.Status) = refund.StripeRefundId is null
            ? await stripe.CreateRefundAsync(
                refund.Payment.StripePaymentIntentId,
                refund.Amount,
                $"refund-{refund.Id}-{refund.CreatedAtUtc.Ticks}",
                cancellationToken)
            : await stripe.GetRefundAsync(refund.StripeRefundId, cancellationToken);

        if (refund.Status == RefundStatus.Failed)
        {
            var client = refund.Payment.Appointment.Client;
            await notifier.NotifyAdminsAsync(refund.Payment.Appointment, "Refund nije uspio",
                $"Povrat novca za klijenta {client.FirstName} {client.LastName} nije uspio. Pokušajte ponovo u pregledu uplata.",
                cancellationToken);
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private async Task RunSafelyAsync(Func<Task> action, string subject, int id)
    {
        try
        {
            await action();
        }
        catch (Exception exception) when (exception is PaymentProviderException or DbUpdateException)
        {
            logger.LogError(exception, "Obrada {Subject} {Id} nije uspjela i bit će ponovljena", subject, id);
            db.ChangeTracker.Clear();
        }
    }
}
