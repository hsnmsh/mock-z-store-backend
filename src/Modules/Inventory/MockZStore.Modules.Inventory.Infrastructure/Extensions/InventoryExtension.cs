using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MockZStore.Modules.Inventory.Infrastructure.Extensions
{
    public static class InventoryExtension
    {
        public static IServiceCollection AddInventoryContext(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<Contexts.InventoryDbContext>(options =>
                options.UseNpgsql(connectionString));

            return services;
        }
    }
}
