using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;

namespace InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.DTOs;

public record EditReceptionistProfileDto : EditProfileDto
{
    public List<Guid?> ProfileOfficeIds { get; }

    public EditReceptionistProfileDto(
        string? FirstName,
        string? MiddleName,
        string? LastName,
        string? Email,
        string? PhoneNumber,
        bool? Status,
        List<Guid?> ProfileOfficeIds)
        : base(
            FirstName,
            MiddleName,
            LastName,
            Email,
            PhoneNumber,
            Status)
    {
        this.ProfileOfficeIds = ProfileOfficeIds;
    }
}