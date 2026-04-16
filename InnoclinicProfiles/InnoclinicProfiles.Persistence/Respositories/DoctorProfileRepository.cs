using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicProfiles.Persistence.Respositories;

public class DoctorProfileRepository : BaseRepository<DoctorProfile>, IDoctorProfileRepository
{
    public DoctorProfileRepository(IApiDbContext dbContext) : base(dbContext) { }

    public async Task DeleteAsync(Guid id)
    {
        DoctorProfile? doctorProfile = await _dbContext.DoctorProfiles.FirstOrDefaultAsync(u => u.Id == id);

        if (doctorProfile != null)
            _dbContext.DoctorProfiles.Remove(doctorProfile);
    }

    public async Task<IEnumerable<DoctorProfile>> GetAllAsync()
    {
        return await _dbContext.DoctorProfiles.ToListAsync();
    }

    public async Task<DoctorProfile?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        //return await _dbContext.DoctorProfiles.FirstOrDefaultAsync(o => o.GeneralProfile.Email == email, cancellationToken: cancellationToken);
        throw new NotImplementedException();
    }

    public async Task<DoctorProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.DoctorProfiles.FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public async Task<GeneralProfile?> GetGeneralProfileByDoctorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        //return await _dbContext.GeneralProfiles.FirstOrDefaultAsync(g => g.DoctorProfile != null && g.DoctorProfile.Id == id, cancellationToken: cancellationToken);
        throw new NotImplementedException();
    }

    public void Insert(DoctorProfile doctorProfile)
    {
        _dbContext.DoctorProfiles.Add(doctorProfile);
    }

    public void Update(DoctorProfile doctorProfile)
    {
        _dbContext.DoctorProfiles.Entry(doctorProfile).State = EntityState.Modified;
    }
}
