using InnoclinicProfiles.Domain.Entities;

namespace InnoclinicProfiles.Application.Interfaces.Repositories;

public interface IGeneralProfileRepository : IBaseRepository<GeneralProfile>
{
    Task<IEnumerable<GeneralProfile>> GetAllAsync();
    Task<GeneralProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<GeneralProfile?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    void Insert(GeneralProfile generalProfile);
    void Update(GeneralProfile generalProfile);
    Task DeleteAsync(Guid id);
}
