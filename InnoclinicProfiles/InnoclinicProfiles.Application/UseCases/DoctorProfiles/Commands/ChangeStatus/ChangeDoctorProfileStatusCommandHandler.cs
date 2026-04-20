using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.ChangeStatus;

public class ChangeDoctorProfileStatusCommandHandler : IRequestHandler<ChangeDoctorProfileStatusCommand, BaseResponse<DoctorProfileDto>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;

    public ChangeDoctorProfileStatusCommandHandler(IDoctorProfileRepository doctorProfileRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
    }

    public async Task<BaseResponse<DoctorProfileDto>> Handle(ChangeDoctorProfileStatusCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<DoctorProfileDto>();

        try
        {
            var doctorProfile = await _doctorProfileRepository.GetByIdAsync(request.Id, cancellationToken);
            if (doctorProfile == null)
                throw new ProfileDoesNotExistException();

            doctorProfile.Status = request.StatusDto.Status;

            _doctorProfileRepository.Update(doctorProfile);
            await _doctorProfileRepository.SaveAsync(cancellationToken);

            response.Data = new DoctorProfileDto(
                doctorProfile.Id,
                doctorProfile.ProfileType,
                doctorProfile.FirstName,
                doctorProfile.MiddleName,
                doctorProfile.LastName,
                doctorProfile.Email,
                doctorProfile.PhoneNumber,
                doctorProfile.Status,
                doctorProfile.CreateDateTime,
                doctorProfile.CareerStartYear);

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
