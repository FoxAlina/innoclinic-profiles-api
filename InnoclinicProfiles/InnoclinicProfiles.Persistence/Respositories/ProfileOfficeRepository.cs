using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;

namespace InnoclinicProfiles.Persistence.Respositories;

public class ProfileOfficeRepository : BaseRepository<ProfileOffice>, IProfileOfficeRepository
{
    public ProfileOfficeRepository(IApiDbContext dbContext) : base(dbContext) { }

    public override async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        ProfileOffice? profileOffice = await _dbContext.ProfileOffices.FirstOrDefaultAsync(u => u.Id == id, cancellationToken: cancellationToken);

        if (profileOffice != null)
            _dbContext.ProfileOffices.Remove(profileOffice);
    }

    public override async Task<IEnumerable<ProfileOffice>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.ProfileOffices.ToListAsync(cancellationToken: cancellationToken);
    }

    public override async Task<ProfileOffice?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ProfileOffices.FirstOrDefaultAsync(o => o.Id == id, cancellationToken: cancellationToken);
    }

    public override void Insert(ProfileOffice profileOffice)
    {
        _dbContext.ProfileOffices.Add(profileOffice);
    }

    public override void InsertRange(List<ProfileOffice> profileOffices)
    {
        _dbContext.ProfileOffices.AddRange(profileOffices);
    }

    public override void Update(ProfileOffice profileOffice)
    {
        _dbContext.ProfileOffices.Entry(profileOffice).State = EntityState.Modified;
    }

    public void UpdateRange(Guid generalProfileId, List<Guid?> officeIds)
    {
        List<ProfileOffice> newProfileOffices = officeIds
            .ExceptBy(_dbContext.ProfileOffices
                .Join(
                    officeIds,
                    po => po.OfficeId,
                    o => o,
                    (po, o) => po)
                .Where(po => po.GeneralProfileId == generalProfileId)
                .Select(po => po.OfficeId)
                .ToList(), 
                officeId => officeId)
            .Select(oId => new ProfileOffice
            {
                GeneralProfileId = generalProfileId,
                OfficeId = oId
            })
            .ToList();

        foreach (var incomingProfileOffice in newProfileOffices)
        {
            // Add new
            _dbContext.ProfileOffices.Add(incomingProfileOffice);
        }

        // Remove deleted entities
        var incomingProfileOfficeIds = new HashSet<Guid>(officeIds.Where(p => p is not null).Select(p => p!.Value));

        var ProfileOfficesToRemove = _dbContext.ProfileOffices
            .Where(p => p.OfficeId != null && p.GeneralProfileId == generalProfileId && !incomingProfileOfficeIds.Contains(p.OfficeId!.Value))
            .ToList();

        _dbContext.ProfileOffices.RemoveRange(ProfileOfficesToRemove);
    }

}
