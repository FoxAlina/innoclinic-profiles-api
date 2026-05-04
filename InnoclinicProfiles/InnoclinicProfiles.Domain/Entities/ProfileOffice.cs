using InnoclinicProfiles.Domain.Common;

namespace InnoclinicProfiles.Domain.Entities;

public class ProfileOffice : BaseEntity
{
    public Office? Office { get; set; }
    public Guid? OfficeId { get; set; }
    public GeneralProfile? GeneralProfile { get; set; }
    public Guid? GeneralProfileId { get; set; }
}
