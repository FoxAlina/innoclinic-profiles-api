using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.GeneralProfiles.Commands.CreateGeneralProfile;

public class CreateGeneralProfileCommandHandler : IRequestHandler<CreateGeneralProfileCommand, BaseResponse<GeneralProfile>>
{
    protected readonly IGeneralProfileRepository _generalProfileRepository;

    public CreateGeneralProfileCommandHandler(IGeneralProfileRepository generalProfileRepository)
    {
        _generalProfileRepository = generalProfileRepository;
    }

    public async Task<BaseResponse<GeneralProfile>> Handle(CreateGeneralProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<GeneralProfile>();

        try
        {
            var generalProfile = await _generalProfileRepository.GetByEmailAsync(request.Email);

            if (generalProfile != null)
                throw new ProfileAlreadyExistsException();

            generalProfile = new GeneralProfile
            {
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber
            };

            _generalProfileRepository.Insert(generalProfile);
            await _generalProfileRepository.SaveAsync();

            response.Data = generalProfile;

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "General profile was created successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
