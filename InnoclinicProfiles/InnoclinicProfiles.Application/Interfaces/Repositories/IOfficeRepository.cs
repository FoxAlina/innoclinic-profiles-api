using InnoclinicProfiles.Domain.Entities;

namespace InnoclinicProfiles.Application.Interfaces.Repositories;

public interface IOfficeRepository : IBaseRepository<Office>
{
    Task<IEnumerable<Office>> GetAllAsync();
    Task<Office?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Office?> GetByAddressAsync(string address, CancellationToken cancellationToken = default);
    void Insert(Office office);
    void Update(Office office);
    Task DeleteAsync(Guid id);
}
