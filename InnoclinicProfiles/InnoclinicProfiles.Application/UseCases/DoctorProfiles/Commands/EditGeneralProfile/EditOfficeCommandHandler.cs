using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.EditGeneralProfile;

public class EditOfficeCommandHandler : IRequestHandler<EditDoctorProfileCommand, BaseResponse<ProfileDto>>
{
    protected readonly IGeneralProfileRepository _generalProfileRepository;
    protected readonly IDoctorProfileRepository _doctorProfileRepository;

    public EditOfficeCommandHandler(
        IGeneralProfileRepository generalProfileRepository, 
        IDoctorProfileRepository doctorProfileRepository)
    {
        _generalProfileRepository = generalProfileRepository;
        _doctorProfileRepository = doctorProfileRepository;
    }

    public async Task<BaseResponse<ProfileDto>> Handle(EditDoctorProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<ProfileDto>();

        try
        {
            var doctorProfile = await _doctorProfileRepository.GetByIdAsync(request.Id);
            var generalProfile = await _doctorProfileRepository.GetGeneralProfileByDoctorIdAsync(request.Id);

            if (doctorProfile == null || generalProfile == null)
                throw new ProfileDoesNotExistException();

            doctorProfile.CareerStartYear = (DateTime)(request.ProfileDto.CareerStartYear != null ? request.ProfileDto.CareerStartYear : doctorProfile.CareerStartYear);
            generalProfile.FirstName = request.ProfileDto.FirstName != null ? request.ProfileDto.FirstName : generalProfile.FirstName;
            generalProfile.MiddleName = request.ProfileDto.MiddleName != null ? request.ProfileDto.MiddleName : generalProfile.MiddleName;
            generalProfile.LastName = request.ProfileDto.LastName != null ? request.ProfileDto.LastName : generalProfile.LastName;
            generalProfile.Email = request.ProfileDto.Email != null ? request.ProfileDto.Email : generalProfile.Email;
            generalProfile.PhoneNumber = request.ProfileDto.PhoneNumber != null ? request.ProfileDto.PhoneNumber : generalProfile.PhoneNumber;
            generalProfile.Status = (bool)(request.ProfileDto.Status != null ? request.ProfileDto.Status : generalProfile.Status);

            _doctorProfileRepository.Update(doctorProfile);
            await _doctorProfileRepository.SaveAsync();

            _generalProfileRepository.Update(generalProfile);
            await _generalProfileRepository.SaveAsync();

            response.Data = new ProfileDto(doctorProfile.Id,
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
                response.Message = "General profile was updated successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
