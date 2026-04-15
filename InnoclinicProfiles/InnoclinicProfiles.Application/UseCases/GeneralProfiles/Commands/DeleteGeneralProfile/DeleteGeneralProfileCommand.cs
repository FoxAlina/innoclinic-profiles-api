using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.Application.UseCases.GeneralProfiles.Commands.DeleteGeneralProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin)]
public record DeleteGeneralProfileCommand : IRequest<BaseResponse<GeneralProfile>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
} 
