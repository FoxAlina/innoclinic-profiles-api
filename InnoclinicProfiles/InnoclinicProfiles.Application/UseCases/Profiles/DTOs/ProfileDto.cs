namespace InnoclinicProfiles.Application.UseCases.Profiles.DTOs;

public record ProfileDto
(
    Guid Id,
    string FirstName,
    string? MiddleName,
    string LastName,
    string Email,
    string PhoneNumber,
    DateTimeOffset CreateDateTime
);
