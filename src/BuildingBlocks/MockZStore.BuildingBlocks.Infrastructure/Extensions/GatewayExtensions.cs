using Microsoft.Extensions.DependencyInjection;
using MockZStore.BuildingBlocks.Abstractions.GatwayProcessors;
using MockZStore.BuildingBlocks.Infrastructure.GatwayProcessors;

namespace MockZStore.BuildingBlocks.Infrastructure.Extensions;

public static class GatewayExtensions
{
    public static IServiceCollection AddGatewayProcessors(this IServiceCollection services)
    {
        // Register the multi-purpose GatewayProcessor which implements specialized gateways and the generic processor
        services.AddScoped<GatewayProcessor>();
        services.AddScoped<IGatewayProcessor>(sp => sp.GetRequiredService<GatewayProcessor>());
        services.AddScoped<ICommandGateway>(sp => sp.GetRequiredService<GatewayProcessor>());
        services.AddScoped<IRequestGateway>(sp => sp.GetRequiredService<GatewayProcessor>());
        services.AddScoped<IQueryGateway>(sp => sp.GetRequiredService<GatewayProcessor>());
        return services;
    }
}
