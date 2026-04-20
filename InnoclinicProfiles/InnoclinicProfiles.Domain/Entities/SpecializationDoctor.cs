using InnoclinicProfiles.Domain.Common;

namespace InnoclinicProfiles.Domain.Entities;

public class SpecializationDoctor : BaseEntity
{
    public Guid? DoctorProfileId { get; set; }
    public DoctorProfile? DoctorProfile { get; set; }
    public Guid? SpecializationId { get; set; }
    public Specialization? Specialization { get; set; }
}
