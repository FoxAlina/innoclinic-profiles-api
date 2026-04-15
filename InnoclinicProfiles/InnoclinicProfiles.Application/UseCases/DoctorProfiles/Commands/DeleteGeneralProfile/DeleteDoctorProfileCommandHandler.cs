using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.DeleteGeneralProfile;

public class DeleteDoctorProfileCommandHandler : IRequestHandler<DeleteDoctorProfileCommand, BaseResponse<ProfileDto>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;
    protected readonly IGeneralProfileRepository _generalProfileRepository;

    public DeleteDoctorProfileCommandHandler(
        IDoctorProfileRepository doctorProfileRepository,
        IGeneralProfileRepository generalProfileRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
        _generalProfileRepository = generalProfileRepository;
    }

    public async Task<BaseResponse<ProfileDto>> Handle(DeleteDoctorProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<ProfileDto>();

        try
        {
            var doctorProfile = await _doctorProfileRepository.GetByIdAsync(request.Id);
            var generalProfile = await _doctorProfileRepository.GetGeneralProfileByDoctorIdAsync(request.Id);

            if (doctorProfile == null || generalProfile == null)
                throw new ProfileDoesNotExistException();

            await _generalProfileRepository.DeleteAsync(request.Id);
            await _generalProfileRepository.SaveAsync();

            doctorProfile = await _doctorProfileRepository.GetByIdAsync(request.Id);
            generalProfile = await _doctorProfileRepository.GetGeneralProfileByDoctorIdAsync(request.Id);

            if (doctorProfile is null && generalProfile is null)
            {
                response.Succcess = true;
                response.Message = "Doctor profile has been deleted successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
