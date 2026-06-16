using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using MockZStore.BuildingBlocks.Abstractions.Cqrs;

namespace MockZStore.BuildingBlocks.Infrastructure.Extensions;

public static class HandlerExtensions
{
    /// <summary>
    /// Scans provided assemblies for ICommandHandler and IQueryHandler implementations and registers them as scoped services.
    /// </summary>
    public static IServiceCollection AddHandlers(this IServiceCollection services, params Assembly[] assemblies)
    {
        if (assemblies == null || assemblies.Length == 0) return services;

        foreach (var assembly in assemblies)
        {
            var types = assembly.GetTypes().Where(t => t.IsClass && !t.IsAbstract).ToArray();

            foreach (var type in types)
            {
                var interfaces = type.GetInterfaces();

                foreach (var iface in interfaces)
                {
                    if (!iface.IsGenericType) continue;

                    var def = iface.GetGenericTypeDefinition();

                    if (def == typeof(ICommandHandler<>) || def == typeof(ICommandHandler<,>) || def == typeof(IQueryHandler<,>))
                    {
                        services.AddScoped(iface, type);
                    }
                }
            }
        }

        return services;
    }
}
