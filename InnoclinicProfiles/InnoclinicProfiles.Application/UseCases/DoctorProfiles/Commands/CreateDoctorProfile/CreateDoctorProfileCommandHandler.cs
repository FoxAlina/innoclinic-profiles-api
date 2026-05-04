using FluentValidation;
using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.CreateDoctorProfile;

public class CreateDoctorProfileCommandHandler : IRequestHandler<CreateDoctorProfileCommand, BaseResponse<DoctorProfileDto>>
{
    protected readonly IDoctorProfileRepository _doctorProfileRepository;
    protected readonly IProfileOfficeRepository _profileOfficeRepository;
    protected readonly ISpecializationDoctorRepository _specializationDoctorRepository;
    protected readonly IOfficeRepository _officeRepository;
    protected readonly ISpecializationRepository _specializationRepository;

    public CreateDoctorProfileCommandHandler(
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

    public async Task<BaseResponse<DoctorProfileDto>> Handle(CreateDoctorProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<DoctorProfileDto>();

        try
        {
            var doctorProfile = await _doctorProfileRepository.GetByEmailAsync(request.Email, cancellationToken);

            if (doctorProfile != null)
                throw new ProfileAlreadyExistsException();

            doctorProfile = new DoctorProfile
            {
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                CareerStartYear = request.CareerStartYear
            };

            if (request.OfficeIds != null)
            {
                await ValidateExistenceOffices(request.OfficeIds);

                List<ProfileOffice> profileOffices = request.OfficeIds
                    .Where(o => o is not null)
                    .Select(o => new ProfileOffice
                    {
                        GeneralProfileId = doctorProfile.Id,
                        OfficeId = o!.Value
                    })
                    .ToList();

                doctorProfile.ProfileOffices = profileOffices;
            }

            if (request.SpecializationIds != null)
            {
                await ValidateExistenceSpecializations(request.SpecializationIds);

                List<SpecializationDoctor> specializationDoctors = request.SpecializationIds
                    .Where(o => o is not null)
                    .Select(o => new SpecializationDoctor
                    {
                        DoctorProfileId = doctorProfile.Id,
                        SpecializationId = o!.Value
                    })
                    .ToList();

                doctorProfile.SpecializationDoctors = specializationDoctors;
            }

            _doctorProfileRepository.Insert(doctorProfile);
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
                response.Message = "Doctor profile was created successfuly!";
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
}
