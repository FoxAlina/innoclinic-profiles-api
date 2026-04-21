using InnoclinicProfiles.Application.Interfaces.Repositories;
using InnoclinicProfiles.Persistence.Respositories;
using Microsoft.Extensions.DependencyInjection;

namespace InnoclinicProfiles.Persistence.Extensions;

public static class RepositoriesServiceCollectionExtension
{
    public static IServiceCollection AddRepositories(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<IGeneralProfileRepository, GeneralProfileRepository>();
        serviceCollection.AddScoped<IDoctorProfileRepository, DoctorProfileRepository>();
        serviceCollection.AddScoped<IPatientProfileRepository, PatientProfileRepository>();
        serviceCollection.AddScoped<IReceptionistProfileRepository, ReceptionistProfileRepository>();

        serviceCollection.AddScoped<IOfficeRepository, OfficeRepository>();
        serviceCollection.AddScoped<IProfileOfficeRepository, ProfileOfficeRepository>();
        serviceCollection.AddScoped<ISpecializationDoctorRepository, SpecializationDoctorRepository>();
        serviceCollection.AddScoped<IUserRepository, UserRepository>();
        serviceCollection.AddScoped<IUserRoleRepository, UserRoleRepository>();
        serviceCollection.AddScoped<ISpecializationRepository, SpecializationRepository>();

        return serviceCollection;
    }
}
