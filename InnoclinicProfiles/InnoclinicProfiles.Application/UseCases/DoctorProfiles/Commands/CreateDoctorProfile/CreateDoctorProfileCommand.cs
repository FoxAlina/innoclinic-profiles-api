using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.CreateDoctorProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Doctor)]
public record CreateDoctorProfileCommand
(
    string FirstName,
    string? MiddleName,
    string LastName,
    string Email,
    string PhoneNumber,
    DateTimeOffset CareerStartYear,
    List<Guid?> OfficeIds,
    List<Guid?> SpecializationIds
) : IRequest<BaseResponse<DoctorProfileDto>>;
