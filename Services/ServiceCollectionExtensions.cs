using Microsoft.Extensions.DependencyInjection;
using Services.Implementations;

namespace Services;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<LookupService>();
        services.AddScoped<CompetitionService>();
        services.AddScoped<ClubService>();
        services.AddScoped<PlayerService>();
        services.AddScoped<TransferService>();
        services.AddScoped<GameService>();

        return services;
    }
}
