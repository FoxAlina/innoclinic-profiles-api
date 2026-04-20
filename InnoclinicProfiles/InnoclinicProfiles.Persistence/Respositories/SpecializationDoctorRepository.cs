using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicProfiles.Persistence.Respositories;

public class SpecializationDoctorRepository : BaseRepository<SpecializationDoctor>, ISpecializationDoctorRepository
{
    public SpecializationDoctorRepository(IApiDbContext dbContext) : base(dbContext) { }

    public override async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ProfileOffice? profileOffice = await _dbContext.ProfileOffices.FirstOrDefaultAsync(u => u.Id == id, cancellationToken: cancellationToken);

        if (profileOffice != null)
            _dbContext.ProfileOffices.Remove(profileOffice);
    }

    public override async Task<IEnumerable<SpecializationDoctor>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SpecializationDoctors.ToListAsync(cancellationToken: cancellationToken);
    }

    public override async Task<SpecializationDoctor?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.SpecializationDoctors.FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public override void Insert(SpecializationDoctor profileOffice)
    {
        _dbContext.SpecializationDoctors.Add(profileOffice);
    }

    public override void InsertRange(List<SpecializationDoctor> profileOffices)
    {
        _dbContext.SpecializationDoctors.AddRange(profileOffices);
    }

    public override void Update(SpecializationDoctor profileOffice)
    {
        _dbContext.SpecializationDoctors.Entry(profileOffice).State = EntityState.Modified;
    }

    public void UpdateRange(Guid doctorProfileId, List<Guid?> specializationIds)
    {
        List<SpecializationDoctor> newDoctorSpecializations = specializationIds
            .ExceptBy(_dbContext.SpecializationDoctors
                .Join(
                    specializationIds,
                    po => po.SpecializationId,
                    o => o,
                    (po, o) => po)
                .Where(po => po.DoctorProfileId == doctorProfileId)
                .Select(po => po.SpecializationId)
                .ToList(),
                specializationId => specializationId)
            .Select(spId => new SpecializationDoctor
            {
                DoctorProfileId = doctorProfileId,
                SpecializationId = spId
            })
            .ToList();

        foreach (var incomingProfileOffice in newDoctorSpecializations)
        {
            // Add new
            _dbContext.SpecializationDoctors.Add(incomingProfileOffice);
        }

        // Remove deleted entities
        var incomingProfileOfficeIds = new HashSet<Guid>(specializationIds.Where(p => p is not null).Select(p => p!.Value));

        var ProfileOfficesToRemove = _dbContext.SpecializationDoctors
            .Where(p => p.SpecializationId != null && p.DoctorProfileId == doctorProfileId && !incomingProfileOfficeIds.Contains(p.SpecializationId!.Value))
            .ToList();

        _dbContext.SpecializationDoctors.RemoveRange(ProfileOfficesToRemove);
    }

}
