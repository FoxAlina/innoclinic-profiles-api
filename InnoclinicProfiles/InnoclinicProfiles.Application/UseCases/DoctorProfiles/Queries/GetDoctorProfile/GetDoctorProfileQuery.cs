using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Queries.GetDoctorProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Doctor, Domain.Common.UserRoles.Patient, Domain.Common.UserRoles.Receptionist)]
public record GetDoctorProfileQuery 
(
    Guid Id
): IRequest<BaseResponse<DoctorProfileDto>>;


