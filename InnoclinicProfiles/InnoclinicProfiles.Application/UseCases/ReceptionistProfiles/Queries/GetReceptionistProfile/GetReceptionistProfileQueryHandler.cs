using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Queries.GetReceptionistProfile;

public class GetReceptionistProfileQueryHandler : IRequestHandler<GetReceptionistProfileQuery, BaseResponse<ReceptionistProfileDto>>
{
    protected readonly IReceptionistProfileRepository _receptionistProfileRepository;
    protected readonly IOfficeRepository _officeRepository;

    public GetReceptionistProfileQueryHandler(
        IReceptionistProfileRepository receptionistProfileRepository,
        IOfficeRepository officeRepository)
    {
        _receptionistProfileRepository = receptionistProfileRepository;
        _officeRepository = officeRepository;
    }

    public async Task<BaseResponse<ReceptionistProfileDto>> Handle(GetReceptionistProfileQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<ReceptionistProfileDto>();

        try
        {
            var receptionistProfile = await _receptionistProfileRepository.GetByIdRelationIncludingAsync(request.Id, cancellationToken);

            if (receptionistProfile == null)
                throw new ProfileDoesNotExistException();

            response.Data = new ReceptionistProfileDto(receptionistProfile.Id,
                    receptionistProfile.ProfileType,
                    receptionistProfile.FirstName,
                    receptionistProfile.MiddleName,
                    receptionistProfile.LastName,
                    receptionistProfile.Email,
                    receptionistProfile.PhoneNumber,
                    receptionistProfile.Status,
                    receptionistProfile.CreateDateTime,
                    receptionistProfile.ProfileOffices
                    .Where(o => o.Office is not null)
                    .Select(o => new OfficeDto(
                        o.Office!.Id,
                        o.Office.Name,
                        o.Office.Address))
                    .ToList());

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Receptionist profile was found successfuly.";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}