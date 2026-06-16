using Microsoft.EntityFrameworkCore;
using MockZStore.Modules.Inventory.Service;
using MockZStore.Modules.Inventory.Service.Entities;

namespace MockZStore.Modules.Inventory.Infrastructure.Contexts
{
    public class InventoryDbContext : DbContext
    {
        public virtual DbSet<Service.Entities.Category> Category { get; set; } = null!;

        public virtual DbSet<Service.Entities.Tag> Tag { get; set; } = null!;

        public virtual DbSet<Service.Entities.Product> Product { get; set; } = null!;

        public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema(Constants.SchemaName);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(InventoryDbContext).Assembly);

        }
    }
}
