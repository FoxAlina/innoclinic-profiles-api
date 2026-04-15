using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Domain.Entities;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.GeneralProfiles.Queries.GetGeneralProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Patient)]
public record GetGeneralProfileQuery 
(
    Guid Id
): IRequest<BaseResponse<GeneralProfile>>;


