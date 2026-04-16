using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.GeneralProfiles.Queries.GetGeneralProfilesList;

public class GetGeneralProfilesListQueryHandler : IRequestHandler<GetGeneralProfilesListQuery, BaseResponse<List<GeneralProfile>>>
{
    protected readonly IGeneralProfileRepository _generalProfileRepository;

    public GetGeneralProfilesListQueryHandler(IGeneralProfileRepository generalProfileRepository)
    {
        _generalProfileRepository = generalProfileRepository;
    }

    public async Task<BaseResponse<List<GeneralProfile>>> Handle(GetGeneralProfilesListQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<List<GeneralProfile>>();

        try
        {
            var profileList = await _generalProfileRepository.GetAllAsync();

            if (profileList == null)
            {
                throw new DomainException("General profiles were not found.");
            }

            response.Data = profileList.ToList();

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "General profiles were found successfuly.";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
