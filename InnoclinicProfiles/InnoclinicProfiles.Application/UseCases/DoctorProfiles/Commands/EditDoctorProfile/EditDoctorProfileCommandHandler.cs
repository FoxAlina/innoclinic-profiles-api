using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.EditDoctorProfile;

public class EditDoctorProfileCommandHandler : IRequestHandler<EditDoctorProfileCommand, BaseResponse<ProfileDto>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;

    public EditDoctorProfileCommandHandler(IDoctorProfileRepository doctorProfileRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
    }

    public async Task<BaseResponse<ProfileDto>> Handle(EditDoctorProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<ProfileDto>();

        try
        {
            var doctorProfile = await _doctorProfileRepository.GetByIdAsync(request.Id, cancellationToken);

            if (doctorProfile == null)
                throw new ProfileDoesNotExistException();

            doctorProfile.CareerStartYear = (DateTime)(request.ProfileDto.CareerStartYear != null ? request.ProfileDto.CareerStartYear : doctorProfile.CareerStartYear);
            doctorProfile.FirstName = request.ProfileDto.FirstName != null ? request.ProfileDto.FirstName : doctorProfile.FirstName;
            doctorProfile.MiddleName = request.ProfileDto.MiddleName != null ? request.ProfileDto.MiddleName : doctorProfile.MiddleName;
            doctorProfile.LastName = request.ProfileDto.LastName != null ? request.ProfileDto.LastName : doctorProfile.LastName;
            doctorProfile.Email = request.ProfileDto.Email != null ? request.ProfileDto.Email : doctorProfile.Email;
            doctorProfile.PhoneNumber = request.ProfileDto.PhoneNumber != null ? request.ProfileDto.PhoneNumber : doctorProfile.PhoneNumber;
            doctorProfile.Status = (bool)(request.ProfileDto.Status != null ? request.ProfileDto.Status : doctorProfile.Status);

            _doctorProfileRepository.Update(doctorProfile);
            await _doctorProfileRepository.SaveAsync(cancellationToken);

            response.Data = new ProfileDto(doctorProfile.Id,
                doctorProfile.ProfileType,
                doctorProfile.FirstName,
                doctorProfile.MiddleName,
                doctorProfile.LastName,
                doctorProfile.Email,
                doctorProfile.PhoneNumber,
                doctorProfile.Status,
                doctorProfile.CreateDateTime);

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Doctor profile was updated successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
