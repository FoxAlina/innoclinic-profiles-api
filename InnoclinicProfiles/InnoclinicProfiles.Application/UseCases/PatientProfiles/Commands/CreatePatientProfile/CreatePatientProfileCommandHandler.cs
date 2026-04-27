using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.Commands.CreatePatientProfile;

public class CreatePatientProfileCommandHandler : IRequestHandler<CreatePatientProfileCommand, BaseResponse<PatientProfileDto>>
{
    protected readonly IPatientProfileRepository _patientProfileRepository;
    protected readonly IProfileOfficeRepository _profileOfficeRepository;
    protected readonly IOfficeRepository _officeRepository;

    public CreatePatientProfileCommandHandler(
        IPatientProfileRepository patientProfileRepository,
        IProfileOfficeRepository profileOfficeRepository,
        IOfficeRepository officeRepository)
    {
        _patientProfileRepository = patientProfileRepository;
        _profileOfficeRepository = profileOfficeRepository;
        _officeRepository = officeRepository;
    }

    public async Task<BaseResponse<PatientProfileDto>> Handle(CreatePatientProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<PatientProfileDto>();

        try
        {
            var patientProfile = await _patientProfileRepository.GetByEmailAsync(request.Email, cancellationToken);

            if (patientProfile != null)
                throw new ProfileAlreadyExistsException();

            patientProfile = new PatientProfile
            {
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                DateOfBirth = request.DateOfBirth
            };

            if (request.OfficeIds != null)
            {
                await ValidateExistence(request.OfficeIds);

                List<ProfileOffice> profileOffices = request.OfficeIds
                    .Where(o => o is not null)
                    .Select(o => new ProfileOffice
                    {
                        GeneralProfileId = patientProfile.Id,
                        OfficeId = o!.Value
                    })
                    .ToList();

                patientProfile.ProfileOffices = profileOffices;
            }

            _patientProfileRepository.Insert(patientProfile);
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
                response.Message = "Patient profile was created successfuly!";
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
}