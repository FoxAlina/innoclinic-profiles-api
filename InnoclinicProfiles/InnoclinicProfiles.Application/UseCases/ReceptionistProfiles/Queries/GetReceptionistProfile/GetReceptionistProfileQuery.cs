using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.DTOs;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Queries.GetReceptionistProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin)]
public record GetReceptionistProfileQuery 
(
    Guid Id
): IRequest<BaseResponse<ReceptionistProfileDto>>;