using MockZStore.BuildingBlocks.Abstractions.GatwayProcessors;

namespace MockZStore.BuildingBlocks.Infrastructure.GatwayProcessors;

public class DefaultGatewayProcessor : IGatewayProcessor
{
    private readonly IServiceProvider _provider;

    public DefaultGatewayProcessor(IServiceProvider provider)
    {
        _provider = provider;
    }

    public Task<TResult> ProcessAsync<TRequest, TResult>(TRequest request, CancellationToken cancellationToken = default)
    {
        // Basic placeholder implementation: for now just throw because concrete processors are module-specific.
        throw new NotImplementedException("Gateway processor must be implemented per module or replaced with a real implementation that routes requests to module services.");
    }
}
