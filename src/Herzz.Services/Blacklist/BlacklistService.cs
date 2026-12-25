using System.Linq.Expressions;
using Herzz.Model.Blacklist;
using Herzz.Model.Constants;
using Herzz.Model.Exceptions;
using Herzz.Model.Paging;
using Herzz.Services.Auth;
using Herzz.Services.Database;
using Herzz.Services.Paging;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Blacklist;

public sealed class BlacklistService(HerzzDbContext db, CurrentUser currentUser)
{
    private static readonly Expression<Func<BlacklistEntry, BlacklistEntryResponse>> ToResponse =
        entry => new BlacklistEntryResponse
        {
            Id = entry.Id,
            ClientId = entry.UserId,
            ClientName = entry.User.FirstName + " " + entry.User.LastName,
            Reason = entry.Reason,
            CreatedAtUtc = entry.CreatedAtUtc,
            CreatedByName = entry.CreatedByUser.FirstName + " " + entry.CreatedByUser.LastName,
            RemovedAtUtc = entry.RemovedAtUtc,
            RemovedByName = entry.RemovedByUser == null
                ? null
                : entry.RemovedByUser.FirstName + " " + entry.RemovedByUser.LastName
        };

    public Task<PagedResult<BlacklistEntryResponse>> SearchAsync(
        BlacklistSearch search, CancellationToken cancellationToken)
    {
        var query = db.BlacklistEntries.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search.ClientName))
        {
            query = query.Where(x => (x.User.FirstName + " " + x.User.LastName).Contains(search.ClientName));
        }

        if (search.IsActive is not null)
        {
            query = query.Where(x => (x.RemovedAtUtc == null) == search.IsActive);
        }

        return query
            .OrderByDescending(x => x.Id)
            .Select(ToResponse)
            .ToPagedResultAsync(search, cancellationToken);
    }

    public async Task<BlacklistEntryResponse> BlockAsync(
        BlockClientRequest request, CancellationToken cancellationToken)
    {
        var isClient = await db.UserRoles.AnyAsync(
            x => x.UserId == request.ClientId && x.Role.Name == RoleNames.Client, cancellationToken);
        if (!isClient)
        {
            throw new FieldValidationException(nameof(request.ClientId), "Odabrani klijent ne postoji.");
        }

        if (await db.BlacklistEntries.AnyAsync(
            x => x.UserId == request.ClientId && x.RemovedAtUtc == null, cancellationToken))
        {
            throw new BusinessException("Klijent je već blokiran.");
        }

        var entry = new BlacklistEntry
        {
            UserId = request.ClientId,
            Reason = request.Reason.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedByUserId = currentUser.Id
        };
        db.BlacklistEntries.Add(entry);
        Notify(entry.UserId, "Rezervacije su onemogućene", $"Razlog: {entry.Reason} Za pomoć se obratite salonu.");
        await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(entry.Id, cancellationToken);
    }

    public async Task<BlacklistEntryResponse> UnblockAsync(int id, CancellationToken cancellationToken)
    {
        var entry = await db.BlacklistEntries.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new NotFoundException("Blokada nije pronađena.");
        if (entry.RemovedAtUtc is not null)
        {
            throw new BusinessException("Blokada je već uklonjena.");
        }

        entry.RemovedAtUtc = DateTime.UtcNow;
        entry.RemovedByUserId = currentUser.Id;
        Notify(entry.UserId, "Rezervacije su ponovo omogućene", "Ponovo možete rezervisati termine u aplikaciji.");
        await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(id, cancellationToken);
    }

    private Task<BlacklistEntryResponse> GetAsync(int id, CancellationToken cancellationToken) =>
        db.BlacklistEntries.Where(x => x.Id == id).Select(ToResponse).FirstAsync(cancellationToken);

    private void Notify(int userId, string title, string text) => db.Notifications.Add(new Notification
    {
        UserId = userId,
        Title = title,
        Text = text,
        CreatedAtUtc = DateTime.UtcNow
    });
}
