using Herzz.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Appointments;

/// <summary>
/// Zaključava radnicu i klijenta do kraja transakcije. Dvije istovremene rezervacije iste radnice
/// zato idu jedna za drugom, pa druga vidi termin koji je prva upisala.
/// </summary>
public sealed class ScheduleLock(HerzzDbContext db)
{
    public async Task AcquireAsync(int employeeId, int clientId, CancellationToken cancellationToken)
    {
        await db.Employees
            .FromSql($"SELECT * FROM Employees WITH (UPDLOCK) WHERE Id = {employeeId}")
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);
        await db.Users
            .FromSql($"SELECT * FROM Users WITH (UPDLOCK) WHERE Id = {clientId}")
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>Sprečava da dva istovremena zahtjeva otvore dvije uplate za isti termin.</summary>
    public async Task AcquireAppointmentAsync(int appointmentId, CancellationToken cancellationToken) =>
        await db.Appointments
            .FromSql($"SELECT * FROM Appointments WITH (UPDLOCK) WHERE Id = {appointmentId}")
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken);
}
