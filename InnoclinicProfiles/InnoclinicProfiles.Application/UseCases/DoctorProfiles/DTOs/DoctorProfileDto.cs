using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Common;
using InnoclinicProfiles.Domain.Entities;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;

public record DoctorProfileDto : ProfileDto
{
    public DateTimeOffset? CareerStartYear { get; }

    public DoctorProfileDto(
        Guid Id,
        ProfileType ProfileType,
        string FirstName,
        string? MiddleName,
        string LastName,
        string Email,
        string? PhoneNumber,
        bool Status,
        DateTimeOffset CreateDateTime,
        DateTimeOffset? CareerStartYear,
        List<OfficeDto>? Offices = null
        ) : base(
            Id,
            ProfileType,
            FirstName,
            MiddleName,
            LastName,
            Email,
            PhoneNumber,
            Status,
            CreateDateTime,
            Offices
        )
    {
        this.CareerStartYear = CareerStartYear;
    }
}
