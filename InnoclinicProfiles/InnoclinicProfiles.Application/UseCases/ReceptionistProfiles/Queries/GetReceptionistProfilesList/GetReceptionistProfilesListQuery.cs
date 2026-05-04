using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.DTOs;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Queries.GetReceptionistProfilesList;

[AuthorizeRoles(Domain.Common.UserRoles.Admin)]
public record GetReceptionistProfilesListQuery : IRequest<BaseResponse<List<ReceptionistProfileDto>>>;