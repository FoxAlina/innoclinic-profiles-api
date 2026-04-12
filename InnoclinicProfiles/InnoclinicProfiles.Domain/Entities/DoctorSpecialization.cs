using InnoclinicProfiles.Domain.Common;

namespace InnoclinicProfiles.Domain.Entities;

public class DoctorSpecialization : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public Guid DoctorProfileId { get; set; }
    public DoctorProfile DoctorProfile { get; set; }
}
