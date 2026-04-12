namespace InnoclinicProfiles.Application.UseCases.Profiles.DTOs;

public record EditProfileDto
(
    string? FirstName,
    string? MiddleName,
    string? LastName,
    string? Email,
    string? PhoneNumber
);
