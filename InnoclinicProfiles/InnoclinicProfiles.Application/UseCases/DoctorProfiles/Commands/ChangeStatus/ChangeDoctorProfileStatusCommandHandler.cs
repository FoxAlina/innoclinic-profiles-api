using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.ChangeStatus;

public class ChangeDoctorProfileStatusCommandHandler : IRequestHandler<ChangeDoctorProfileStatusCommand, BaseResponse<ProfileDto>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;

    public ChangeDoctorProfileStatusCommandHandler(IDoctorProfileRepository doctorProfileRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
    }

    public async Task<BaseResponse<ProfileDto>> Handle(ChangeDoctorProfileStatusCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<ProfileDto>();

        try
        {
            var doctorProfile = await _doctorProfileRepository.GetByIdAsync(request.Id, cancellationToken);
            var generalProfile = await _doctorProfileRepository.GetGeneralProfileByDoctorIdAsync(request.Id, cancellationToken);

            if (doctorProfile == null || generalProfile == null)
                throw new ProfileDoesNotExistException();

            generalProfile.Status = request.StatusDto.Status;

            _doctorProfileRepository.Update(doctorProfile);
            await _doctorProfileRepository.SaveAsync();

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
                response.Message = "Status was updated successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
