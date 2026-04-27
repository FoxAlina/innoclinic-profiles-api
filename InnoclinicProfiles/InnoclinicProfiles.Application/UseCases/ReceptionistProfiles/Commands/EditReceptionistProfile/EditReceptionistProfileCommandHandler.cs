using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Commands.EditReceptionistProfile;

public class EditReceptionistProfileCommandHandler : IRequestHandler<EditReceptionistProfileCommand, BaseResponse<ReceptionistProfileDto>>
{
    protected readonly IReceptionistProfileRepository _receptionistProfileRepository;
    protected readonly IProfileOfficeRepository _profileOfficeRepository;

    public EditReceptionistProfileCommandHandler(
        IReceptionistProfileRepository receptionistProfileRepository,
        IProfileOfficeRepository profileOfficeRepository)
    {
        _receptionistProfileRepository = receptionistProfileRepository;
        _profileOfficeRepository = profileOfficeRepository;
    }

    public async Task<BaseResponse<ReceptionistProfileDto>> Handle(EditReceptionistProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<ReceptionistProfileDto>();

        try
        {
            var receptionistProfile = await _receptionistProfileRepository.GetByIdWithProfileOfficesAsync(request.Id, cancellationToken);

            if (receptionistProfile == null)
                throw new ProfileDoesNotExistException();

            receptionistProfile.FirstName = request.ProfileDto.FirstName != null ? request.ProfileDto.FirstName : receptionistProfile.FirstName;
            receptionistProfile.MiddleName = request.ProfileDto.MiddleName != null ? request.ProfileDto.MiddleName : receptionistProfile.MiddleName;
            receptionistProfile.LastName = request.ProfileDto.LastName != null ? request.ProfileDto.LastName : receptionistProfile.LastName;
            receptionistProfile.Email = request.ProfileDto.Email != null ? request.ProfileDto.Email : receptionistProfile.Email;
            receptionistProfile.PhoneNumber = request.ProfileDto.PhoneNumber != null ? request.ProfileDto.PhoneNumber : receptionistProfile.PhoneNumber;
            receptionistProfile.Status = request.ProfileDto.Status != null ? request.ProfileDto.Status.Value : receptionistProfile.Status;

            _receptionistProfileRepository.Update(receptionistProfile);
            await _receptionistProfileRepository.SaveAsync(cancellationToken);

            if (request.ProfileDto.ProfileOfficeIds != null)
                _profileOfficeRepository.UpdateRange(request.Id, request.ProfileDto.ProfileOfficeIds);

            await _profileOfficeRepository.SaveAsync(cancellationToken);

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
}