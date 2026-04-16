using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.DeleteDoctorProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Doctor)]
public record DeleteDoctorProfileCommand : IRequest<BaseResponse<ProfileDto>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
} 
