using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicProfiles.Persistence.Respositories;

public class UserRoleRepository : IDisposable, IUserRoleRepository
{
    protected readonly IApiDbContext _dbContext;
    private bool disposed = false;

    public UserRoleRepository(IApiDbContext dbContext)
    {
        _dbContext = dbContext;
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

    public async Task<IEnumerable<UserRole>> GetAllByRoleIdAsync(Guid roleId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserRoles.Where(t => t.RoleId == roleId).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<UserRole>> GetAllByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserRoles.Where(t => t.UserId == userId).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<string>> GetAllRoleNamesByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserRoles.Join(
            _dbContext.Roles,
            ur => ur.RoleId,
            r => r.Id,
            (ur, r) => new { ur, r }).
            Where(joined => joined.ur.UserId == userId)
            .Select(joined => joined.r.RoleName)
            .ToListAsync(cancellationToken);
    }

    public async Task<UserRole?> GetByUserIdRoleNameAsync(Guid userId, string name, CancellationToken cancellationToken = default)
    {
        return await _dbContext.UserRoles.Join(
            _dbContext.Roles,
            ur => ur.RoleId,
            r => r.Id,
            (ur, r) => new { ur, r})
            .Where(joined => joined.r.RoleName == name)
            .Select(joined => joined.ur)
            .FirstOrDefaultAsync(cancellationToken);
    }

}
