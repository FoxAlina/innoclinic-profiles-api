using InnoclinicProfiles.Domain.Entities;

namespace InnoclinicProfiles.Application.Interfaces.Repositories;

public interface IDoctorProfileRepository : IBaseRepository<DoctorProfile>
{
    Task<IEnumerable<DoctorProfile>> GetAllAsync();
    Task<DoctorProfile?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    void Insert(DoctorProfile doctorProfile);
    void Update(DoctorProfile doctorProfile);  
    Task DeleteAsync(Guid id);
}
