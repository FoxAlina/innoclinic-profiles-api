using InnoclinicProfiles.Application.Common.FilteringOptions;
using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Domain.Common;
using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicProfiles.Persistence.Respositories;

public class BaseRepository<T> : IBaseRepository<T>, IDisposable where T : BaseEntity
{
    protected readonly IApiDbContext _dbContext;    
    private bool disposed = false;

    public BaseRepository(IApiDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        var entries = _dbContext.ChangeTracker.Entries<T>()
            .Where(e => e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            entry.Entity.UpdateDateTime = DateTime.UtcNow;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!disposed && disposing)
            _dbContext.Dispose();

        disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    public virtual Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public virtual Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public virtual void Insert(T entity)
    {
        throw new NotImplementedException();
    }

    public virtual void InsertRange(List<T> entities)
    {
        throw new NotImplementedException();
    }

    public virtual void Update(T entity)
    {
        throw new NotImplementedException();
    }

    public virtual Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public virtual Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public virtual Task<bool> IdsExistAsync(List<Guid> ids)
    {
        throw new NotImplementedException();
    }

    public Task<IQueryable<T>> GetAllFilteredAsync(QueryFilter queryFilter, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
