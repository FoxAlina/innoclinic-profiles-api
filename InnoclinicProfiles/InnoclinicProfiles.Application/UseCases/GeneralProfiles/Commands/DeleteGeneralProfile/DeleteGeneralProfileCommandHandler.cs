using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.GeneralProfiles.Commands.DeleteGeneralProfile;

public class DeleteGeneralProfileCommandHandler : IRequestHandler<DeleteGeneralProfileCommand, BaseResponse<GeneralProfile>>
{
    protected readonly IGeneralProfileRepository _generalProfileRepository;

    public DeleteGeneralProfileCommandHandler(IGeneralProfileRepository generalProfileRepository)
    {
        _generalProfileRepository = generalProfileRepository;
    }

    public async Task<BaseResponse<GeneralProfile>> Handle(DeleteGeneralProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<GeneralProfile>();

        try
        {
            var office = await _generalProfileRepository.GetByIdAsync(request.Id);

            if (office == null)
                throw new ProfileDoesNotExistException();

            await _generalProfileRepository.DeleteAsync(request.Id);
            await _generalProfileRepository.SaveAsync();

            office = await _generalProfileRepository.GetByIdAsync(request.Id);

            if (office is null)
            {
                response.Succcess = true;
                response.Message = "General profile was deleted successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
