using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MockZStore.BuildingBlocks.Abstractions.Registrations;
using MockZStore.Modules.AIAssistant.Infrastructure.Extensions;

namespace MockZStore.Modules.AIAssistant.Endpoints
{
    public class AIAssistantRegistration : IModuleRegistration
    {
        public void Configure(IApplicationBuilder app)
        {
            return;
        }

        public void MapEndpoints(IEndpointRouteBuilder endpoints)
        {
            return;
        }

        public void RegisterServices(IServiceCollection services, IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection") ??
               throw new ArgumentNullException("Connection string 'IdentityDatabase' not found.");

            services.AddAIAssistantContext(connectionString);
        }
    }
}
