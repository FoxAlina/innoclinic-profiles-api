using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.Queries.GetPatientProfilesList;

public class GetPatientProfilesListQueryHandler : IRequestHandler<GetPatientProfilesListQuery, BaseResponse<List<PatientProfileDto>>>
{
    protected readonly IPatientProfileRepository _patientProfileRepository;

    public GetPatientProfilesListQueryHandler(
        IPatientProfileRepository patientProfileRepository)
    {
        _patientProfileRepository = patientProfileRepository;
    }

    public async Task<BaseResponse<List<PatientProfileDto>>> Handle(GetPatientProfilesListQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<List<PatientProfileDto>>();

        try
        {
            var patientProfileList = await _patientProfileRepository.GetAllAsync(cancellationToken);

            if (patientProfileList == null)
            {
                throw new DomainException("Patient profiles were not found.");
            }

            List<PatientProfileDto> profileDtoList;

            profileDtoList = patientProfileList.Select(
                u => new PatientProfileDto(u.Id,
                    u.ProfileType,
                    u.FirstName,
                    u.MiddleName,
                    u.LastName,
                    u.Email,
                    u.PhoneNumber,
                    u.DateOfBirth,
                    u.Status,
                    u.CreateDateTime))
                .ToList();

            response.Data = profileDtoList;

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Patient profiles were found successfuly.";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}