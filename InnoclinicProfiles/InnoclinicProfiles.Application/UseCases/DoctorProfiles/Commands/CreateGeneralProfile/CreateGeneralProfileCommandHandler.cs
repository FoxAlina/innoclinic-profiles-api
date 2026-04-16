using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.CreateGeneralProfile;

public class CreateGeneralProfileCommandHandler : IRequestHandler<CreateDoctorProfileCommand, BaseResponse<ProfileDto>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;
    protected readonly IGeneralProfileRepository _generalProfileRepository;

    public CreateGeneralProfileCommandHandler(
        IDoctorProfileRepository doctorProfileRepository, 
        IGeneralProfileRepository generalProfileRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
        _generalProfileRepository = generalProfileRepository;
    }

    public async Task<BaseResponse<ProfileDto>> Handle(CreateDoctorProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<ProfileDto>();

        try
        {
            var doctorProfile = await _doctorProfileRepository.GetByEmailAsync(request.Email, cancellationToken);
            GeneralProfile? generalProfile = null;
            if (doctorProfile != null)
                generalProfile = await _doctorProfileRepository.GetGeneralProfileByDoctorIdAsync(doctorProfile.Id, cancellationToken);

            if (doctorProfile != null || generalProfile != null)
                throw new OfficeAlreadyExistsException();

            generalProfile = new GeneralProfile
            {
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber
            };

            doctorProfile = new DoctorProfile
            {
                CareerStartYear = request.CareerStartYear
                //GeneralProfile = generalProfile
            };

            _generalProfileRepository.Insert(generalProfile);
            await _generalProfileRepository.SaveAsync(cancellationToken);

            _doctorProfileRepository.Insert(doctorProfile);
            await _doctorProfileRepository.SaveAsync(cancellationToken);

            response.Data = new ProfileDto(
                doctorProfile.Id,
                generalProfile.ProfileType,
                generalProfile.FirstName,
                generalProfile.MiddleName,
                generalProfile.LastName,
                generalProfile.Email,
                generalProfile.PhoneNumber,
                generalProfile.Status,
                doctorProfile.CreateDateTime);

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
