namespace InnoclinicProfiles.Domain.Entities;

using InnoclinicProfiles.Domain.Common;

public class DoctorProfile : GeneralProfile
{
    public DateTime CareerStartYear { get; set; }
    public List<DoctorSpecialization>? Specializations { get; set; }

}
