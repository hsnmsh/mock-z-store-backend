using Microsoft.Extensions.DependencyInjection;
using MockZStore.BuildingBlocks.Abstractions.Notifications;
using MockZStore.BuildingBlocks.Notifications.TemplateRenders;

namespace MockZStore.BuildingBlocks.Notifications.Extensions
{
    public static class RenderExtension
    {
        public static IServiceCollection AddTemplateRenderer(this IServiceCollection services) 
        {
            services.AddScoped<ITemplateRenderer, HtmlTemplateRenderer>();

            return services;
        }
    }
}
