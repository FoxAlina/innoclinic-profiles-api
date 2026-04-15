using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Queries.GetGeneralProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Patient)]
public record GetGeneralProfileQuery 
(
    Guid Id
): IRequest<BaseResponse<ProfileDto>>;


