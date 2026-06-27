using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Domain.Entities;
using InnoclinicRabbitMQContracts.MessageBrokerContracts;
using MassTransit;

namespace InnoclinicProfiles.Inrfastructure.MessageBroker;

public class PatientCreatedMessageConsumerService : IConsumer<CreatePatientProfile>
{
    private readonly IPatientProfileRepository _patientProfileRepository;
    public PatientCreatedMessageConsumerService(IPatientProfileRepository patientProfileRepository)
    {
        _patientProfileRepository = patientProfileRepository;
    }

    public async Task Consume(ConsumeContext<CreatePatientProfile> context)
    {
        var createPatientProfile = context.Message;

        PatientProfile patientProfile = new PatientProfile
        {
            FirstName = createPatientProfile.FirstName,
            LastName = createPatientProfile.LastName,
            Email = createPatientProfile.Email,
            MiddleName = String.Empty,
            PhoneNumber = String.Empty
        };

        _patientProfileRepository.Insert(patientProfile);
        await _patientProfileRepository.SaveAsync();

    }

}
