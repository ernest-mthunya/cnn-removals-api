using CnnRemovals.Application.Services;
using Microsoft.Extensions.Configuration;

namespace cnn_removals.api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<IQuoteService, QuoteService>();
        services.AddOpenApi();
        services.AddApplicationDbContext(configuration);

        return services;
    }
}
