using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Commands.EditReceptionistProfile;

public class EditReceptionistProfileCommandHandler : IRequestHandler<EditReceptionistProfileCommand, BaseResponse<ReceptionistProfileDto>>
{
    protected readonly IReceptionistProfileRepository _receptionistProfileRepository;
    protected readonly IProfileOfficeRepository _profileOfficeRepository;
    protected readonly IOfficeRepository _officeRepository;

    public EditReceptionistProfileCommandHandler(
        IReceptionistProfileRepository receptionistProfileRepository,
        IProfileOfficeRepository profileOfficeRepository,
        IOfficeRepository officeRepository)
    {
        _receptionistProfileRepository = receptionistProfileRepository;
        _profileOfficeRepository = profileOfficeRepository;
        _officeRepository = officeRepository;
    }

    public async Task<BaseResponse<ReceptionistProfileDto>> Handle(EditReceptionistProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<ReceptionistProfileDto>();

        try
        {
            var receptionistProfile = await _receptionistProfileRepository.GetByIdRelationIncludingAsync(request.Id, cancellationToken);

            if (receptionistProfile == null)
                throw new ProfileDoesNotExistException();

            receptionistProfile.FirstName = request.ProfileDto.FirstName != null ? request.ProfileDto.FirstName : receptionistProfile.FirstName;
            receptionistProfile.MiddleName = request.ProfileDto.MiddleName != null ? request.ProfileDto.MiddleName : receptionistProfile.MiddleName;
            receptionistProfile.LastName = request.ProfileDto.LastName != null ? request.ProfileDto.LastName : receptionistProfile.LastName;
            receptionistProfile.Email = request.ProfileDto.Email != null ? request.ProfileDto.Email : receptionistProfile.Email;
            receptionistProfile.PhoneNumber = request.ProfileDto.PhoneNumber != null ? request.ProfileDto.PhoneNumber : receptionistProfile.PhoneNumber;
            receptionistProfile.Status = request.ProfileDto.Status != null ? request.ProfileDto.Status.Value : receptionistProfile.Status;

            if (request.ProfileDto.ProfileOfficeIds != null)
            {
                await ValidateExistenceOffices(request.ProfileDto.ProfileOfficeIds);

                UpdateOffices(receptionistProfile, request.ProfileDto.ProfileOfficeIds);
            }

            _receptionistProfileRepository.Update(receptionistProfile);
            await _receptionistProfileRepository.SaveAsync(cancellationToken);

            receptionistProfile = await _receptionistProfileRepository.GetByIdRelationIncludingAsync(receptionistProfile.Id, cancellationToken);

            if (receptionistProfile == null)
                throw new ProfileDoesNotExistException();

            response.Data = new ReceptionistProfileDto(receptionistProfile.Id,
                    receptionistProfile.ProfileType,
                    receptionistProfile.FirstName,
                    receptionistProfile.MiddleName,
                    receptionistProfile.LastName,
                    receptionistProfile.Email,
                    receptionistProfile.PhoneNumber,
                    receptionistProfile.Status,
                    receptionistProfile.CreateDateTime,
                    receptionistProfile.ProfileOffices
                    .Where(o => o.Office is not null)
                    .Select(o => new OfficeDto(
                        o.Office!.Id,
                        o.Office.Name,
                        o.Office.Address))
                    .ToList());

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Receptionist profile was updated successfuly!";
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

    private void UpdateOffices(ReceptionistProfile receptionistProfile, List<Guid?> officeIds)
    {
        receptionistProfile.ProfileOffices.Clear();
        receptionistProfile.ProfileOffices.AddRange(officeIds.Select(oId => new ProfileOffice
        {
            GeneralProfileId = receptionistProfile.Id,
            OfficeId = oId
        }));
    }

}