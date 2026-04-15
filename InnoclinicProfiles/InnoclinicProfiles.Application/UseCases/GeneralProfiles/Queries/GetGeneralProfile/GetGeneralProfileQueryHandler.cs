using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.GeneralProfiles.Queries.GetGeneralProfile;

public class GetGeneralProfileQueryHandler : IRequestHandler<GetGeneralProfileQuery, BaseResponse<GeneralProfile>>
{
    protected readonly IGeneralProfileRepository _generalProfileRepository;

    public GetGeneralProfileQueryHandler(IGeneralProfileRepository generalProfileRepository)
    {
        _generalProfileRepository = generalProfileRepository;
    }

    public async Task<BaseResponse<GeneralProfile>> Handle(GetGeneralProfileQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<GeneralProfile>();

        try
        {
            var generalProfile = await _generalProfileRepository.GetByIdAsync(request.Id);

            if (generalProfile == null)
            {
                throw new DomainException("General profile was not found.");
            }

            response.Data = generalProfile;

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "General profile was found successfuly.";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
