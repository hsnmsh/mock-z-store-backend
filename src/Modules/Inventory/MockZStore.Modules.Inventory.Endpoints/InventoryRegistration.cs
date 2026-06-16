using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MockZStore.BuildingBlocks.Abstractions.Registrations;
using MockZStore.BuildingBlocks.Abstractions.Services;
using MockZStore.Modules.Inventory.Infrastructure.Extensions;
using MockZStore.Modules.Inventory.Infrastructure.Repositories;
using MockZStore.Modules.Inventory.Service;
using MockZStore.Modules.Inventory.Service.Repositories;
using MockZStore.Modules.Inventory.Service.Services;

namespace MockZStore.Modules.Inventory.Endpoints
{
    public class InventoryRegistration : IModuleRegistration
    {
        public void Configure(IApplicationBuilder app)
        {
            return;
        }

        public void MapEndpoints(IEndpointRouteBuilder endpoints)
        {
            var group = endpoints.MapGroup($"/api/v1/{Constants.ModuleName}");
            var categoryDef = new Endpoints.CategoryEndpointDefinition();
            var tagDef = new Endpoints.TagEndpointDefinition();
            var productDef = new Endpoints.ProductEndpointDefinition();

            categoryDef.MapEndpoints(group);
            tagDef.MapEndpoints(group);
            productDef.MapEndpoints(group);
        }

        public void RegisterServices(IServiceCollection services, IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection") ??
                throw new ArgumentNullException("Connection string 'IdentityDatabase' not found.");

            services.AddInventoryContext(connectionString);

            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<ITagRepository, TagRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddKeyedScoped<IExcelDataExtractor<string>, CategoryNamesExtractor>("categoryExtractor");
            services.AddKeyedScoped<IExcelDataExtractor<string>, TagNamesExtractor>("tagExtractor");
        }
    }
}
