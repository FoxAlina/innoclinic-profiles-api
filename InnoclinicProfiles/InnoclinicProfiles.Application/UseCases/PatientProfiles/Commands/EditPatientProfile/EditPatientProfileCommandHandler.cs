using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.Commands.EditPatientProfile;

public class EditPatientProfileCommandHandler : IRequestHandler<EditPatientProfileCommand, BaseResponse<PatientProfileDto>>
{
    protected readonly IPatientProfileRepository _patientProfileRepository;
    protected readonly IProfileOfficeRepository _profileOfficeRepository;

    public EditPatientProfileCommandHandler(
        IPatientProfileRepository patientProfileRepository,
        IProfileOfficeRepository profileOfficeRepository)
    {
        _patientProfileRepository = patientProfileRepository;
        _profileOfficeRepository = profileOfficeRepository;
    }

    public async Task<BaseResponse<PatientProfileDto>> Handle(EditPatientProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<PatientProfileDto>();

        try
        {
            var patientProfile = await _patientProfileRepository.GetByIdWithProfileOfficesAsync(request.Id, cancellationToken);

            if (patientProfile == null)
                throw new ProfileDoesNotExistException();

            patientProfile.FirstName = request.ProfileDto.FirstName != null ? request.ProfileDto.FirstName : patientProfile.FirstName;
            patientProfile.MiddleName = request.ProfileDto.MiddleName != null ? request.ProfileDto.MiddleName : patientProfile.MiddleName;
            patientProfile.LastName = request.ProfileDto.LastName != null ? request.ProfileDto.LastName : patientProfile.LastName;
            patientProfile.Email = request.ProfileDto.Email != null ? request.ProfileDto.Email : patientProfile.Email;
            patientProfile.PhoneNumber = request.ProfileDto.PhoneNumber != null ? request.ProfileDto.PhoneNumber : patientProfile.PhoneNumber;
            patientProfile.DateOfBirth = request.ProfileDto.DateOfBirth != null ? request.ProfileDto.DateOfBirth.Value : patientProfile.DateOfBirth;
            patientProfile.Status = request.ProfileDto.Status != null ? request.ProfileDto.Status.Value : patientProfile.Status;

            _patientProfileRepository.Update(patientProfile);
            await _patientProfileRepository.SaveAsync(cancellationToken);

            if (request.ProfileDto.ProfileOfficeIds != null)
                _profileOfficeRepository.UpdateRange(request.Id, request.ProfileDto.ProfileOfficeIds);

            await _profileOfficeRepository.SaveAsync(cancellationToken);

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
                response.Message = "Patient profile was updated successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}