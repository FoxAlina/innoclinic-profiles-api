using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.DeleteDoctorProfile;

public class DeleteDoctorProfileCommandHandler : IRequestHandler<DeleteDoctorProfileCommand, BaseResponse<DoctorProfileDto>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;

    public DeleteDoctorProfileCommandHandler(IDoctorProfileRepository doctorProfileRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
    }

    public async Task<BaseResponse<DoctorProfileDto>> Handle(DeleteDoctorProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<DoctorProfileDto>();

        try
        {
            var doctorProfile = await _doctorProfileRepository.GetByIdRelationIncludingAsync(request.Id);

            if (doctorProfile == null)
                throw new ProfileDoesNotExistException();

            await _doctorProfileRepository.DeleteAsync(request.Id);
            await _doctorProfileRepository.SaveAsync(cancellationToken);

            doctorProfile = await _doctorProfileRepository.GetByIdAsync(request.Id);

            if (doctorProfile is null)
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
