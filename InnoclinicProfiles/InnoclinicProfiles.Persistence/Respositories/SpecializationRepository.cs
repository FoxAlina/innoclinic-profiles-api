using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicProfiles.Persistence.Respositories;

public class SpecializationRepository : BaseRepository<Specialization>, ISpecializationRepository
{
    public SpecializationRepository(IApiDbContext dbContext) : base(dbContext) { }

    public override async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        Specialization? specialization = await _dbContext.Specializations.FirstOrDefaultAsync(u => u.Id == id, cancellationToken: cancellationToken);

        if (specialization != null)
            _dbContext.Specializations.Remove(specialization);
    }

    public override async Task<IEnumerable<Specialization>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Specializations.ToListAsync(cancellationToken: cancellationToken);
    }

    public override async Task<Specialization?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Specializations.FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public override void Insert(Specialization specialization)
    {
        _dbContext.Specializations.Add(specialization);
    }

    public override void Update(Specialization specialization)
    {
        _dbContext.Specializations.Entry(specialization).State = EntityState.Modified;
    }

    public async override Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Specializations.AnyAsync(d => d.Id == id, cancellationToken);
    }

}
