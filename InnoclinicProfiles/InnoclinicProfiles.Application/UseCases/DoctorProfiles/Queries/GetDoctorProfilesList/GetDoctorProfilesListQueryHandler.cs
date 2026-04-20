using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Queries.GetDoctorProfilesList;

public class GetDoctorProfilesListQueryHandler : IRequestHandler<GetDoctorProfilesListQuery, BaseResponse<List<DoctorProfileDto>>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;

    public GetDoctorProfilesListQueryHandler(
        IDoctorProfileRepository doctorProfileRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
    }

    public async Task<BaseResponse<List<DoctorProfileDto>>> Handle(GetDoctorProfilesListQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<List<DoctorProfileDto>>();

        try
        {
            var doctorProfileList = await _doctorProfileRepository.GetAllAsync(cancellationToken);

            if (doctorProfileList == null)
            {
                throw new DomainException("Doctor profiles were not found.");
            }

            List<DoctorProfileDto> profileDtoList;

            profileDtoList = doctorProfileList.Select(
                u => new DoctorProfileDto(u.Id,
                    u.ProfileType,
                    u.FirstName,
                    u.MiddleName,
                    u.LastName,
                    u.Email,
                    u.PhoneNumber,
                    u.Status,
                    u.CreateDateTime,
                    u.CareerStartYear))
                .ToList();

            response.Data = profileDtoList;

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Doctor profiles were found successfuly.";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }

}
