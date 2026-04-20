namespace InnoclinicProfiles.Domain.Entities;

using InnoclinicProfiles.Domain.Common;

public class PatientProfile : GeneralProfile
{
    public DateTimeOffset DateOfBirth { get; set; }

}
