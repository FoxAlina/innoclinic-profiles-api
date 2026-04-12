using InnoclinicProfiles.Domain.Common;

namespace InnoclinicProfiles.Domain.Entities;

public class ReceptionistProfile : BaseEntity
{
    public Guid GeneralProfileId { get; set; }
    public required GeneralProfile GeneralProfile { get; set; }

    public ReceptionistProfile()
    {
        if (GeneralProfile != null)
            GeneralProfile.ProfileType = ProfileType.Receptionist;
    }
}
