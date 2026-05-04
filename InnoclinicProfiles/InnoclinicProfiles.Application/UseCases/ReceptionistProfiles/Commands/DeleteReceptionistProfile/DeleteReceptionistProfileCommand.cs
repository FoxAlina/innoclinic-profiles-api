using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Commands.DeleteReceptionistProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Receptionist)]
public record DeleteReceptionistProfileCommand : IRequest<BaseResponse<ReceptionistProfileDto>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
}