using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicProfiles.Persistence.Respositories;

public class UserRepository : IDisposable, IUserRepository
{
    protected readonly IApiDbContext _dbContext;
    private bool disposed = false;

    public UserRepository(IApiDbContext dbContext)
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

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

}
