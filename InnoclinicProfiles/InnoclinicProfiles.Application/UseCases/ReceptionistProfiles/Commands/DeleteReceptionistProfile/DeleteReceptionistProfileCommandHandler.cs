using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Commands.DeleteReceptionistProfile;

public class DeleteReceptionistProfileCommandHandler : IRequestHandler<DeleteReceptionistProfileCommand, BaseResponse<ReceptionistProfileDto>>
{
    protected readonly IReceptionistProfileRepository _receptionistProfileRepository;

    public DeleteReceptionistProfileCommandHandler(IReceptionistProfileRepository receptionistProfileRepository)
    {
        _receptionistProfileRepository = receptionistProfileRepository;
    }

    public async Task<BaseResponse<ReceptionistProfileDto>> Handle(DeleteReceptionistProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<ReceptionistProfileDto>();

        try
        {
            var receptionistProfile = await _receptionistProfileRepository.GetByIdRelationIncludingAsync(request.Id);

            if (receptionistProfile == null)
                throw new ProfileDoesNotExistException();

            await _receptionistProfileRepository.DeleteAsync(request.Id);
            await _receptionistProfileRepository.SaveAsync(cancellationToken);

            receptionistProfile = await _receptionistProfileRepository.GetByIdAsync(request.Id);

            if (receptionistProfile is null)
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