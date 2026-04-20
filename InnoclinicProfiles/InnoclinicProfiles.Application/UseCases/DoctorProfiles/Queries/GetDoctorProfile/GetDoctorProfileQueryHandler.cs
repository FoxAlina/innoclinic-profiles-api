using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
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
            var doctorProfile = await _doctorProfileRepository.GetByIdRelationIncludingAsync(request.Id, cancellationToken);

            if (doctorProfile == null)
                throw new DomainException("Doctor profile was not found.");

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
                    .Where(o => o.Office is not null)
                    .Select(o => new OfficeDto(
                        o.Office!.Id,
                        o.Office.Name,
                        o.Office.Address))
                    .ToList(),
                    doctorProfile.SpecializationDoctors
                    .Where(o => o.Specialization is not null)
                    .Select(o => new SpecializationDto(
                        o.Specialization!.Id,
                        o.Specialization.Name))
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
