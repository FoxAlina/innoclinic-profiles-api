using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.Application.UseCases.GeneralProfiles.Commands.EditGeneralProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin)]
public record EditGeneralProfileCommand : IRequest<BaseResponse<GeneralProfile>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
    [FromBody]
    public required EditProfileDto ProfileDto { get; init; }
}
