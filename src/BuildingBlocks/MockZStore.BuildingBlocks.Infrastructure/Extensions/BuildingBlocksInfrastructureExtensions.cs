using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MockZStore.BuildingBlocks.Abstractions.Registrations;
using MockZStore.BuildingBlocks.Abstractions.Repositories;
using MockZStore.BuildingBlocks.Infrastructure.Registrations;
using MockZStore.BuildingBlocks.Infrastructure.Repositories;
using System.Reflection;

namespace MockZStore.BuildingBlocks.Infrastructure.Extensions;

public static class BuildingBlocksInfrastructureExtensions
{
    public static IServiceCollection AddBuildingBlocksInfrastructure
    (
        this IServiceCollection services,
        IConfiguration configuration,
        params Assembly[] assembliesToScan
    )
    {
        // Register basic building blocks
        services.AddCqrs();
        services.AddPipelines();
        services.AddGatewayProcessors();

        // Register handlers and validators discovered in provided assemblies
        if (assembliesToScan != null && assembliesToScan.Length > 0)
        {
            services.AddHandlers(assembliesToScan);
            services.AddValidators(assembliesToScan);
        }

        services.AddSingleton<IMigrator, Migrator>();
        services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
        services.AddAzureBlobStorageService();

        return services;
    }
}
