using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Common;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;

public record PatientProfileDto : ProfileDto
{
    public PatientProfileDto(
        Guid Id,
        ProfileType ProfileType,
        string FirstName,
        string? MiddleName,
        string LastName,
        string Email,
        string? PhoneNumber,
        DateTimeOffset DateOfBirth,
        bool Status,
        DateTimeOffset CreateDateTime,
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
    }
}