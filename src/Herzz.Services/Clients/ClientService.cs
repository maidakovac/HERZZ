using Herzz.Model.Clients;
using Herzz.Model.Constants;
using Herzz.Model.Paging;
using Herzz.Services.Database;
using Herzz.Services.Paging;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Clients;

public sealed class ClientService(HerzzDbContext db)
{
    public Task<PagedResult<ClientResponse>> SearchAsync(NameSearch search, CancellationToken cancellationToken)
    {
        var query = db.Users.Where(x => x.UserRoles.Any(link => link.Role.Name == RoleNames.Client));
        if (!string.IsNullOrWhiteSpace(search.Name))
        {
            query = query.Where(x => (x.FirstName + " " + x.LastName).Contains(search.Name));
        }

        query = search.SortByName
            ? query.OrderBy(x => x.FirstName).ThenBy(x => x.LastName)
            : query.OrderByDescending(x => x.Id);

        return query
            .Select(user => new ClientResponse
            {
                Id = user.Id,
                FullName = user.FirstName + " " + user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                ImageId = user.ImageId,
                IsBlocked = db.BlacklistEntries.Any(x => x.UserId == user.Id && x.RemovedAtUtc == null)
            })
            .ToPagedResultAsync(search, cancellationToken);
    }
}
