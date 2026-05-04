using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Queries.GetReceptionistProfilesList;

public class GetReceptionistProfilesListQueryHandler : IRequestHandler<GetReceptionistProfilesListQuery, BaseResponse<List<ReceptionistProfileDto>>>
{
    protected readonly IReceptionistProfileRepository _receptionistProfileRepository;

    public GetReceptionistProfilesListQueryHandler(
        IReceptionistProfileRepository receptionistProfileRepository)
    {
        _receptionistProfileRepository = receptionistProfileRepository;
    }

    public async Task<BaseResponse<List<ReceptionistProfileDto>>> Handle(GetReceptionistProfilesListQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<List<ReceptionistProfileDto>>();

        try
        {
            var receptionistProfileList = await _receptionistProfileRepository.GetAllAsync(cancellationToken);

            if (receptionistProfileList == null)
            {
                throw new DomainException("Receptionist profiles were not found.");
            }

            List<ReceptionistProfileDto> profileDtoList;

            profileDtoList = receptionistProfileList.Select(
                u => new ReceptionistProfileDto(u.Id,
                    u.ProfileType,
                    u.FirstName,
                    u.MiddleName,
                    u.LastName,
                    u.Email,
                    u.PhoneNumber,
                    u.Status,
                    u.CreateDateTime))
                .ToList();

            response.Data = profileDtoList;

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Receptionist profiles were found successfuly.";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}