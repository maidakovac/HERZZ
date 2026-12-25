using System.Linq.Expressions;
using Herzz.Model.CancellationReasons;
using Herzz.Model.Paging;
using Herzz.Services.Crud;
using Herzz.Services.Database;

namespace Herzz.Services.CancellationReasons;

public sealed class CancellationReasonService(HerzzDbContext db)
    : NamedCrudService<CancellationReason, CancellationReasonResponse, NameSearch, CancellationReasonRequest>(db)
{
    protected override string NotFoundMessage => "Razlog otkazivanja nije pronađen.";
    protected override string InUseMessage => "Razlog se ne može obrisati jer ga koriste otkazani termini.";

    protected override Expression<Func<CancellationReason, CancellationReasonResponse>> ToResponse =>
        reason => new CancellationReasonResponse
        {
            Id = reason.Id,
            Name = reason.Name,
            IsNoShow = reason.IsNoShow,
            IsInUse = Db.Appointments.Any(x => x.CancellationReasonId == reason.Id)
        };

    protected override async Task ApplyAsync(
        CancellationReason entity, CancellationReasonRequest request, CancellationToken cancellationToken)
    {
        entity.Name = await GetUniqueNameAsync(entity.Id, request.Name, cancellationToken);
        entity.IsNoShow = request.IsNoShow;
    }
}
