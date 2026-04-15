using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;

public record EditDoctorProfileDto : EditProfileDto
{
    public DateTime? CareerStartYear { get; }

    public EditDoctorProfileDto(
        string? FirstName,
        string? MiddleName,
        string? LastName,
        string? Email,
        string? PhoneNumber,
        bool? Status,
        DateTime? CareerStartYear)
        : base(
            FirstName,
            MiddleName,
            LastName,
            Email,
            PhoneNumber,
            Status)
    {
        this.CareerStartYear = CareerStartYear;
    }
}
