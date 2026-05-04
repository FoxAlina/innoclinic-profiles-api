using InnoclinicProfiles.Domain.Entities;

namespace InnoclinicProfiles.Application.Interfaces.Repositories;

public interface ISpecializationDoctorRepository : IBaseRepository<SpecializationDoctor>
{
    public void UpdateRange(Guid doctorProfileId, List<Guid?> specializationIds);
}
