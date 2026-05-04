using InnoclinicProfiles.Domain.Entities;

namespace InnoclinicProfiles.Application.Interfaces.Repositories;

public interface IProfileOfficeRepository : IBaseRepository<ProfileOffice>
{
    public void UpdateRange(Guid generalProfileId, List<Guid?> officeIds);
}
