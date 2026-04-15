using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.DeleteGeneralProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin)]
public record DeleteDoctorProfileCommand : IRequest<BaseResponse<ProfileDto>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
} 
