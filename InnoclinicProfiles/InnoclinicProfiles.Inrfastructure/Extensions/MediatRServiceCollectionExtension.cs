using FluentValidation;
using InnoclinicProfiles.Application.Behavior;
using InnoclinicProfiles.Application.UseCases.Behavior;
using InnoclinicProfiles.Application.UseCases.Profiles.Commands.CreateOffice;
using InnoclinicProfiles.Application.UseCases.Profiles.Queries.GetOfficesList;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace InnoclinicProfiles.Infrastructure.Extensions;

public static class MediatRServiceCollectionExtension
{
    public static IServiceCollection AddMediatRComponents(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining(typeof(GetGeneralProfilesListQueryHandler)));
        serviceCollection.AddValidatorsFromAssemblyContaining(typeof(CreateOfficeCommandValidator));

        serviceCollection.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        serviceCollection.AddTransient(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehaviour<,>));

        return serviceCollection;
    }
}
