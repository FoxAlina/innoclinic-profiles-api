using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.Commands.CreatePatientProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Patient)]
public record CreatePatientProfileCommand
(
    string FirstName,
    string MiddleName,
    string LastName,
    string Email,
    string PhoneNumber,
    DateTimeOffset DateOfBirth,
    List<Guid?> OfficeIds
) : IRequest<BaseResponse<PatientProfileDto>>;