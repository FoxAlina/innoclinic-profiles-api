using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Domain.Entities;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.GeneralProfiles.Queries.GetGeneralProfilesList;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Patient)]
public record GetGeneralProfilesListQuery : IRequest<BaseResponse<List<GeneralProfile>>>;


