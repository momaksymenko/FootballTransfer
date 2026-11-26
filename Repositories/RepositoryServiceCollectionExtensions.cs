using Microsoft.Extensions.DependencyInjection;
using Repositories.Implementations;
using Repositories.Interfaces;

namespace Repositories;

public static class RepositoryServiceCollectionExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<CompetitionRepository>();
        services.AddScoped<ClubRepository>();
        services.AddScoped<PlayerRepository>();
        services.AddScoped<TransferRepository>();
        services.AddScoped<GameRepository>();
        services.AddScoped<PlayerValuationRepository>();

        return services;
    }
}
