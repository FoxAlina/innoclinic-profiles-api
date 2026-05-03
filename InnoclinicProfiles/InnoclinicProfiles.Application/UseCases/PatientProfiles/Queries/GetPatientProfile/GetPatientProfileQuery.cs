using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.Queries.GetPatientProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Patient, Domain.Common.UserRoles.Doctor, Domain.Common.UserRoles.Receptionist)]
public record GetPatientProfileQuery 
(
    Guid Id
): IRequest<BaseResponse<PatientProfileDto>>;