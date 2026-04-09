using InnoclinicProfiles.Domain.Common;

namespace InnoclinicProfiles.Domain.Entities;

public class DoctorOffice : BaseEntity
{
    public ProfileOffice Office { get; set; }
    public Guid OfficeId { get; set; }
    public DoctorProfile DoctorProfile { get; set; }
    public Guid DoctorProfileId { get; set; }
}
