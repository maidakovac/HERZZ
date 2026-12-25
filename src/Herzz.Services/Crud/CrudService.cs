using System.Linq.Expressions;
using Herzz.Model.Crud;
using Herzz.Model.Exceptions;
using Herzz.Model.Paging;
using Herzz.Services.Database;
using Herzz.Services.Paging;
using Microsoft.EntityFrameworkCore;

namespace Herzz.Services.Crud;

/// <summary>Zajednički tok za pregled, dodavanje, izmjenu i brisanje. Nasljednici opisuju samo razlike.</summary>
public abstract class CrudService<TEntity, TResponse, TSearch, TRequest>(HerzzDbContext db)
    : ICrudService<TResponse, TSearch, TRequest>
    where TEntity : class, IEntity, new()
    where TResponse : class, ICrudResponse
    where TSearch : PagedQuery
{
    protected HerzzDbContext Db { get; } = db;

    protected abstract Expression<Func<TEntity, TResponse>> ToResponse { get; }
    protected abstract string NotFoundMessage { get; }
    protected abstract string InUseMessage { get; }

    public Task<PagedResult<TResponse>> SearchAsync(TSearch search, CancellationToken cancellationToken) =>
        Sort(Filter(OnlyVisible(Db.Set<TEntity>()), search), search)
            .Select(ToResponse)
            .ToPagedResultAsync(search, cancellationToken);

    public async Task<TResponse> GetAsync(int id, CancellationToken cancellationToken) =>
        await OnlyVisible(Db.Set<TEntity>())
            .Where(x => x.Id == id)
            .Select(ToResponse)
            .FirstOrDefaultAsync(cancellationToken)
        ?? throw new NotFoundException(NotFoundMessage);

    public async Task<TResponse> CreateAsync(TRequest request, CancellationToken cancellationToken)
    {
        var entity = new TEntity();
        await ApplyAsync(entity, request, cancellationToken);
        Db.Add(entity);
        await Db.SaveChangesAsync(cancellationToken);
        return await GetAsync(entity.Id, cancellationToken);
    }

    public async Task<TResponse> UpdateAsync(int id, TRequest request, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        await ApplyAsync(entity, request, cancellationToken);
        await Db.SaveChangesAsync(cancellationToken);
        return await GetAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var response = await GetAsync(id, cancellationToken);
        if (response.IsInUse)
        {
            throw new BusinessException(InUseMessage);
        }

        var entity = await FindAsync(id, cancellationToken);
        Db.Remove(entity);
        OnDeleting(entity);
        await Db.SaveChangesAsync(cancellationToken);
    }

    protected abstract IQueryable<TEntity> Filter(IQueryable<TEntity> query, TSearch search);

    /// <summary>Provjerava zahtjev i prepisuje podatke u entitet, bez snimanja.</summary>
    protected abstract Task ApplyAsync(TEntity entity, TRequest request, CancellationToken cancellationToken);

    protected virtual IQueryable<TEntity> Sort(IQueryable<TEntity> query, TSearch search) =>
        query.OrderByDescending(x => x.Id);

    protected virtual IQueryable<TEntity> OnlyVisible(IQueryable<TEntity> query) => query;

    protected virtual IQueryable<TEntity> IncludeForEdit(IQueryable<TEntity> query) => query;

    protected virtual void OnDeleting(TEntity entity)
    {
    }

    protected async Task<TEntity> FindAsync(int id, CancellationToken cancellationToken) =>
        await IncludeForEdit(Db.Set<TEntity>()).FirstOrDefaultAsync(x => x.Id == id, cancellationToken)
        ?? throw new NotFoundException(NotFoundMessage);
}
