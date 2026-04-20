using InnoclinicProfiles.Domain.Entities;

namespace InnoclinicProfiles.Application.Interfaces.Repositories;

public interface IOfficeRepository : IBaseRepository<Office>
{
    Task<Office?> GetByAddressAsync(string address, CancellationToken cancellationToken = default);
}
