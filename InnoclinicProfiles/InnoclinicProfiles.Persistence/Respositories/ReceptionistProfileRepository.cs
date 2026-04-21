using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicProfiles.Persistence.Respositories;

public class ReceptionistProfileRepository : BaseRepository<ReceptionistProfile>, IReceptionistProfileRepository
{
    public ReceptionistProfileRepository(IApiDbContext dbContext) : base(dbContext) { }

    public override async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ReceptionistProfile? patientProfile = await _dbContext.ReceptionistProfiles.FirstOrDefaultAsync(u => u.Id == id, cancellationToken: cancellationToken);

        if (patientProfile != null)
            _dbContext.ReceptionistProfiles.Remove(patientProfile);
    }

    public override async Task<IEnumerable<ReceptionistProfile>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.ReceptionistProfiles.ToListAsync(cancellationToken: cancellationToken);
    }

    public async Task<ReceptionistProfile?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ReceptionistProfiles.FirstOrDefaultAsync(o => o.Email == email, cancellationToken: cancellationToken);
    }

    public override async Task<ReceptionistProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ReceptionistProfiles.FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public async Task<ReceptionistProfile?> GetByIdWithProfileOfficesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ReceptionistProfiles
            .Include(gp => gp.ProfileOffices)
            .ThenInclude(po => po.Office)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public async Task<ReceptionistProfile?> GetByIdRelationIncludingAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ReceptionistProfiles
            .Include(gp => gp.ProfileOffices)
            .ThenInclude(po => po.Office)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public async Task<List<Office?>> GetOfficesByReceptionistIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ProfileOffices
            .Where(po => po.GeneralProfileId == id)
            .Select(po => po.Office)
            .ToListAsync(cancellationToken);
    }

    public override void Insert(ReceptionistProfile patientProfile)
    {
        _dbContext.ReceptionistProfiles.Add(patientProfile);
    }

    public override void Update(ReceptionistProfile patientProfile)
    {
        _dbContext.ReceptionistProfiles.Entry(patientProfile).State = EntityState.Modified;
    }
}