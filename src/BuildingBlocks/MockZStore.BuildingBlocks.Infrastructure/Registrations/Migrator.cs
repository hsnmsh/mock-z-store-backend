using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MockZStore.BuildingBlocks.Abstractions.Registrations;

namespace MockZStore.BuildingBlocks.Infrastructure.Registrations
{
    public class Migrator : IMigrator
    {
        private readonly ILogger<Migrator> _logger;

        public Migrator(ILogger<Migrator> logger)
        {
            _logger = logger;
        }

        public void MigrateDatabase(IHost host)
        {
            using var scope = host.Services.CreateScope();
            var services = scope.ServiceProvider;

            try
            {
                var contexts = services.GetServices<DbContext>();

                foreach (var context in contexts)
                {
                    context.Database.Migrate();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while migrating the database.");

                throw;
            }
        }
    }
}
