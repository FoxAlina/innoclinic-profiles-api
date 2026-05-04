using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.ChangeStatus;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Doctor)]
public record ChangeDoctorProfileStatusCommand : IRequest<BaseResponse<DoctorProfileDto>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
    [FromBody]
    public required ChangeProfileStatusDto StatusDto { get; init; }
}
