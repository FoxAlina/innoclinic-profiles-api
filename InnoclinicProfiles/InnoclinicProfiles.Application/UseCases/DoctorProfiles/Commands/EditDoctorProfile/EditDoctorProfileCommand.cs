using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using InnoclinicProfiles.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.EditDoctorProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Doctor)]
[AuthPolicy(AuthPolicy.SameOwnerAccessOnly)]
public record EditDoctorProfileCommand : BaseEditProfileCommand<DoctorProfileDto>
{
    [FromBody]
    public required EditDoctorProfileDto ProfileDto { get; init; }
}
