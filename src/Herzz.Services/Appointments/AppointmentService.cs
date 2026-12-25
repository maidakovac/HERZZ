using Herzz.Model.Appointments;
using Herzz.Model.Constants;
using Herzz.Model.Enums;
using Herzz.Model.Exceptions;
using Herzz.Model.Paging;
using Herzz.Services.Auth;
using Herzz.Services.Database;
using Herzz.Services.Loyalty;
using Herzz.Services.Paging;
using Herzz.Services.Payments;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Appointments;

public sealed class AppointmentService(
    HerzzDbContext db,
    CurrentUser currentUser,
    AvailabilityService availabilityService,
    ScheduleLock scheduleLock,
    AppointmentNotifier notifier,
    PaymentProcessor paymentProcessor,
    LoyaltyService loyaltyService)
{
    public async Task<PagedResult<AppointmentResponse>> SearchAsync(
        AppointmentSearch search, CancellationToken cancellationToken)
    {
        var page = await Filter(OnlyVisible(), search)
            .OrderByDescending(x => x.Id)
            .Select(AppointmentMapping.ToResponse)
            .ToPagedResultAsync(search, cancellationToken);

        return page with { Items = [.. page.Items.Select(WithRules)] };
    }

    public async Task<AppointmentDetailsResponse> GetAsync(int id, CancellationToken cancellationToken)
    {
        var appointment = await OnlyVisible()
            .Where(x => x.Id == id)
            .Select(AppointmentMapping.ToResponse)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw AppointmentNotFound();
        var history = await db.AppointmentStatusHistory
            .Where(x => x.AppointmentId == id)
            .OrderBy(x => x.Id)
            .Select(AppointmentMapping.ToHistoryItem)
            .ToListAsync(cancellationToken);

        return new AppointmentDetailsResponse(WithRules(appointment), history);
    }

    public async Task<AppointmentDetailsResponse> BookAsync(
        BookAppointmentRequest request, CancellationToken cancellationToken)
    {
        var clientId = currentUser.Id;
        if (await db.BlacklistEntries.AnyAsync(
            x => x.UserId == clientId && x.RemovedAtUtc == null, cancellationToken))
        {
            throw new BusinessException("Rezervacija nije moguća jer je Vaš nalog blokiran. Obratite se salonu.");
        }

        return await CreateAsync(clientId, request, cancellationToken);
    }

    public async Task<AppointmentDetailsResponse> BookForClientAsync(
        BookForClientRequest request, CancellationToken cancellationToken)
    {
        var isClient = await db.UserRoles.AnyAsync(
            x => x.UserId == request.ClientId && x.Role.Name == RoleNames.Client, cancellationToken);
        if (!isClient)
        {
            throw new FieldValidationException(nameof(request.ClientId), "Odabrani klijent ne postoji.");
        }

        return await CreateAsync(request.ClientId, request, cancellationToken);
    }

    public async Task<AppointmentDetailsResponse> RescheduleAsync(
        int id, RescheduleAppointmentRequest request, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var clientId = await db.Appointments
            .Where(x => x.Id == id)
            .Select(x => (int?)x.ClientId)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw AppointmentNotFound();
        await scheduleLock.AcquireAsync(request.EmployeeId, clientId, cancellationToken);

        var appointment = await FindAsync(id, cancellationToken);
        if (!AppointmentStateMachine.CanMove(appointment.StatusId, AppointmentStatusCode.Cancelled))
        {
            throw new BusinessException("Otkazan ili završen termin se ne može pomjeriti.");
        }

        var startsAt = request.StartsAt!.Value.UtcDateTime;
        await availabilityService.EnsureAvailableAsync(
            appointment.ServiceId, request.EmployeeId, startsAt, appointment.Id, cancellationToken);
        var endsAt = startsAt.AddMinutes(appointment.Service.DurationMinutes);
        await EnsureClientIsFreeAsync(clientId, startsAt, endsAt, appointment.Id, cancellationToken);

        var note = $"Termin je pomjeren sa {SalonClock.Format(appointment.StartsAtUtc)} na {SalonClock.Format(startsAt)}.";
        appointment.Employee = await db.Employees.FirstAsync(x => x.Id == request.EmployeeId, cancellationToken);
        appointment.StartsAtUtc = startsAt;
        appointment.EndsAtUtc = endsAt;
        appointment.ReminderSentAtUtc = null;
        AppointmentStateMachine.AddHistory(appointment, currentUser.Id, DateTime.UtcNow, note);
        notifier.NotifyClient(appointment, "Termin je pomjeren", note);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return await FinishAsync(appointment, "Termin je pomjeren", cancellationToken);
    }

    public async Task<AppointmentDetailsResponse> ConfirmAsync(int id, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var appointment = await FindAsync(id, cancellationToken);
        if (appointment.StartsAtUtc <= now)
        {
            throw new BusinessException("Termin čije je vrijeme prošlo ne može se potvrditi.");
        }

        AppointmentStateMachine.Move(
            appointment, AppointmentStatusCode.Confirmed, currentUser.Id, now, "Salon je potvrdio termin.");
        notifier.NotifyClient(appointment, "Termin je potvrđen",
            $"{Describe(appointment)} je potvrđen. Platite ga online prije početka termina.");
        await db.SaveChangesAsync(cancellationToken);

        return await FinishAsync(appointment, "Termin je potvrđen", cancellationToken);
    }

    public async Task<AppointmentDetailsResponse> CompleteAsync(int id, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var appointment = await FindAsync(id, cancellationToken);
        if (appointment.StartsAtUtc > now)
        {
            throw new BusinessException("Termin se može završiti tek nakon što počne.");
        }

        AppointmentStateMachine.Move(
            appointment, AppointmentStatusCode.Completed, currentUser.Id, now, "Usluga je izvršena.");
        var points = await loyaltyService.AwardAsync(appointment, now, cancellationToken);
        notifier.NotifyClient(appointment, "Hvala na posjeti",
            $"{Describe(appointment)} je završen. Osvojeni bodovi: {points}. Ocijenite uslugu u aplikaciji.");
        await db.SaveChangesAsync(cancellationToken);

        return await GetAsync(id, cancellationToken);
    }

    public async Task<AppointmentDetailsResponse> CancelAsync(
        int id, CancelAppointmentRequest request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var isAdmin = currentUser.IsAdmin;
        var appointment = await FindAsync(id, cancellationToken);
        await paymentProcessor.SyncAppointmentAsync(id, cancellationToken);

        var blockReason = CancellationPolicy.GetBlockReason(
            appointment.StatusId, appointment.StartsAtUtc, isAdmin, now);
        if (blockReason is not null)
        {
            throw new BusinessException(blockReason);
        }

        var reason = await db.CancellationReasons.FirstOrDefaultAsync(
            x => x.Id == request.CancellationReasonId, cancellationToken);
        if (reason is null || (reason.IsNoShow && !isAdmin))
        {
            throw new FieldValidationException(
                nameof(request.CancellationReasonId), "Odabrani razlog otkazivanja nije dostupan.");
        }

        if (reason.IsNoShow && appointment.StartsAtUtc > now)
        {
            throw new FieldValidationException(
                nameof(request.CancellationReasonId), "Nedolazak se može evidentirati tek nakon početka termina.");
        }

        appointment.CancellationReason = reason;
        appointment.CancellationNote = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();
        AppointmentStateMachine.Move(
            appointment, AppointmentStatusCode.Cancelled, currentUser.Id, now, reason.Name);

        Refund? refund = null;
        if (!reason.IsNoShow)
        {
            refund = await CreateRefundAsync(appointment, now, cancellationToken);
            await loyaltyService.ReturnAsync(appointment, now, cancellationToken);
        }

        var text = $"{Describe(appointment)} je otkazan. Razlog: {reason.Name}.";
        if (refund is not null)
        {
            text += " Uplaćeni iznos vraćamo na karticu.";
        }

        notifier.NotifyClient(appointment, "Termin je otkazan", text);
        if (!isAdmin)
        {
            await notifier.NotifyAdminsAsync(appointment, "Klijent je otkazao termin", text, cancellationToken);
        }

        await db.SaveChangesAsync(cancellationToken);
        if (refund is not null)
        {
            await paymentProcessor.TryProcessRefundAsync(refund.Id, cancellationToken);
        }

        return await FinishAsync(appointment, "Termin je otkazan", cancellationToken);
    }

    /// <summary>Vraća se stvarno naplaćeni iznos, a ne trenutna cijena usluge.</summary>
    private async Task<Refund?> CreateRefundAsync(
        Appointment appointment, DateTime now, CancellationToken cancellationToken)
    {
        var payment = await db.Payments.FirstOrDefaultAsync(
            x => x.AppointmentId == appointment.Id && x.Status == PaymentStatus.Succeeded, cancellationToken);
        if (payment is null)
        {
            return null;
        }

        var refund = new Refund
        {
            Payment = payment,
            Amount = payment.Amount,
            Status = RefundStatus.Pending,
            CreatedAtUtc = now,
            RequestedByUserId = currentUser.Id
        };
        db.Refunds.Add(refund);
        return refund;
    }

    private async Task<AppointmentDetailsResponse> CreateAsync(
        int clientId, BookAppointmentRequest request, CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var startsAt = request.StartsAt!.Value.UtcDateTime;

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await scheduleLock.AcquireAsync(request.EmployeeId, clientId, cancellationToken);
        await availabilityService.EnsureAvailableAsync(
            request.ServiceId, request.EmployeeId, startsAt, null, cancellationToken);

        var service = await db.Services.FirstAsync(x => x.Id == request.ServiceId, cancellationToken);
        var endsAt = startsAt.AddMinutes(service.DurationMinutes);
        await EnsureClientIsFreeAsync(clientId, startsAt, endsAt, null, cancellationToken);

        var appointment = new Appointment
        {
            ClientId = clientId,
            Client = await db.Users.FirstAsync(x => x.Id == clientId, cancellationToken),
            Employee = await db.Employees.FirstAsync(x => x.Id == request.EmployeeId, cancellationToken),
            Service = service,
            StartsAtUtc = startsAt,
            EndsAtUtc = endsAt,
            Price = service.Price,
            CreatedAtUtc = now
        };
        if (request.UseLoyaltyDiscount)
        {
            await loyaltyService.RedeemAsync(appointment, now, cancellationToken);
        }

        AppointmentStateMachine.Start(appointment, currentUser.Id, now);
        db.Appointments.Add(appointment);

        notifier.NotifyClient(appointment, "Rezervacija je zaprimljena",
            $"{Describe(appointment)} čeka potvrdu salona.");
        await notifier.NotifyAdminsAsync(appointment, "Nova rezervacija",
            $"{appointment.Client.FirstName} {appointment.Client.LastName}: {Describe(appointment)}.", cancellationToken);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return await FinishAsync(appointment, "Rezervacija je zaprimljena", cancellationToken);
    }

    private async Task<AppointmentDetailsResponse> FinishAsync(
        Appointment appointment, string emailTitle, CancellationToken cancellationToken)
    {
        await notifier.SendEmailAsync(appointment, emailTitle, cancellationToken);
        return await GetAsync(appointment.Id, cancellationToken);
    }

    private async Task EnsureClientIsFreeAsync(
        int clientId, DateTime startsAt, DateTime endsAt, int? ignoredAppointmentId, CancellationToken cancellationToken)
    {
        var hasOverlap = await db.Appointments
            .Where(x => x.ClientId == clientId && x.StatusId != AppointmentStatusCode.Cancelled)
            .AnyAsync(
                x => x.StartsAtUtc < endsAt && x.EndsAtUtc > startsAt && x.Id != ignoredAppointmentId,
                cancellationToken);
        if (hasOverlap)
        {
            throw new BusinessException("Klijent već ima drugi termin u to vrijeme.");
        }
    }

    private async Task<Appointment> FindAsync(int id, CancellationToken cancellationToken) =>
        await OnlyVisible()
            .Include(x => x.Client)
            .Include(x => x.Employee)
            .Include(x => x.Service)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
        ?? throw AppointmentNotFound();

    private IQueryable<Appointment> OnlyVisible()
    {
        if (currentUser.IsAdmin)
        {
            return db.Appointments;
        }

        var clientId = currentUser.Id;
        return db.Appointments.Where(x => x.ClientId == clientId);
    }

    private static IQueryable<Appointment> Filter(IQueryable<Appointment> query, AppointmentSearch search)
    {
        if (search.DateFrom is { } dateFrom)
        {
            var fromUtc = SalonClock.ToUtc(dateFrom, TimeOnly.MinValue);
            query = query.Where(x => x.StartsAtUtc >= fromUtc);
        }

        if (search.DateTo is { } dateTo)
        {
            var toUtc = SalonClock.ToUtc(dateTo.AddDays(1), TimeOnly.MinValue);
            query = query.Where(x => x.StartsAtUtc < toUtc);
        }

        if (search.ServiceId is not null)
        {
            query = query.Where(x => x.ServiceId == search.ServiceId);
        }

        if (search.EmployeeId is not null)
        {
            query = query.Where(x => x.EmployeeId == search.EmployeeId);
        }

        if (search.StatusId is not null)
        {
            query = query.Where(x => x.StatusId == search.StatusId);
        }

        if (!string.IsNullOrWhiteSpace(search.ClientName))
        {
            query = query.Where(x => (x.Client.FirstName + " " + x.Client.LastName).Contains(search.ClientName));
        }

        return query;
    }

    private AppointmentResponse WithRules(AppointmentResponse appointment)
    {
        var now = DateTime.UtcNow;
        return appointment with
        {
            CancelBlockReason = CancellationPolicy.GetBlockReason(
                appointment.StatusId, appointment.StartsAtUtc, currentUser.IsAdmin, now),
            CanPay = PaymentPolicy.CanPay(appointment.StatusId, appointment.StartsAtUtc, now)
        };
    }

    private static string Describe(Appointment appointment) =>
        $"Termin za uslugu {appointment.Service.Name} ({SalonClock.Format(appointment.StartsAtUtc)})";

    private static NotFoundException AppointmentNotFound() => new("Termin nije pronađen.");
}
