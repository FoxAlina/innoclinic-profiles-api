using InnoclinicProfiles.Inrfastructure.MessageBroker;
using InnoclinicRabbitMQContracts.MessageBrokerContracts;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InnoclinicProfiles.Inrfastructure.Extensions;

public static class MassTransitServiceCollectionExtension
{
    public static IServiceCollection AddMassTransitServices(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        serviceCollection.AddMassTransit(cfg =>
        {
            cfg.SetKebabCaseEndpointNameFormatter();

            cfg.AddConsumer<PatientCreatedMessageConsumerService>();

            cfg.UsingRabbitMq((context, bus) =>
            {
                bus.Host(configuration["RabbitMQSettings:Host"], "/", h =>
                {
                    h.Username(configuration["RabbitMQSettings:UserName"]);
                    h.Password(configuration["RabbitMQSettings:Password"]);
                });

                bus.Message<CreatePatientProfile>(m =>
                {
                    m.SetEntityName(configuration["RabbitMQSettings:ExchangeName"]);
                });

                //bus.ReceiveEndpoint(configuration["RabbitMQSettings:UserProfileMaintainQueue"], e =>
                //{
                //    e.ConfigureConsumer<PatientCreatedMessageConsumerService>(context);

                //    e.UseMessageRetry(r => r.Interval(3, TimeSpan.FromSeconds(5)));
                //    e.PrefetchCount = 16;
                //    e.ConcurrentMessageLimit = 8;
                //});

                bus.ConfigureEndpoints(context);
            });
        });

        serviceCollection.AddHealthChecks();

        return serviceCollection;
    }
}
