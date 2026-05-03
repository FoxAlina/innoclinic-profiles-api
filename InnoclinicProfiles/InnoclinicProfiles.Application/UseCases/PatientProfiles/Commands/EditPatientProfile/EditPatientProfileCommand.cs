using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;
using InnoclinicProfiles.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.Commands.EditPatientProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Patient)]
[AuthPolicy(AuthPolicy.SameOwnerAccessOnly)]
public record EditPatientProfileCommand : BaseEditProfileCommand<PatientProfileDto>
{
    [FromBody]
    public required EditPatientProfileDto ProfileDto { get; init; }
}