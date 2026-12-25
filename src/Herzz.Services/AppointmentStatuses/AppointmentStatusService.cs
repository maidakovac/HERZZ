using System.Linq.Expressions;
using Herzz.Model.AppointmentStatuses;
using Herzz.Model.Enums;
using Herzz.Model.Exceptions;
using Herzz.Model.Paging;
using Herzz.Services.Database;
using Herzz.Services.Paging;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.AppointmentStatuses;

/// <summary>Statusi su vezani za poslovnu logiku, pa se mijenjaju samo naziv i opis.</summary>
public sealed class AppointmentStatusService(HerzzDbContext db)
{
    private static readonly Expression<Func<AppointmentStatus, AppointmentStatusResponse>> ToResponse =
        status => new AppointmentStatusResponse
        {
            Id = status.Id,
            Name = status.Name,
            Description = status.Description
        };

    public Task<PagedResult<AppointmentStatusResponse>> SearchAsync(
        NameSearch search, CancellationToken cancellationToken)
    {
        var query = db.AppointmentStatuses.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search.Name))
        {
            query = query.Where(x => x.Name.Contains(search.Name));
        }

        query = search.SortByName ? query.OrderBy(x => x.Name) : query.OrderBy(x => x.Id);
        return query.Select(ToResponse).ToPagedResultAsync(search, cancellationToken);
    }

    public async Task<AppointmentStatusResponse> UpdateAsync(
        AppointmentStatusCode id, AppointmentStatusRequest request, CancellationToken cancellationToken)
    {
        var status = await db.AppointmentStatuses.FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
            ?? throw new NotFoundException("Status nije pronađen.");

        var name = request.Name.Trim();
        if (await db.AppointmentStatuses.AnyAsync(x => x.Name == name && x.Id != id, cancellationToken))
        {
            throw new FieldValidationException(nameof(request.Name), "Status sa ovim nazivom već postoji.");
        }

        status.Name = name;
        status.Description = request.Description.Trim();
        await db.SaveChangesAsync(cancellationToken);

        return new AppointmentStatusResponse { Id = status.Id, Name = status.Name, Description = status.Description };
    }
}
