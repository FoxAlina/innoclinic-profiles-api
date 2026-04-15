using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.GeneralProfiles.Commands.EditGeneralProfile;

public class EditOfficeCommandHandler : IRequestHandler<EditGeneralProfileCommand, BaseResponse<GeneralProfile>>
{
    protected readonly IGeneralProfileRepository _generalProfileRepository;

    public EditOfficeCommandHandler(IGeneralProfileRepository generalProfileRepository)
    {
        _generalProfileRepository = generalProfileRepository;
    }

    public async Task<BaseResponse<GeneralProfile>> Handle(EditGeneralProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<GeneralProfile>();

        try
        {
            var generalProfile = await _generalProfileRepository.GetByIdAsync(request.Id);

            if (generalProfile == null)
                throw new ProfileDoesNotExistException();

            generalProfile.FirstName = request.ProfileDto.FirstName != null ? request.ProfileDto.FirstName : generalProfile.FirstName;
            generalProfile.MiddleName = request.ProfileDto.MiddleName != null ? request.ProfileDto.MiddleName : generalProfile.MiddleName;
            generalProfile.LastName = request.ProfileDto.LastName != null ? request.ProfileDto.LastName : generalProfile.LastName;
            generalProfile.Email = request.ProfileDto.Email != null ? request.ProfileDto.Email : generalProfile.Email;
            generalProfile.PhoneNumber = request.ProfileDto.PhoneNumber != null ? request.ProfileDto.PhoneNumber : generalProfile.PhoneNumber;

            _generalProfileRepository.Update(generalProfile);
            await _generalProfileRepository.SaveAsync();

            response.Data = generalProfile;

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "General profile was updated successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
