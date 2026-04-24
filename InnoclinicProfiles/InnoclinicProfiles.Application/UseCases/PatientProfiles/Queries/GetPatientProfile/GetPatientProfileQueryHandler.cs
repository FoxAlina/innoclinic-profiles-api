using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.Queries.GetPatientProfile;

public class GetPatientProfileQueryHandler : IRequestHandler<GetPatientProfileQuery, BaseResponse<PatientProfileDto>>
{
    protected readonly IPatientProfileRepository _patientProfileRepository;
    protected readonly IOfficeRepository _officeRepository;

    public GetPatientProfileQueryHandler(
        IPatientProfileRepository patientProfileRepository,
        IOfficeRepository officeRepository)
    {
        _patientProfileRepository = patientProfileRepository;
        _officeRepository = officeRepository;
    }

    public async Task<BaseResponse<PatientProfileDto>> Handle(GetPatientProfileQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<PatientProfileDto>();

        try
        {
            var patientProfile = await _patientProfileRepository.GetByIdRelationIncludingAsync(request.Id, cancellationToken);

            if (patientProfile == null)
                throw new ProfileDoesNotExistException();

            response.Data = new PatientProfileDto(patientProfile.Id,
                    patientProfile.ProfileType,
                    patientProfile.FirstName,
                    patientProfile.MiddleName,
                    patientProfile.LastName,
                    patientProfile.Email,
                    patientProfile.PhoneNumber,
                    patientProfile.DateOfBirth,
                    patientProfile.Status,
                    patientProfile.CreateDateTime,
                    patientProfile.ProfileOffices
                    .Where(o => o.Office is not null)
                    .Select(o => new OfficeDto(
                        o.Office!.Id,
                        o.Office.Name,
                        o.Office.Address))
                    .ToList());

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Patient profile was found successfuly.";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}