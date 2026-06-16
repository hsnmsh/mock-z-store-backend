using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MockZStore.Modules.Inventory.Infrastructure.Contexts;

namespace MockZStore.Modules.Inventory.Infrastructure.Factories
{
    public class InventoryDbContextFactory : IDesignTimeDbContextFactory<InventoryDbContext>
    {
        public InventoryDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<InventoryDbContext>();

            optionsBuilder.UseNpgsql(
                "Host=localhost;Port=5432;Database=MockZStore;Username=postgres;Password=admin");

            return new InventoryDbContext(optionsBuilder.Options);
        }
    }
}
