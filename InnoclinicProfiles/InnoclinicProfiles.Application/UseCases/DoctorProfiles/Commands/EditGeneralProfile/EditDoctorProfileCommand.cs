using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.EditGeneralProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin)]
public record EditDoctorProfileCommand : IRequest<BaseResponse<ProfileDto>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
    [FromBody]
    public required EditDoctorProfileDto ProfileDto { get; init; }
}
