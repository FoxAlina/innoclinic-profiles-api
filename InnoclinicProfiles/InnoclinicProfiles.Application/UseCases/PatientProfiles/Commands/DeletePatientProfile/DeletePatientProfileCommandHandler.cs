using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.PatientProfiles.Commands.DeletePatientProfile;

public class DeletePatientProfileCommandHandler : IRequestHandler<DeletePatientProfileCommand, BaseResponse<PatientProfileDto>>
{
    protected readonly IPatientProfileRepository _patientProfileRepository;

    public DeletePatientProfileCommandHandler(IPatientProfileRepository patientProfileRepository)
    {
        _patientProfileRepository = patientProfileRepository;
    }

    public async Task<BaseResponse<PatientProfileDto>> Handle(DeletePatientProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<PatientProfileDto>();

        try
        {
            var patientProfile = await _patientProfileRepository.GetByIdRelationIncludingAsync(request.Id);

            if (patientProfile == null)
                throw new ProfileDoesNotExistException();

            await _patientProfileRepository.DeleteAsync(request.Id);
            await _patientProfileRepository.SaveAsync(cancellationToken);

            patientProfile = await _patientProfileRepository.GetByIdAsync(request.Id);

            if (patientProfile is null)
            {
                response.Succcess = true;
                response.Message = "Patient profile has been deleted successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}