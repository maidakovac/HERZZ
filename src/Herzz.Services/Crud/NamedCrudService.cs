using Herzz.Model.Crud;
using Herzz.Model.Exceptions;
using Herzz.Model.Paging;
using Herzz.Services.Database;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Crud;

/// <summary>CRUD za entitete sa jedinstvenim nazivom.</summary>
public abstract class NamedCrudService<TEntity, TResponse, TSearch, TRequest>(HerzzDbContext db)
    : CrudService<TEntity, TResponse, TSearch, TRequest>(db)
    where TEntity : class, INamedEntity, new()
    where TResponse : class, ICrudResponse
    where TSearch : NameSearch
{
    protected override IQueryable<TEntity> Filter(IQueryable<TEntity> query, TSearch search) =>
        string.IsNullOrWhiteSpace(search.Name) ? query : query.Where(x => x.Name.Contains(search.Name));

    protected override IQueryable<TEntity> Sort(IQueryable<TEntity> query, TSearch search) =>
        search.SortByName ? query.OrderBy(x => x.Name) : base.Sort(query, search);

    protected async Task<string> GetUniqueNameAsync(int id, string name, CancellationToken cancellationToken)
    {
        var trimmedName = name.Trim();
        if (await Db.Set<TEntity>().AnyAsync(x => x.Name == trimmedName && x.Id != id, cancellationToken))
        {
            throw new FieldValidationException(nameof(INamedEntity.Name), "Zapis sa ovim nazivom već postoji.");
        }

        return trimmedName;
    }
}
