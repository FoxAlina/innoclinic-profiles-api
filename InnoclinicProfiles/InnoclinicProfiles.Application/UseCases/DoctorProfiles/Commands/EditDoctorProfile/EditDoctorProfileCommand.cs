using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using InnoclinicProfiles.Domain.Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.EditDoctorProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Doctor)]
[AuthPolicy(AuthPolicy.SameOwnerAccessOnly)]
public record EditDoctorProfileCommand : IRequest<BaseResponse<DoctorProfileDto>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }

    [FromBody]
    public required EditDoctorProfileDto ProfileDto { get; init; }
}
