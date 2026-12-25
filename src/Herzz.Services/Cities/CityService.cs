using System.Linq.Expressions;
using Herzz.Model.Cities;
using Herzz.Model.Paging;
using Herzz.Services.Crud;
using Herzz.Services.Database;

namespace Herzz.Services.Cities;

public sealed class CityService(HerzzDbContext db)
    : NamedCrudService<City, CityResponse, NameSearch, CityRequest>(db)
{
    protected override string NotFoundMessage => "Grad nije pronađen.";
    protected override string InUseMessage => "Grad se ne može obrisati jer ga koriste korisnici.";

    protected override Expression<Func<City, CityResponse>> ToResponse => city => new CityResponse
    {
        Id = city.Id,
        Name = city.Name,
        IsInUse = Db.Users.Any(x => x.CityId == city.Id)
    };

    protected override async Task ApplyAsync(City entity, CityRequest request, CancellationToken cancellationToken)
    {
        entity.Name = await GetUniqueNameAsync(entity.Id, request.Name, cancellationToken);
    }
}
