using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Queries.GetReceptionistProfile;

public class GetReceptionistProfileQueryHandler : IRequestHandler<GetReceptionistProfileQuery, BaseResponse<ReceptionistProfileDto>>
{
    protected readonly IReceptionistProfileRepository _patientProfileRepository;
    protected readonly IOfficeRepository _officeRepository;

    public GetReceptionistProfileQueryHandler(
        IReceptionistProfileRepository patientProfileRepository,
        IOfficeRepository officeRepository)
    {
        _patientProfileRepository = patientProfileRepository;
        _officeRepository = officeRepository;
    }

    public async Task<BaseResponse<ReceptionistProfileDto>> Handle(GetReceptionistProfileQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<ReceptionistProfileDto>();

        try
        {
            var patientProfile = await _patientProfileRepository.GetByIdRelationIncludingAsync(request.Id, cancellationToken);

            if (patientProfile == null)
                throw new ProfileDoesNotExistException();

            response.Data = new ReceptionistProfileDto(patientProfile.Id,
                    patientProfile.ProfileType,
                    patientProfile.FirstName,
                    patientProfile.MiddleName,
                    patientProfile.LastName,
                    patientProfile.Email,
                    patientProfile.PhoneNumber,
                    patientProfile.Status,
                    patientProfile.CreateDateTime,
                    patientProfile.ProfileOffices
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