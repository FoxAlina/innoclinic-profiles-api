using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.Commands.DeletePatientProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Patient)]
public record DeletePatientProfileCommand : IRequest<BaseResponse<PatientProfileDto>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
}