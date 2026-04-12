using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.Profiles.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.Application.UseCases.Profiles.Commands.ChangeStatus;

[AuthorizeRoles(Domain.Common.UserRoles.Admin)]
public record ChangeOfficeStatusCommand : IRequest<BaseResponse<ProfileDto>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
    [FromBody]
    public required ChangeProfileStatusDto StatusDto { get; init; }
}
