using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using MockZStore.Modules.AIAssistant.Infrastructure.Contexts;

namespace MockZStore.Modules.AIAssistant.Infrastructure.Factories;

public class AIAssistantDbContextFactory : IDesignTimeDbContextFactory<AIAssistantDbContext>
{
    public AIAssistantDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AIAssistantDbContext>();

        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=MockZStore;Username=postgres;Password=admin");

        return new AIAssistantDbContext(optionsBuilder.Options);
    }
}
