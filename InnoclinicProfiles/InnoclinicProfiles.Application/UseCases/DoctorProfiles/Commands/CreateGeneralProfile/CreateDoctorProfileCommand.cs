using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.CreateGeneralProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Doctor)]
public record CreateDoctorProfileCommand
(
    string FirstName,
    string MiddleName,
    string LastName,
    string Email,
    string PhoneNumber,
    DateTime CareerStartYear
) : IRequest<BaseResponse<ProfileDto>>;
