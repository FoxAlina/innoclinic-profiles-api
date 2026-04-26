using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicProfiles.Persistence.Respositories;

public class DoctorProfileRepository : BaseRepository<DoctorProfile>, IDoctorProfileRepository
{
    public DoctorProfileRepository(IApiDbContext dbContext) : base(dbContext) { }

    public override async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        DoctorProfile? doctorProfile = await _dbContext.DoctorProfiles.FirstOrDefaultAsync(u => u.Id == id, cancellationToken: cancellationToken);

        if (doctorProfile != null)
            _dbContext.DoctorProfiles.Remove(doctorProfile);
    }

    public override async Task<IEnumerable<DoctorProfile>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.DoctorProfiles.ToListAsync(cancellationToken: cancellationToken);
    }

    public async Task<DoctorProfile?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _dbContext.DoctorProfiles.FirstOrDefaultAsync(o => o.Email == email, cancellationToken: cancellationToken);
    }

    public override async Task<DoctorProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.DoctorProfiles.FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public async Task<DoctorProfile?> GetByIdWithProfileOfficesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.DoctorProfiles
            .Include(gp => gp.ProfileOffices)
            .ThenInclude(po => po.Office)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public async Task<DoctorProfile?> GetByIdRelationIncludingAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.DoctorProfiles
            .Include(gp => gp.ProfileOffices)
            .ThenInclude(po => po.Office)
            .Include(gp => gp.SpecializationDoctors)
            .ThenInclude(sd => sd.Specialization)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public async Task<List<Office?>> GetOfficesByDoctorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ProfileOffices
            .Where(po => po.GeneralProfileId == id)
            .Select(po => po.Office)
            .ToListAsync(cancellationToken);
    }

    public override void Insert(DoctorProfile doctorProfile)
    {
        _dbContext.DoctorProfiles.Add(doctorProfile);
    }

    public override void Update(DoctorProfile doctorProfile)
    {
        _dbContext.DoctorProfiles.Entry(doctorProfile).State = EntityState.Modified;
    }

}
