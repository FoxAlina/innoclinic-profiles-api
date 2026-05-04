using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicProfiles.Persistence.Respositories;

public class GeneralProfileRepository : BaseRepository<GeneralProfile>, IGeneralProfileRepository
{
    public GeneralProfileRepository(IApiDbContext dbContext) : base(dbContext) { }

    public override async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        GeneralProfile? generalProfile = await _dbContext.GeneralProfiles.FirstOrDefaultAsync(u => u.Id == id, cancellationToken: cancellationToken);

        if (generalProfile != null)
            _dbContext.GeneralProfiles.Remove(generalProfile);
    }

    public override async Task<IEnumerable<GeneralProfile>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.GeneralProfiles.ToListAsync(cancellationToken: cancellationToken);
    }

    public override async Task<GeneralProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.GeneralProfiles.FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public async Task<GeneralProfile?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbContext.GeneralProfiles.FirstOrDefaultAsync(o => o.Email == email, cancellationToken: cancellationToken);
    }

    public override void Insert(GeneralProfile generalProfile)
    {
        _dbContext.GeneralProfiles.Add(generalProfile);
    }

    public override void Update(GeneralProfile generalProfile)
    {
        _dbContext.GeneralProfiles.Entry(generalProfile).State = EntityState.Modified;
    }
}
