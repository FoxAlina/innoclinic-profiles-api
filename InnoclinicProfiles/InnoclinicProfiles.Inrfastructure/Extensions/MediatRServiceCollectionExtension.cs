using FluentValidation;
using InnoclinicProfiles.Application.Behavior;
using InnoclinicProfiles.Application.UseCases.Behavior;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.Commands.CreateGeneralProfile;
using InnoclinicProfiles.Application.UseCases.GeneralProfiles.Queries.GetGeneralProfilesList;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace InnoclinicProfiles.Infrastructure.Extensions;

public static class MediatRServiceCollectionExtension
{
    public static IServiceCollection AddMediatRComponents(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining(typeof(GetGeneralProfilesListQueryHandler)));
        serviceCollection.AddValidatorsFromAssemblyContaining(typeof(CreateGeneralProfileCommandValidator));

        serviceCollection.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        serviceCollection.AddTransient(typeof(IPipelineBehavior<,>), typeof(AuthorizationBehaviour<,>));

        return serviceCollection;
    }
}
