using InnoclinicProfiles.Application.Common.FilteringOptions;
using InnoclinicProfiles.Domain.Common;
using System.Linq;

namespace InnoclinicProfiles.Application.Interfaces.Repositories;

public interface IBaseRepository<T> where T : BaseEntity
{
    Task SaveAsync(CancellationToken cancellationToken = default);


    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IQueryable<T>> GetAllFilteredAsync(QueryFilter queryFilter, CancellationToken cancellationToken = default);
    Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    void Insert(T entity);
    void InsertRange(List<T> entities);
    void Update(T entity);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> IdsExistAsync(List<Guid> ids);
}
