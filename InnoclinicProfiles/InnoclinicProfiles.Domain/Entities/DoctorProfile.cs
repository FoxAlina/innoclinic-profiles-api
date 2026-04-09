namespace InnoclinicProfiles.Domain.Entities;

using InnoclinicProfiles.Domain.Common;

public class DoctorProfile : BaseEntity
{
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }

    public List<DoctorSpecialization> Specializations { get; set; }
    public List<DoctorOffice> DoctorOffices { get; set; }
}
