namespace InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;

public record EditProfileDto
(
    string? FirstName,
    string? MiddleName,
    string? LastName,
    string? Email,
    string? PhoneNumber,
    bool? Status
);
