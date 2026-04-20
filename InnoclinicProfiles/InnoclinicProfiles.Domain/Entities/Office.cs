using InnoclinicProfiles.Domain.Common;

namespace InnoclinicProfiles.Domain.Entities;

public class Office : BaseEntity
{
    public required string Name { get; set; }
    public required string Address { get; set; }
    public required string PhoneNumber { get; set; }
    public bool Status { get; set; }

    public List<ProfileOffice> ProfileOffices { get; set; } = new();

}
