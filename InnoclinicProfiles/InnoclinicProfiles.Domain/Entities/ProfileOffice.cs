using InnoclinicProfiles.Domain.Common;

namespace InnoclinicProfiles.Domain.Entities;

public class ProfileOffice : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; }

    public List<DoctorOffice> DoctorOffices { get; set; }
}
