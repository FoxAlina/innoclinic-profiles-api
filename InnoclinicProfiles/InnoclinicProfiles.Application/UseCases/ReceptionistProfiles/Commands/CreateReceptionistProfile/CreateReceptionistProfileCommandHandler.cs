using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Commands.CreateReceptionistProfile;

public class CreateReceptionistProfileCommandHandler : IRequestHandler<CreateReceptionistProfileCommand, BaseResponse<ReceptionistProfileDto>>
{
    protected readonly IReceptionistProfileRepository _receptionistProfileRepository;
    protected readonly IProfileOfficeRepository _profileOfficeRepository;

    public CreateReceptionistProfileCommandHandler(
        IReceptionistProfileRepository receptionistProfileRepository,
        IProfileOfficeRepository profileOfficeRepository)
    {
        _receptionistProfileRepository = receptionistProfileRepository;
        _profileOfficeRepository = profileOfficeRepository;
    }

    public async Task<BaseResponse<ReceptionistProfileDto>> Handle(CreateReceptionistProfileCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<ReceptionistProfileDto>();

        try
        {
            var receptionistProfile = await _receptionistProfileRepository.GetByEmailAsync(request.Email, cancellationToken);

            if (receptionistProfile != null)
                throw new ProfileAlreadyExistsException();

            receptionistProfile = new ReceptionistProfile
            {
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber
            };

            _receptionistProfileRepository.Insert(receptionistProfile);
            await _receptionistProfileRepository.SaveAsync(cancellationToken);

            List<ProfileOffice> profileOffices = request.OfficeIds
                .Where(o => o is not null)
                .Select(o => new ProfileOffice
                {
                    GeneralProfileId = receptionistProfile.Id,
                    OfficeId = o!.Value
                })
                .ToList();

            _profileOfficeRepository.InsertRange(profileOffices);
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
                    profileOffices
                    .Where(o => o.Office is not null)
                    .Select(o => new OfficeDto(
                        o.Office!.Id,
                        o.Office.Name,
                        o.Office.Address))
                    .ToList());

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Receptionist profile was created successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}