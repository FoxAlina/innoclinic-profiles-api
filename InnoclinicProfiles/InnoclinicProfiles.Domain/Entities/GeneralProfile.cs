using InnoclinicProfiles.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace InnoclinicProfiles.Domain.Entities;

public class GeneralProfile : BaseEntity
{
    public ProfileType ProfileType { get; private set; }
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; } = string.Empty;
    public bool Status { get; set; } = true;

    public List<ProfileOffice>? Offices { get; set; }

}
