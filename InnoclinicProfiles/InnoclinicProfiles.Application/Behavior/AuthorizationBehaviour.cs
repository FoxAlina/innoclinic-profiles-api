using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Application.UseCases.Common;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.Commands.EditDoctorProfile;
using InnoclinicProfiles.Application.UseCases.DoctorProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.PatientProfiles.DTOs;
using InnoclinicProfiles.Application.UseCases.ReceptionistProfiles.DTOs;
using InnoclinicProfiles.Domain.Common;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;
using System.Reflection;

namespace InnoclinicProfiles.Application.UseCases.Behavior;

public class AuthorizationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    private readonly IUser _user;
    private readonly IGeneralProfileRepository _generalProfileRepository;
    private readonly IUserRepository _userRepository;

    public AuthorizationBehaviour(IUser user,
        IGeneralProfileRepository generalProfileRepository,
        IUserRepository userRepository)
    {
        _user = user;
        _generalProfileRepository = generalProfileRepository;
        _userRepository = userRepository;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        ValidateAuthRolesAttributes(request);
        await ValidateAuthPoliciesAttributes(request);

        return await next();
    }

    private void ValidateAuthRolesAttributes(TRequest request)
    {
        var authorizeAttributes = request.GetType().GetCustomAttributes<AuthorizeRolesAttribute>();

        if (!authorizeAttributes.Any())
        {
            return;
        }

        if (_user.Id == Guid.Empty)
        {
            throw new UnauthorizedAccessException();
        }

        var authRoles = authorizeAttributes.Where(a => a.Roles.Length != 0).SelectMany(u => u.Roles);

        if (!authRoles.Any())
        {
            return;
        }

        var authorized = false;

        foreach (var role in authRoles)
        {
            var isInRole = _user.Roles?.Any(x => role.ToString() == x) ?? false;

            if (isInRole)
            {
                authorized = true;
                break;
            }
        }

        if (!authorized)
        {
            throw new ForbiddenAccessException();
        }
    }

    private async Task ValidateAuthPoliciesAttributes(TRequest request)
    {
        var authorizeAttributes = request.GetType().GetCustomAttributes<AuthPolicyAttribute>();

        if (!authorizeAttributes.Any())
        {
            return;
        }

        if (_user.Id == Guid.Empty)
        {
            throw new UnauthorizedAccessException();
        }

        var authPolicies = authorizeAttributes.Where(a => a.Policies.Length != 0).SelectMany(u => u.Policies);

        if (!authPolicies.Any())
        {
            return;
        }

        var authorized = false;

        if (_user.Roles != null && _user.Roles.Contains(UserRoles.Admin.ToString()))
        {
            authorized = true;
        }
        else
        {
            foreach (var policy in authPolicies)
            {
                switch (policy)
                {
                    case Domain.Common.AuthPolicy:
                        authorized = await CheckRequestOwnership(request);
                        break;
                }

                if (authorized)
                    break;
            }
        }

        if (!authorized)
        {
            throw new ForbiddenAccessException();
        }
    }

    private async Task<bool> CheckRequestOwnership(TRequest request)
    {
        bool authorized = false;

        if (request is BaseEditProfileCommand<DoctorProfileDto> editDoctorProfileCommand)
            authorized = await CheckOwner(editDoctorProfileCommand);
        if (request is BaseEditProfileCommand<PatientProfileDto> editPatientProfileCommand)
            authorized = await CheckOwner(editPatientProfileCommand);
        if (request is BaseEditProfileCommand<ReceptionistProfileDto> editReceptionistProfileCommand)
            authorized = await CheckOwner(editReceptionistProfileCommand);

        return authorized;
    }

    private async Task<bool> CheckOwner<T>(BaseEditProfileCommand<T> editCommand)
    {
        bool authorized = false;
        var generalProfile = await _generalProfileRepository.GetByIdAsync(editCommand.Id);
        var user = await _userRepository.GetByIdAsync(_user.Id);

        if (generalProfile != null
            && user != null
            && generalProfile.Email == user.Email)
        {
            authorized = true;
        }

        return authorized;
    }
}
