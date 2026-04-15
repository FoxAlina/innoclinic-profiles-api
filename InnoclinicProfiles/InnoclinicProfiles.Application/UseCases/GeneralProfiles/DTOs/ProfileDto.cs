using InnoclinicProfiles.Domain.Common;

namespace InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;

public record ProfileDto
(
    Guid Id,
    ProfileType ProfileType,
    string FirstName,
    string? MiddleName,
    string LastName,
    string Email,
    string? PhoneNumber,
    bool Status,
    DateTimeOffset CreateDateTime
);
