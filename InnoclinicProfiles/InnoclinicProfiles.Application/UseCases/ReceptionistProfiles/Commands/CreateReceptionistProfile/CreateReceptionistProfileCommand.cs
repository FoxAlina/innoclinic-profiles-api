using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.DTOs;
using MediatR;

namespace InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.Commands.CreateReceptionistProfile;

[AuthorizeRoles(Domain.Common.UserRoles.Admin, Domain.Common.UserRoles.Receptionist)]
public record CreateReceptionistProfileCommand
(
    string FirstName,
    string MiddleName,
    string LastName,
    string Email,
    string PhoneNumber,
    List<Guid?> OfficeIds
) : IRequest<BaseResponse<ReceptionistProfileDto>>;