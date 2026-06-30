using Microsoft.EntityFrameworkCore;
using MockZStore.Modules.AIAssistant.Service;

namespace MockZStore.Modules.AIAssistant.Infrastructure.Contexts
{
    public class AIAssistantDbContext : DbContext
    {
        public virtual DbSet<Service.Entities.Conversation> Conversation { get; set; } = null!;

        public virtual DbSet<Service.Entities.Message> Message { get; set; } = null!;

        public AIAssistantDbContext(DbContextOptions<AIAssistantDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema(Constants.SchemaName);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AIAssistantDbContext).Assembly);
        }
    }
}
