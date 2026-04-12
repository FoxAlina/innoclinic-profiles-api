using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicProfiles.Persistence.Respositories;

public class GeneralProfileRepository : BaseRepository<GeneralProfile>, IGeneralProfileRepository
{
    public GeneralProfileRepository(IApiDbContext dbContext) : base(dbContext) { }

    public async Task DeleteAsync(Guid id)
    {
        GeneralProfile? generalProfile = await _dbContext.GeneralProfiles.FirstOrDefaultAsync(u => u.Id == id);

        if (generalProfile != null)
            _dbContext.GeneralProfiles.Remove(generalProfile);
    }

    public async Task<IEnumerable<GeneralProfile>> GetAllAsync()
    {
        return await _dbContext.GeneralProfiles.ToListAsync();
    }

    public async Task<GeneralProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.GeneralProfiles.FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<GeneralProfile?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbContext.GeneralProfiles.FirstOrDefaultAsync(o => o.Email == email);
    }

    public void Insert(GeneralProfile generalProfile)
    {
        _dbContext.GeneralProfiles.Add(generalProfile);
    }

    public void Update(GeneralProfile generalProfile)
    {
        _dbContext.GeneralProfiles.Entry(generalProfile).State = EntityState.Modified;
    }
}
