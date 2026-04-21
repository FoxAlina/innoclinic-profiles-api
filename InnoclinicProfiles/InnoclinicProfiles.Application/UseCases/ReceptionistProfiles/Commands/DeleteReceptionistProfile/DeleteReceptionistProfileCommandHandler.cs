using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Commands.DeleteReceptionistProfile;

public class DeleteReceptionistProfileCommandHandler : IRequestHandler<DeleteReceptionistProfileCommand, BaseResponse<ReceptionistProfileDto>>
{
    protected readonly IReceptionistProfileRepository _patientProfileRepository;

    public DeleteReceptionistProfileCommandHandler(IReceptionistProfileRepository patientProfileRepository)
    {
        _patientProfileRepository = patientProfileRepository;
    }

    public async Task<BaseResponse<ReceptionistProfileDto>> Handle(DeleteReceptionistProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<ReceptionistProfileDto>();

        try
        {
            var patientProfile = await _patientProfileRepository.GetByIdAsync(request.Id);

            if (patientProfile == null)
                throw new ProfileDoesNotExistException();

            await _patientProfileRepository.DeleteAsync(request.Id);
            await _patientProfileRepository.SaveAsync(cancellationToken);

            patientProfile = await _patientProfileRepository.GetByIdAsync(request.Id);

            if (patientProfile is null)
            {
                response.Succcess = true;
                response.Message = "Receptionist profile has been deleted successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}