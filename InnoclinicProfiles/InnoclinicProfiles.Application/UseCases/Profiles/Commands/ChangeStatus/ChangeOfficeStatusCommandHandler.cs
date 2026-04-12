using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Domain.Exceptions;
using InnoclinicProfiles.Application.UseCases.Profiles.DTOs;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.Profiles.Commands.ChangeStatus;

public class ChangeOfficeStatusCommandHandler : IRequestHandler<ChangeOfficeStatusCommand, BaseResponse<ProfileDto>>
{
    protected readonly IOfficeRepository _officeRepository;

    public ChangeOfficeStatusCommandHandler(IOfficeRepository officeRepository)
    {
        _officeRepository = officeRepository;
    }

    public async Task<BaseResponse<ProfileDto>> Handle(ChangeOfficeStatusCommand request, CancellationToken cancellationToken)
    {
        var response = new BaseResponse<ProfileDto>();

        try
        {
            var office = await _officeRepository.GetByIdAsync(request.Id);

            if (office == null)
                throw new OfficeDoesNotExistException();

            office.Status = request.StatusDto.Status;

            _officeRepository.Update(office);
            await _officeRepository.SaveAsync();

            //response.Data = new OfficeDto(office.Id, office.Name, office.Address, office.Status, office.PhoneNumber, office.CreateDateTime);

            if (response.Data is not null)
            {
                response.Succcess = true;
                response.Message = "Status was updated successfuly!";
            }

        }
        catch (Exception ex)
        {
            response.Message = ex.Message;
        }

        return response;
    }
}
