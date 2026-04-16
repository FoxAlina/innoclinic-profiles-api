using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Queries.GetDoctorProfile;

public class GetDoctorProfileQueryHandler : IRequestHandler<GetDoctorProfileQuery, BaseResponse<ProfileDto>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;

    public GetDoctorProfileQueryHandler(IDoctorProfileRepository doctorProfileRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
    }

    public async Task<BaseResponse<ProfileDto>> Handle(GetDoctorProfileQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<ProfileDto>();

        try
        {
            var doctorProfile = await _doctorProfileRepository.GetByIdAsync(request.Id, cancellationToken);

            if (doctorProfile == null)
                throw new DomainException("Doctor profile was not found.");

            response.Data = new ProfileDto(doctorProfile.Id,
                doctorProfile.ProfileType,
                doctorProfile.FirstName,
                doctorProfile.MiddleName,
                doctorProfile.LastName,
                doctorProfile.Email,
                doctorProfile.PhoneNumber,
                doctorProfile.Status,
                doctorProfile.CreateDateTime);

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Doctor profile was found successfuly.";
            }
        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
