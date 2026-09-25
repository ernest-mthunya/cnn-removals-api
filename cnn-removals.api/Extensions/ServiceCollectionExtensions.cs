using cnn_removals.api.Services;

namespace cnn_removals.api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<IQuoteService, QuoteService>();
        services.AddOpenApi();

        return services;
    }
}
