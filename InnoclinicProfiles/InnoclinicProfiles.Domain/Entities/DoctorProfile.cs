namespace InnoclinicProfiles.Domain.Entities;

public class DoctorProfile : GeneralProfile
{
    public DateTimeOffset CareerStartYear { get; set; }
    public List<SpecializationDoctor> SpecializationDoctors { get; set; } = new();

}
