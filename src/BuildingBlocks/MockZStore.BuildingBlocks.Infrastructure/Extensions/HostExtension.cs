using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MockZStore.BuildingBlocks.Abstractions.Registrations;
using System.Reflection;

namespace MockZStore.BuildingBlocks.Infrastructure.Extensions
{
    public static class HostExtension
    {

        public static void MigrateDatabase(this IHost host)
        {
            using var scope = host.Services.CreateScope();
            var services = scope.ServiceProvider;

            try
            {
                // Find all non-abstract types that inherit DbContext in loaded assemblies
                var assemblies = AppDomain.CurrentDomain.GetAssemblies();
                foreach (var assembly in assemblies)
                {
                    Type[] types;
                    try
                    {
                        types = assembly.GetTypes();
                    }
                    catch (ReflectionTypeLoadException ex)
                    {
                        types = ex.Types.Where(t => t != null).ToArray()!;
                    }

                    foreach (var type in types.Where(t => t != null && typeof(DbContext).IsAssignableFrom(t) && !t.IsAbstract))
                    {
                        // Try to resolve the concrete context from DI. If it's not registered, GetService returns null.
                        if (services.GetService(type) is DbContext context)
                        {
                            context.Database.Migrate();
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

        }
    }
}
