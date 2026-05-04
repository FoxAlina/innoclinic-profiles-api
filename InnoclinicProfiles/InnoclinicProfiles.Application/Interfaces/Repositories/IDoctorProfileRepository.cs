using InnoclinicProfiles.Domain.Entities;

namespace InnoclinicProfiles.Application.Interfaces.Repositories;

public interface IDoctorProfileRepository : IBaseRepository<DoctorProfile>
{
    Task<DoctorProfile?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<List<Office?>> GetOfficesByDoctorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<DoctorProfile?> GetByIdWithProfileOfficesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<DoctorProfile?> GetByIdRelationIncludingAsync(Guid id, CancellationToken cancellationToken = default);
}
