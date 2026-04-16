using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Queries.GetDoctorProfilesList;

public class GetDoctorProfilesListQueryHandler : IRequestHandler<GetDoctorProfilesListQuery, BaseResponse<List<ProfileDto>>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;

    public GetDoctorProfilesListQueryHandler(
        IDoctorProfileRepository doctorProfileRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
    }

    public async Task<BaseResponse<List<ProfileDto>>> Handle(GetDoctorProfilesListQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<List<ProfileDto>>();

        try
        {
            var doctorProfileList = await _doctorProfileRepository.GetAllAsync();

            if (doctorProfileList == null)
            {
                throw new DomainException("Doctor profiles were not found.");
            }

            List<ProfileDto> profileDtoList;// = new List<ProfileDto>();

            //foreach (var doctorProfile in doctorProfileList)
            //{
            //    var profileDto = new ProfileDto(doctorProfile.Id,
            //        doctorProfile.ProfileType,
            //        doctorProfile.FirstName,
            //        doctorProfile.MiddleName,
            //        doctorProfile.LastName,
            //        doctorProfile.Email,
            //        doctorProfile.PhoneNumber,
            //        doctorProfile.Status,
            //        doctorProfile.CreateDateTime);

            //    profileDtoList.Add(profileDto);
            //}

            profileDtoList = doctorProfileList.Select(
                u => new ProfileDto(u.Id,
                    u.ProfileType,
                    u.FirstName,
                    u.MiddleName,
                    u.LastName,
                    u.Email,
                    u.PhoneNumber,
                    u.Status,
                    u.CareerStartYear)).ToList();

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
