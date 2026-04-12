namespace InnoclinicProfiles.Domain.Entities;

using InnoclinicProfiles.Domain.Common;

public class DoctorProfile : BaseEntity
{
    public DateTime CareerStartYear { get; set; }
    public List<DoctorSpecialization>? Specializations { get; set; }

    public Guid GeneralProfileId { get; set; }
    public required GeneralProfile GeneralProfile { get; set; }

    public DoctorProfile()
    {
        if (GeneralProfile != null)
            GeneralProfile.ProfileType = ProfileType.Doctor;
    }
}
