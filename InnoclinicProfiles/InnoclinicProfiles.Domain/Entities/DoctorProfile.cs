namespace InnoclinicProfiles.Domain.Entities;

public class DoctorProfile : GeneralProfile
{
    public DateTimeOffset CareerStartYear { get; set; }
    public List<DoctorSpecialization>? Specializations { get; set; } = new();

}
