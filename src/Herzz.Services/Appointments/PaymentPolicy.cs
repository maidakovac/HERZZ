using Herzz.Model.Enums;

namespace Herzz.Services.Appointments;

public static class PaymentPolicy
{
    public static bool CanPay(AppointmentStatusCode status, DateTime startsAtUtc, DateTime now) =>
        AppointmentStateMachine.CanMove(status, AppointmentStatusCode.Paid) && startsAtUtc > now;
}
