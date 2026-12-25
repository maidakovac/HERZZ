using Herzz.Model.Paging;

namespace Herzz.Services.Crud;

public interface ICrudService<TResponse, in TSearch, in TRequest>
{
    Task<PagedResult<TResponse>> SearchAsync(TSearch search, CancellationToken cancellationToken);
    Task<TResponse> GetAsync(int id, CancellationToken cancellationToken);
    Task<TResponse> CreateAsync(TRequest request, CancellationToken cancellationToken);
    Task<TResponse> UpdateAsync(int id, TRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
