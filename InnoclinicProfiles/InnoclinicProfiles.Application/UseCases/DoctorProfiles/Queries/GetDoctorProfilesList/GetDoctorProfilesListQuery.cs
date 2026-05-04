using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Queries.GetDoctorProfilesList;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Doctor, Domain.Common.UserRoles.Patient, Domain.Common.UserRoles.Receptionist)]
public record GetDoctorProfilesListQuery : IRequest<BaseResponse<List<DoctorProfileDto>>>;


