using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.Queries.GetPatientProfilesList;

public record GetPatientProfilesListQuery : IRequest<BaseResponse<List<PatientProfileDto>>>;