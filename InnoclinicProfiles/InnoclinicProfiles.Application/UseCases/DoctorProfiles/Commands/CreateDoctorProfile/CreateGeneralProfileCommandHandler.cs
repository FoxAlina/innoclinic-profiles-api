using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.CreateDoctorProfile;

public class CreateGeneralProfileCommandHandler : IRequestHandler<CreateDoctorProfileCommand, BaseResponse<ProfileDto>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;

    public CreateGeneralProfileCommandHandler( IDoctorProfileRepository doctorProfileRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
    }

    public async Task<BaseResponse<ProfileDto>> Handle(CreateDoctorProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<ProfileDto>();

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

            response.Data = new ProfileDto(
                doctorProfile.Id,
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
