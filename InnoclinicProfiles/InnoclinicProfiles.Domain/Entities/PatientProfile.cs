namespace InnoclinicProfiles.Domain.Entities;

using InnoclinicProfiles.Domain.Common;

public class PatientProfile : BaseEntity
{
    public DateTime DateOfBirth { get; set; }

    public Guid GeneralProfileId { get; set; }
    public required GeneralProfile GeneralProfile { get; set; }

    public PatientProfile()
    {
        if (GeneralProfile != null)
            GeneralProfile.ProfileType = ProfileType.Patient;
    }
}
