using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.Commands.EditPatientProfile;

public class EditPatientProfileCommandHandler : IRequestHandler<EditPatientProfileCommand, BaseResponse<PatientProfileDto>>
{
    protected readonly IPatientProfileRepository _patientProfileRepository;
    protected readonly IProfileOfficeRepository _profileOfficeRepository;
    protected readonly IOfficeRepository _officeRepository;

    public EditPatientProfileCommandHandler(
        IPatientProfileRepository patientProfileRepository,
        IProfileOfficeRepository profileOfficeRepository,
        IOfficeRepository officeRepository)
    {
        _patientProfileRepository = patientProfileRepository;
        _profileOfficeRepository = profileOfficeRepository;
        _officeRepository = officeRepository;
    }

    public async Task<BaseResponse<PatientProfileDto>> Handle(EditPatientProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<PatientProfileDto>();

        try
        {
            var patientProfile = await _patientProfileRepository.GetByIdRelationIncludingAsync(request.Id, cancellationToken);

            if (patientProfile == null)
                throw new ProfileDoesNotExistException();

            patientProfile.FirstName = request.ProfileDto.FirstName != null ? request.ProfileDto.FirstName : patientProfile.FirstName;
            patientProfile.MiddleName = request.ProfileDto.MiddleName != null ? request.ProfileDto.MiddleName : patientProfile.MiddleName;
            patientProfile.LastName = request.ProfileDto.LastName != null ? request.ProfileDto.LastName : patientProfile.LastName;
            patientProfile.Email = request.ProfileDto.Email != null ? request.ProfileDto.Email : patientProfile.Email;
            patientProfile.PhoneNumber = request.ProfileDto.PhoneNumber != null ? request.ProfileDto.PhoneNumber : patientProfile.PhoneNumber;
            patientProfile.DateOfBirth = request.ProfileDto.DateOfBirth != null ? request.ProfileDto.DateOfBirth.Value : patientProfile.DateOfBirth;
            patientProfile.Status = request.ProfileDto.Status != null ? request.ProfileDto.Status.Value : patientProfile.Status;

            if (request.ProfileDto.ProfileOfficeIds != null)
            {
                await ValidateExistence(request.ProfileDto.ProfileOfficeIds);

                UpdateOffices(patientProfile, request.ProfileDto.ProfileOfficeIds);
            }

            _patientProfileRepository.Update(patientProfile);
            await _patientProfileRepository.SaveAsync(cancellationToken);

            patientProfile = await _patientProfileRepository.GetByIdRelationIncludingAsync(patientProfile.Id, cancellationToken);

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
                response.Message = "Patient profile was updated successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
    private async Task ValidateExistence(List<Guid?> profileOfficeIds)
    {
        if (profileOfficeIds.Count != 0 && !await _officeRepository.IdsExistAsync(profileOfficeIds.Where(poId => poId is not null).Select(poId => poId!.Value).ToList()))
            throw new DomainException("Office does not exist in the database.");

    }

    private void UpdateOffices(PatientProfile patientProfile, List<Guid?> officeIds)
    {
        patientProfile.ProfileOffices.Clear();
        patientProfile.ProfileOffices.AddRange(officeIds.Select(oId => new ProfileOffice
        {
            GeneralProfileId = patientProfile.Id,
            OfficeId = oId
        }));
    }
}