using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;

public record EditPatientProfileDto : EditProfileDto
{
    public DateTimeOffset? DateOfBirth { get; set; }
    public List<Guid?> ProfileOfficeIds { get; }

    public EditPatientProfileDto(
        string? FirstName,
        string? MiddleName,
        string? LastName,
        string? Email,
        string? PhoneNumber,
        DateTimeOffset? DateOfBirth,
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
        this.DateOfBirth = DateOfBirth;
        this.ProfileOfficeIds = ProfileOfficeIds;
    }
}