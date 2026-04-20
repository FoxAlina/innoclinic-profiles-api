using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.EditDoctorProfile;

public class EditDoctorProfileCommandHandler : IRequestHandler<EditDoctorProfileCommand, BaseResponse<DoctorProfileDto>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;
    protected readonly IProfileOfficeRepository _profileOfficeRepository;
    protected readonly ISpecializationDoctorRepository _specializationDoctorRepository;

    public EditDoctorProfileCommandHandler(
        IDoctorProfileRepository doctorProfileRepository,
        IProfileOfficeRepository profileOfficeRepository,
        ISpecializationDoctorRepository specializationDoctorRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
        _profileOfficeRepository = profileOfficeRepository;
        _specializationDoctorRepository = specializationDoctorRepository;
    }

    public async Task<BaseResponse<DoctorProfileDto>> Handle(EditDoctorProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<DoctorProfileDto>();

        try
        {
            var doctorProfile = await _doctorProfileRepository.GetByIdWithProfileOfficesAsync(request.Id, cancellationToken);

            if (doctorProfile == null)
                throw new ProfileDoesNotExistException();

            doctorProfile.CareerStartYear = request.ProfileDto.CareerStartYear != null ? request.ProfileDto.CareerStartYear.Value : doctorProfile.CareerStartYear;
            doctorProfile.FirstName = request.ProfileDto.FirstName != null ? request.ProfileDto.FirstName : doctorProfile.FirstName;
            doctorProfile.MiddleName = request.ProfileDto.MiddleName != null ? request.ProfileDto.MiddleName : doctorProfile.MiddleName;
            doctorProfile.LastName = request.ProfileDto.LastName != null ? request.ProfileDto.LastName : doctorProfile.LastName;
            doctorProfile.Email = request.ProfileDto.Email != null ? request.ProfileDto.Email : doctorProfile.Email;
            doctorProfile.PhoneNumber = request.ProfileDto.PhoneNumber != null ? request.ProfileDto.PhoneNumber : doctorProfile.PhoneNumber;
            doctorProfile.Status = request.ProfileDto.Status != null ? request.ProfileDto.Status.Value : doctorProfile.Status;

            _doctorProfileRepository.Update(doctorProfile);
            await _doctorProfileRepository.SaveAsync(cancellationToken);

            if (request.ProfileDto.ProfileOfficeIds != null)
                _profileOfficeRepository.UpdateRange(request.Id, request.ProfileDto.ProfileOfficeIds);

            await _profileOfficeRepository.SaveAsync(cancellationToken);

            if (request.ProfileDto.SpecializationIds != null)
                _specializationDoctorRepository.UpdateRange(request.Id, request.ProfileDto.SpecializationIds);

            await _specializationDoctorRepository.SaveAsync(cancellationToken);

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
                response.Message = "Doctor profile was updated successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
