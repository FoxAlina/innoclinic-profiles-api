using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Application.UseCases.AuthAttributes;
using InnoclinicProfiles.Domain.Exceptions;
using MediatR;
using System.Reflection;

namespace InnoclinicProfiles.Application.UseCases.Behavior;

public class AuthorizationBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
{
    private readonly IUser _user;

    public AuthorizationBehaviour(IUser user)
    {
        _user = user;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var authorizeAttributes = request.GetType().GetCustomAttributes<AuthorizeRolesAttribute>();

        if (authorizeAttributes.Any())
        {
            if (_user.Id == Guid.Empty)
            {
                throw new UnauthorizedAccessException();
            }

            var authorizeAttributesWithRoles = authorizeAttributes.Where(a => a.Roles.Any());

            if (!authorizeAttributesWithRoles.Any())
            {
                var authorized = false;

                foreach (var roles in authorizeAttributesWithRoles.Select(a => a.Roles))
                {
                    foreach (var role in roles)
                    {
                        var isInRole = _user.Roles?.Any(x => role.ToString() == x) ?? false;

                        if (isInRole)
                        {
                            authorized = true;
                            break;
                        }
                    }
                }

                if (!authorized)
                {
                    throw new ForbiddenAccessException();
                }
            }
        }

        return await next();
    }


}
