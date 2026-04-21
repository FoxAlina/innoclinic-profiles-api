using InnoclinicProfiles.Domain.Entities;

namespace InnoclinicProfiles.Application.Interfaces.Repositories;

public interface IPatientProfileRepository : IBaseRepository<PatientProfile>
{
    Task<PatientProfile?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<List<Office?>> GetOfficesByPatientIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PatientProfile?> GetByIdWithProfileOfficesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PatientProfile?> GetByIdRelationIncludingAsync(Guid id, CancellationToken cancellationToken = default);
}