using InnoclinicProfiles.Domain.Entities;

namespace InnoclinicProfiles.Application.Interfaces.Repositories;

public interface IGeneralProfileRepository : IBaseRepository<GeneralProfile>
{
    Task<GeneralProfile?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
}
