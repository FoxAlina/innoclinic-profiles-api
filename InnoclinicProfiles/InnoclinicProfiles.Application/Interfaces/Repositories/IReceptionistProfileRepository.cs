using InnoclinicProfiles.Domain.Entities;

namespace InnoclinicProfiles.Application.Interfaces.Repositories;

public interface IReceptionistProfileRepository : IBaseRepository<ReceptionistProfile>
{
    Task<ReceptionistProfile?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<List<Office?>> GetOfficesByReceptionistIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ReceptionistProfile?> GetByIdWithProfileOfficesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ReceptionistProfile?> GetByIdRelationIncludingAsync(Guid id, CancellationToken cancellationToken = default);
}