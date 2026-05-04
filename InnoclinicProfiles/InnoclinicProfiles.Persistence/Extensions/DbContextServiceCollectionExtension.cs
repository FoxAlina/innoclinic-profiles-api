using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace InnoclinicProfiles.Persistence.Extensions;

public static class DbContextServiceCollectionExtension
{
    public static IServiceCollection AddDbContext(this IServiceCollection serviceCollection, string? connectionString)
    {
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string is not found.");
        }

        serviceCollection.AddDbContext<ApiDbContext>(options => options.UseNpgsql(connectionString));
        serviceCollection.AddScoped<IApiDbContext>(provider => provider.GetRequiredService<ApiDbContext>());

        return serviceCollection;
    }
}
