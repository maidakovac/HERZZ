using System.Linq.Expressions;
using Herzz.Model.Paging;
using Herzz.Model.ServiceCategories;
using Herzz.Services.Crud;
using Herzz.Services.Database;

namespace Herzz.Services.ServiceCategories;

public sealed class ServiceCategoryService(HerzzDbContext db)
    : NamedCrudService<ServiceCategory, ServiceCategoryResponse, NameSearch, ServiceCategoryRequest>(db)
{
    protected override string NotFoundMessage => "Vrsta usluge nije pronađena.";
    protected override string InUseMessage => "Vrsta usluge se ne može obrisati jer sadrži usluge.";

    protected override Expression<Func<ServiceCategory, ServiceCategoryResponse>> ToResponse =>
        category => new ServiceCategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            IsInUse = Db.Services.Any(x => x.CategoryId == category.Id)
        };

    protected override async Task ApplyAsync(
        ServiceCategory entity, ServiceCategoryRequest request, CancellationToken cancellationToken)
    {
        entity.Name = await GetUniqueNameAsync(entity.Id, request.Name, cancellationToken);
        entity.Description = request.Description.Trim();
    }
}
