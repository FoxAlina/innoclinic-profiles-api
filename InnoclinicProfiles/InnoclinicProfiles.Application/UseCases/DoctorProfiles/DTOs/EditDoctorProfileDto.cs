using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;

public record EditDoctorProfileDto : EditProfileDto
{
    public DateTimeOffset? CareerStartYear { get; }
    public List<Guid?> SpecializationIds { get; }
    public List<Guid?> ProfileOfficeIds { get; }

    public EditDoctorProfileDto(
        string? FirstName,
        string? MiddleName,
        string? LastName,
        string? Email,
        string? PhoneNumber,
        bool? Status,
        DateTimeOffset? CareerStartYear,
        List<Guid?> SpecializationIds,
        List<Guid?> ProfileOfficeIds)
        : base(
            FirstName,
            MiddleName,
            LastName,
            Email,
            PhoneNumber,
            Status)
    {
        this.CareerStartYear = CareerStartYear;
        this.SpecializationIds = SpecializationIds;
        this.ProfileOfficeIds = ProfileOfficeIds;
    }
}
