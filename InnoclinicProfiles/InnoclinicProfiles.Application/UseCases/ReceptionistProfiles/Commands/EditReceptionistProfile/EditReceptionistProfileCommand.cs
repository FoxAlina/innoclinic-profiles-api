using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.DTOs;
using InnoclinicProfiles.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Commands.EditReceptionistProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Receptionist)]
[AuthPolicy(AuthPolicy.SameOwnerAccessOnly)]
public record EditReceptionistProfileCommand : BaseEditProfileCommand<ReceptionistProfileDto>
{
    [FromBody]
    public required EditReceptionistProfileDto ProfileDto { get; init; }
}