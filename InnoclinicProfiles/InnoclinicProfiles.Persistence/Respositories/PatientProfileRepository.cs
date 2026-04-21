using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicProfiles.Persistence.Respositories;

public class PatientProfileRepository : BaseRepository<PatientProfile>, IPatientProfileRepository
{
    public PatientProfileRepository(IApiDbContext dbContext) : base(dbContext) { }

    public override async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        PatientProfile? patientProfile = await _dbContext.PatientProfiles.FirstOrDefaultAsync(u => u.Id == id, cancellationToken: cancellationToken);

        if (patientProfile != null)
            _dbContext.PatientProfiles.Remove(patientProfile);
    }

    public override async Task<IEnumerable<PatientProfile>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.PatientProfiles.ToListAsync(cancellationToken: cancellationToken);
    }

    public async Task<PatientProfile?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbContext.PatientProfiles.FirstOrDefaultAsync(o => o.Email == email, cancellationToken: cancellationToken);
    }

    public override async Task<PatientProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.PatientProfiles.FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public async Task<PatientProfile?> GetByIdWithProfileOfficesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.PatientProfiles
            .Include(gp => gp.ProfileOffices)
            .ThenInclude(po => po.Office)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public async Task<PatientProfile?> GetByIdRelationIncludingAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.PatientProfiles
            .Include(gp => gp.ProfileOffices)
            .ThenInclude(po => po.Office)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public async Task<List<Office?>> GetOfficesByPatientIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ProfileOffices
            .Where(po => po.GeneralProfileId == id)
            .Select(po => po.Office)
            .ToListAsync(cancellationToken);
    }

    public override void Insert(PatientProfile patientProfile)
    {
        _dbContext.PatientProfiles.Add(patientProfile);
    }

    public override void Update(PatientProfile patientProfile)
    {
        _dbContext.PatientProfiles.Entry(patientProfile).State = EntityState.Modified;
    }
}