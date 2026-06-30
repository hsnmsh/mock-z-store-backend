using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace MockZStore.Modules.AIAssistant.Infrastructure.Extensions
{
    public static class AIAssistantExtension
    {
        public static IServiceCollection AddAIAssistantContext(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<Contexts.AIAssistantDbContext>(options =>
                options.UseNpgsql(connectionString));

            return services;
        }
    }
}
