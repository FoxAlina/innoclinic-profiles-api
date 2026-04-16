using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Queries.GetGeneralProfilesList;

public class GetGeneralProfilesListQueryHandler : IRequestHandler<GetGeneralProfilesListQuery, BaseResponse<List<ProfileDto>>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;

    public GetGeneralProfilesListQueryHandler(
        IDoctorProfileRepository doctorProfileRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
    }

    public async Task<BaseResponse<List<ProfileDto>>> Handle(GetGeneralProfilesListQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<List<ProfileDto>>();

        try
        {
            var doctorProfileList = await _doctorProfileRepository.GetAllAsync();

            if (doctorProfileList == null)
            {
                throw new DomainException("Doctor profiles were not found.");
            }

            List<ProfileDto> profileDtoList = new List<ProfileDto>();

            foreach (var doctorProfile in doctorProfileList)
            {
                //Todo: check loading
                /*var profileDto = new ProfileDto(doctorProfile.Id,
                    doctorProfile.GeneralProfile.ProfileType,
                    doctorProfile.GeneralProfile.FirstName,
                    doctorProfile.GeneralProfile.MiddleName,
                    doctorProfile.GeneralProfile.LastName,
                    doctorProfile.GeneralProfile.Email,
                    doctorProfile.GeneralProfile.PhoneNumber,
                    doctorProfile.GeneralProfile.Status,
                    doctorProfile.CreateDateTime);*/

                //profileDtoList.Add(profileDto);
            }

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
