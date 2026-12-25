using System.Globalization;
using System.Net;
using Herzz.Model.Messages;
using Herzz.Services.Database;

namespace Herzz.Services.Messaging;

public static class EmailTemplates
{
    public static EmailMessage PasswordReset(string email, string firstName, string code, int validMinutes) => new()
    {
        To = email,
        Subject = "HERZZ – kod za novu lozinku",
        HtmlBody = $"""
            <p>Poštovana/i {WebUtility.HtmlEncode(firstName)},</p>
            <p>Vaš kod za postavljanje nove lozinke je:</p>
            <p style="font-size:24px;letter-spacing:4px"><strong>{code}</strong></p>
            <p>Kod vrijedi {validMinutes} minuta. Ako niste tražili novu lozinku, zanemarite ovu poruku.</p>
            <p>Salon HERZZ</p>
            """
    };

    public static EmailMessage Appointment(Appointment appointment, string title, string statusName) => new()
    {
        To = appointment.Client.Email,
        Subject = $"HERZZ – {title}",
        HtmlBody = $"""
            <p>Poštovana/i {WebUtility.HtmlEncode(appointment.Client.FirstName)},</p>
            <p><strong>{WebUtility.HtmlEncode(title)}.</strong></p>
            <table cellpadding="6">
            {Row("Usluga", appointment.Service.Name)}
            {Row("Datum i vrijeme", SalonClock.Format(appointment.StartsAtUtc))}
            {Row("Radnica", $"{appointment.Employee.FirstName} {appointment.Employee.LastName}")}
            {Row("Iznos", $"{appointment.AmountDue.ToString("0.00", CultureInfo.InvariantCulture)} KM")}
            {Row("Status", statusName)}
            {(appointment.CancellationReason is null ? string.Empty : Row("Razlog otkazivanja", appointment.CancellationReason.Name))}
            </table>
            <p>Salon HERZZ</p>
            """
    };

    private static string Row(string label, string value) =>
        $"<tr><td>{label}</td><td><strong>{WebUtility.HtmlEncode(value)}</strong></td></tr>";
}
