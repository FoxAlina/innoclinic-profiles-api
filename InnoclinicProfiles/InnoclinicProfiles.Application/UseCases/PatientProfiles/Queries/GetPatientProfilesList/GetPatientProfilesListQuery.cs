using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.Common.FilteringOptions;
using InnoclinicProfiles.Application.UseCases.Common.GenericDTOs;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.Queries.GetPatientProfilesList;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Doctor, Domain.Common.UserRoles.Receptionist)]
public record GetPatientProfilesListQuery
(
    QueryFilter queryFilter
): IRequest<BaseResponse<FilteredDataList<PatientProfileDto>>>;