using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.EditDoctorProfile;

public class EditDoctorProfileCommandHandler : IRequestHandler<EditDoctorProfileCommand, BaseResponse<DoctorProfileDto>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;
    protected readonly IProfileOfficeRepository _profileOfficeRepository;
    protected readonly ISpecializationDoctorRepository _specializationDoctorRepository;
    protected readonly IOfficeRepository _officeRepository;
    protected readonly ISpecializationRepository _specializationRepository;

    public EditDoctorProfileCommandHandler(
        IDoctorProfileRepository doctorProfileRepository,
        IProfileOfficeRepository profileOfficeRepository,
        ISpecializationDoctorRepository specializationDoctorRepository,
        IOfficeRepository officeRepository,
        ISpecializationRepository specializationRepository)
    {
        _doctorProfileRepository = doctorProfileRepository;
        _profileOfficeRepository = profileOfficeRepository;
        _specializationDoctorRepository = specializationDoctorRepository;
        _officeRepository = officeRepository;
        _specializationRepository = specializationRepository;
    }

    public async Task<BaseResponse<DoctorProfileDto>> Handle(EditDoctorProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<DoctorProfileDto>();

        try
        {
            var doctorProfile = await _doctorProfileRepository.GetByIdRelationIncludingAsync(request.Id, cancellationToken);

            if (doctorProfile == null)
                throw new ProfileDoesNotExistException();

            doctorProfile.CareerStartYear = request.ProfileDto.CareerStartYear != null ? request.ProfileDto.CareerStartYear.Value : doctorProfile.CareerStartYear;
            doctorProfile.FirstName = request.ProfileDto.FirstName != null ? request.ProfileDto.FirstName : doctorProfile.FirstName;
            doctorProfile.MiddleName = request.ProfileDto.MiddleName != null ? request.ProfileDto.MiddleName : doctorProfile.MiddleName;
            doctorProfile.LastName = request.ProfileDto.LastName != null ? request.ProfileDto.LastName : doctorProfile.LastName;
            doctorProfile.Email = request.ProfileDto.Email != null ? request.ProfileDto.Email : doctorProfile.Email;
            doctorProfile.PhoneNumber = request.ProfileDto.PhoneNumber != null ? request.ProfileDto.PhoneNumber : doctorProfile.PhoneNumber;
            doctorProfile.Status = request.ProfileDto.Status != null ? request.ProfileDto.Status.Value : doctorProfile.Status;

            if (request.ProfileDto.ProfileOfficeIds != null)
            {
                await ValidateExistenceOffices(request.ProfileDto.ProfileOfficeIds);

                UpdateOffices(doctorProfile, request.ProfileDto.ProfileOfficeIds);
            }

            if (request.ProfileDto.SpecializationIds != null)
            {
                await ValidateExistenceSpecializations(request.ProfileDto.SpecializationIds);

                UpdateSpecializations(doctorProfile, request.ProfileDto.SpecializationIds);
            }

            _doctorProfileRepository.Update(doctorProfile);
            await _doctorProfileRepository.SaveAsync(cancellationToken);

            doctorProfile = await _doctorProfileRepository.GetByIdRelationIncludingAsync(doctorProfile.Id, cancellationToken);

            if (doctorProfile == null)
                throw new ProfileDoesNotExistException();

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

    private async Task ValidateExistenceOffices(List<Guid?> profileOfficeIds)
    {
        if (profileOfficeIds.Count != 0 && !await _officeRepository.IdsExistAsync(profileOfficeIds.Where(poId => poId is not null).Select(poId => poId!.Value).ToList()))
            throw new DomainException("Office does not exist in the database.");
    }

    private async Task ValidateExistenceSpecializations(List<Guid?> specializationDoctorIds)
    {
        if (specializationDoctorIds.Count != 0 && !await _specializationRepository.IdsExistAsync(specializationDoctorIds.Where(spId => spId is not null).Select(spId => spId!.Value).ToList()))
            throw new DomainException("Specialization does not exist in the database.");
    }

    private void UpdateOffices(DoctorProfile doctorProfile, List<Guid?> officeIds)
    {
        doctorProfile.ProfileOffices.Clear();
        doctorProfile.ProfileOffices.AddRange(officeIds.Select(oId => new ProfileOffice
        {
            GeneralProfileId = doctorProfile.Id,
            OfficeId = oId
        }));
    }

    private void UpdateSpecializations(DoctorProfile doctorProfile, List<Guid?> specializationIds)
    {
        doctorProfile.SpecializationDoctors.Clear();
        doctorProfile.SpecializationDoctors.AddRange(specializationIds.Select(oId => new SpecializationDoctor
        {
            DoctorProfileId = doctorProfile.Id,
            SpecializationId = oId
        }));
    }
}
