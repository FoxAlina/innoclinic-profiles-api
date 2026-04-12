using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.Profiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.Application.UseCases.Profiles.Commands.EditOffice;

[AuthorizeRoles(Domain.Common.UserRoles.Admin)]
public record EditGeneralProfileCommand : IRequest<BaseResponse<GeneralProfile>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
    [FromBody]
    public required EditProfileDto ProfileDto { get; init; }
}
