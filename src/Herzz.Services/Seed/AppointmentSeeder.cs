using Herzz.Model.Enums;
using Herzz.Services.Database;

namespace Herzz.Services.Seed;

/// <summary>Pravi prošle i buduće termine bez preklapanja, sa pratećim uplatama, bodovima i recenzijama.</summary>
internal sealed class AppointmentSeeder(
    HerzzDbContext db,
    User admin,
    User[] clients,
    User blockedClient,
    Employee[] employees,
    List<CancellationReason> reasons,
    LoyaltySettings loyaltySettings,
    DateTime now)
{
    private const int PastDays = 60;
    private const int FutureDays = 14;

    // Svaki peti termin ima recenziju, pa svaki klijent ima i ocijenjenih i neocijenjenih termina.
    private const int ReviewStep = 5;
    private const string Currency = "BAM";

    private static readonly (int Rating, string Comment)[] Reviews =
    [
        (5, "Prezadovoljna sam, dolazim opet!"),
        (4, "Odlična usluga i prijatan ambijent."),
        (5, "Ljubazno osoblje i savršen rezultat."),
        (3, "Usluga je dobra, ali sam malo čekala.")
    ];

    private readonly Dictionary<User, int> _points = clients.Append(blockedClient).ToDictionary(x => x, _ => 0);
    private bool _discountUsed;
    private int _number;

    public void AddAppointments()
    {
        var today = SalonClock.LocalDate(now);
        for (var offset = -PastDays; offset <= FutureDays; offset++)
        {
            var date = today.AddDays(offset);
            if (offset == 0 || date.DayOfWeek == DayOfWeek.Sunday)
            {
                continue;
            }

            for (var index = 0; index < employees.Length; index++)
            {
                if ((date.DayNumber + index) % 2 == 0)
                {
                    AddDay(employees[index], date, isPast: offset < 0);
                }
            }
        }
    }

    private void AddDay(Employee employee, DateOnly date, bool isPast)
    {
        var shiftStart = employee.WorkingHours.Single(x => x.DayOfWeek == date.DayOfWeek).StartsAt;
        AddAppointment(employee, date, shiftStart.AddHours(1), isPast);

        if (date.DayOfWeek != DayOfWeek.Saturday)
        {
            AddAppointment(employee, date, shiftStart.AddHours(4), isPast);
        }
    }

    private void AddAppointment(Employee employee, DateOnly date, TimeOnly time, bool isPast)
    {
        var number = _number++;
        var isNoShow = isPast && number % 25 == 12;
        var isCancelled = isPast && number % 10 == 7;
        var client = isNoShow ? blockedClient : clients[number % clients.Length];
        var service = employee.EmployeeServices.ElementAt(number % employee.EmployeeServices.Count).Service;

        var start = SalonClock.ToUtc(date, time);
        var latestCreation = now.AddDays(-1);
        var usualCreation = start.AddDays(-5);
        var appointment = new Appointment
        {
            Client = client,
            Employee = employee,
            Service = service,
            StartsAtUtc = start,
            EndsAtUtc = start.AddMinutes(service.DurationMinutes),
            Price = service.Price,
            CreatedAtUtc = usualCreation < latestCreation ? usualCreation : latestCreation,
            ReminderSentAtUtc = isPast && !isCancelled ? start.AddDays(-1) : null
        };
        db.Appointments.Add(appointment);
        ChangeStatus(appointment, AppointmentStatusCode.Created, client, appointment.CreatedAtUtc, "Rezervacija je kreirana.");

        if (!isPast)
        {
            if (number % 2 == 0)
            {
                Confirm(appointment);
            }

            return;
        }

        Confirm(appointment);
        if (isNoShow)
        {
            Pay(appointment, number);
            Cancel(appointment, admin, start.AddHours(1), reasons.Single(x => x.IsNoShow));
        }
        else if (isCancelled)
        {
            CancelByClient(appointment, number);
        }
        else
        {
            UseDiscount(appointment);
            Pay(appointment, number);
            Complete(appointment, number);
        }
    }

    private void Confirm(Appointment appointment)
    {
        var confirmedAt = appointment.CreatedAtUtc.AddHours(6);
        ChangeStatus(appointment, AppointmentStatusCode.Confirmed, admin, confirmedAt, "Salon je potvrdio termin.");
        db.Notifications.Add(new Notification
        {
            User = appointment.Client,
            Appointment = appointment,
            Title = "Termin je potvrđen",
            Text = $"Salon je potvrdio Vaš termin za uslugu {appointment.Service.Name}.",
            IsRead = appointment.StartsAtUtc < now,
            CreatedAtUtc = confirmedAt
        });
    }

    private Payment Pay(Appointment appointment, int number)
    {
        var paidAt = appointment.CreatedAtUtc.AddHours(8);
        var payment = new Payment
        {
            Amount = appointment.AmountDue,
            Currency = Currency,
            Status = PaymentStatus.Succeeded,
            StripeSessionId = $"seed_session_{number}",
            StripePaymentIntentId = $"seed_intent_{number}",
            CreatedAtUtc = paidAt,
            PaidAtUtc = paidAt
        };
        appointment.Payments.Add(payment);
        ChangeStatus(appointment, AppointmentStatusCode.Paid, appointment.Client, paidAt, "Termin je plaćen online.");
        return payment;
    }

    private void CancelByClient(Appointment appointment, int number)
    {
        var cancelledAt = appointment.StartsAtUtc.AddDays(-2);
        if (number % 20 == 7)
        {
            Pay(appointment, number).Refund = new Refund
            {
                Amount = appointment.AmountDue,
                Status = RefundStatus.Succeeded,
                StripeRefundId = $"seed_refund_{number}",
                CreatedAtUtc = cancelledAt,
                RequestedByUser = appointment.Client
            };
        }

        Cancel(appointment, appointment.Client, cancelledAt, reasons.First(x => !x.IsNoShow));
    }

    private static void Cancel(Appointment appointment, User changedBy, DateTime cancelledAt, CancellationReason reason)
    {
        appointment.CancellationReason = reason;
        ChangeStatus(appointment, AppointmentStatusCode.Cancelled, changedBy, cancelledAt, reason.Name);
    }

    private void UseDiscount(Appointment appointment)
    {
        if (_discountUsed || appointment.Client != clients[1]
            || _points[appointment.Client] < loyaltySettings.PointsForDiscount)
        {
            return;
        }

        _discountUsed = true;
        appointment.DiscountAmount = Math.Round(appointment.Price * loyaltySettings.DiscountPercent / 100, 2);
        AddPoints(appointment, -loyaltySettings.PointsForDiscount, LoyaltyTransactionType.Redeemed, appointment.CreatedAtUtc);
    }

    private void Complete(Appointment appointment, int number)
    {
        ChangeStatus(appointment, AppointmentStatusCode.Completed, admin, appointment.EndsAtUtc, "Usluga je izvršena.");

        var points = (int)(appointment.AmountDue / loyaltySettings.AmountPerPoint);
        if (points > 0)
        {
            AddPoints(appointment, points, LoyaltyTransactionType.Earned, appointment.EndsAtUtc);
        }

        if (number % ReviewStep == 0)
        {
            var (rating, comment) = Reviews[number / ReviewStep % Reviews.Length];
            appointment.Review = new Review
            {
                Rating = rating,
                Comment = comment,
                CreatedAtUtc = appointment.EndsAtUtc.AddHours(3)
            };
        }
    }

    private void AddPoints(Appointment appointment, int points, LoyaltyTransactionType type, DateTime createdAt)
    {
        _points[appointment.Client] += points;
        db.LoyaltyTransactions.Add(new LoyaltyTransaction
        {
            User = appointment.Client,
            Appointment = appointment,
            Points = points,
            Type = type,
            CreatedAtUtc = createdAt
        });
    }

    private static void ChangeStatus(
        Appointment appointment, AppointmentStatusCode status, User changedBy, DateTime changedAt, string note)
    {
        appointment.StatusId = status;
        appointment.StatusHistory.Add(new AppointmentStatusHistoryEntry
        {
            StatusId = status,
            ChangedByUser = changedBy,
            ChangedAtUtc = changedAt,
            Note = note
        });
    }
}
