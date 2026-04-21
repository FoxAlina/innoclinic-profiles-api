using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;

public record EditPatientProfileDto : EditProfileDto
{
    public List<Guid?> ProfileOfficeIds { get; }

    public EditPatientProfileDto(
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