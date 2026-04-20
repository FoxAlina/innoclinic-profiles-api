using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Queries.GetDoctorProfile;

public class GetDoctorProfileQueryHandler : IRequestHandler<GetDoctorProfileQuery, BaseResponse<DoctorProfileDto>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;
    protected readonly IOfficeRepository _officeRepository;

    public GetDoctorProfileQueryHandler(
        IDoctorProfileRepository doctorProfileRepository,
        IOfficeRepository officeRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
        _officeRepository = officeRepository;
    }

    public async Task<BaseResponse<DoctorProfileDto>> Handle(GetDoctorProfileQuery request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<DoctorProfileDto>();

        try
        {
            var doctorProfile = await _doctorProfileRepository.GetByIdWithProfileOfficesAsync(request.Id, cancellationToken);

            if (doctorProfile == null)
                throw new DomainException("Doctor profile was not found.");

            //var doctorOffices = await _doctorProfileRepository.GetOfficesByDoctorIdAsync(doctorProfile.Id, cancellationToken);
            //List<OfficeDto> officeDtos = doctorOffices.Select(o => new OfficeDto ( o.Id, o.Name, o.Address)).ToList();

            //response.Data = new ProfileDto(doctorProfile.Id,
            //    doctorProfile.ProfileType,
            //    doctorProfile.FirstName,
            //    doctorProfile.MiddleName,
            //    doctorProfile.LastName,
            //    doctorProfile.Email,
            //    doctorProfile.PhoneNumber,
            //    doctorProfile.Status,
            //    doctorProfile.CreateDateTime,
            //    officeDtos);

            response.Data = new DoctorProfileDto(doctorProfile.Id,
                    doctorProfile.ProfileType,
                    doctorProfile.FirstName,
                    doctorProfile.MiddleName,
                    doctorProfile.LastName,
                    doctorProfile.Email,
                    doctorProfile.PhoneNumber,
                    doctorProfile.Status,
                    doctorProfile.CreateDateTime,
                    doctorProfile.CareerStartYear,
                    doctorProfile.ProfileOffices
                    ?.Where(o => o.Office is not null)
                    .Select(o => new OfficeDto(
                        o.Office!.Id,
                        o.Office.Name,
                        o.Office.Address))
                    .ToList());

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
