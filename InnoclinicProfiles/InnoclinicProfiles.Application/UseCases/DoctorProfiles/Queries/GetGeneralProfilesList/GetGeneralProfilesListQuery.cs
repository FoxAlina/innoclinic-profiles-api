using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Queries.GetGeneralProfilesList;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Patient)]
public record GetGeneralProfilesListQuery : IRequest<BaseResponse<List<ProfileDto>>>;


