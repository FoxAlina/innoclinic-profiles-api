using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.CreateDoctorProfile;

public class CreateDoctorProfileCommandHandler : IRequestHandler<CreateDoctorProfileCommand, BaseResponse<DoctorProfileDto>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;
    protected readonly IProfileOfficeRepository _profileOfficeRepository;

    public CreateDoctorProfileCommandHandler(
        IDoctorProfileRepository doctorProfileRepository,
        IProfileOfficeRepository profileOfficeRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
        _profileOfficeRepository = profileOfficeRepository;
    }

    public async Task<BaseResponse<DoctorProfileDto>> Handle(CreateDoctorProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<DoctorProfileDto>();

        try
        {
            var doctorProfile = await _doctorProfileRepository.GetByEmailAsync(request.Email, cancellationToken);

            if (doctorProfile != null)
                throw new ProfileAlreadyExistsException();

            doctorProfile = new DoctorProfile
            {
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                CareerStartYear = request.CareerStartYear
            };

            _doctorProfileRepository.Insert(doctorProfile);
            await _doctorProfileRepository.SaveAsync(cancellationToken);

            List<ProfileOffice> profileOffices = request.OfficeIds
                .Where(o => o is not null)
                .Select(o => new ProfileOffice
                {
                    GeneralProfileId = doctorProfile.Id,
                    OfficeId = o!.Value
                })
                .ToList();

            _profileOfficeRepository.InsertRange(profileOffices);
            await _profileOfficeRepository.SaveAsync(cancellationToken);

            response.Data = new DoctorProfileDto(doctorProfile.Id,
                    doctorProfile.ProfileType,
                    doctorProfile.FirstName,
                    doctorProfile.MiddleName,
                    doctorProfile.LastName,
                    doctorProfile.Email,
                    doctorProfile.PhoneNumber,
                    doctorProfile.Status,
                    doctorProfile.CreateDateTime,
                    doctorProfile.CareerStartYear,
                    doctorProfile.ProfileOffices
                    ?.Where(o => o.Office is not null)
                    .Select(o => new OfficeDto(
                        o.Office!.Id,
                        o.Office.Name,
                        o.Office.Address))
                    .ToList());

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Doctor profile was created successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
