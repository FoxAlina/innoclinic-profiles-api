using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Domain.Common;
using InnoclinicProfiles.Domain.Entities;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.GeneralProfiles.Commands.CreateGeneralProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin)]
public record CreateGeneralProfileCommand
(
    ProfileType ProfileType,
    string FirstName,
    string MiddleName,
    string LastName,
    string Email,
    string PhoneNumber
) : IRequest<BaseResponse<GeneralProfile>>;
