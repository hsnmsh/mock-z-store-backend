using Microsoft.Extensions.DependencyInjection;
using MockZStore.BuildingBlocks.Abstractions.Pipelines;
using MockZStore.BuildingBlocks.Infrastructure.Pipelines;

namespace MockZStore.BuildingBlocks.Infrastructure.Extensions;

public static class PipelineExtensions
{
    public static IServiceCollection AddPipelines(this IServiceCollection services)
    {
        // Register validation pipeline as an open generic pipeline
        services.AddTransient(typeof(IPipeline<,>), typeof(ValidationPipeline<,>));

        return services;
    }
}
