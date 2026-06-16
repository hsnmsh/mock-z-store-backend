using Microsoft.Extensions.DependencyInjection;
using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Infrastructure.Cqrs;

namespace MockZStore.BuildingBlocks.Infrastructure.Extensions;

public static class CqrsExtensions
{
    public static IServiceCollection AddCqrs(this IServiceCollection services)
    {
       
        // Also register DefaultDispatcher in case modules want to explicitly use it
        services.AddSingleton<IDispatcher, DefaultDispatcher>();


        return services;
    }
}
