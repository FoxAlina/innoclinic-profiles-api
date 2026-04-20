using InnoclinicProfiles.Domain.Common;

namespace InnoclinicProfiles.Domain.Entities;

public class GeneralProfile : BaseEntity
{
    public ProfileType ProfileType { get; private set; }
    public required string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public string? PhoneNumber { get; set; }
    public bool Status { get; set; } = true;

    public List<ProfileOffice> ProfileOffices { get; set; } = new();

}
