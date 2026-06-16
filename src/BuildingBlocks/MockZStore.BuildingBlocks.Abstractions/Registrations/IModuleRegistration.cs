using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MockZStore.BuildingBlocks.Abstractions.Registrations
{
    public interface IModuleRegistration
    {
        void RegisterServices(IServiceCollection services, IConfiguration configuration);

        void MapEndpoints(IEndpointRouteBuilder endpoints);

        void Configure(IApplicationBuilder app);
    }
}
