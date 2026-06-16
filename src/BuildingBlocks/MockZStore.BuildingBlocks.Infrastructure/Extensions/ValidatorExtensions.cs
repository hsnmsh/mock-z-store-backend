using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using FluentValidation;

namespace MockZStore.BuildingBlocks.Infrastructure.Extensions;

public static class ValidatorExtensions
{
    /// <summary>
    /// Scans provided assemblies for FluentValidation validators implementing IValidator<T> and registers them.
    /// </summary>
    public static IServiceCollection AddValidators(this IServiceCollection services, params Assembly[] assemblies)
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
                    if (def == typeof(IValidator<>))
                    {
                        services.AddTransient(iface, type);
                    }
                }
            }
        }

        return services;
    }
}
