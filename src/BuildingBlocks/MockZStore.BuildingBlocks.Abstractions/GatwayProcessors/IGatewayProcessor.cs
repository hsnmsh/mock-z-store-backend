namespace MockZStore.BuildingBlocks.Abstractions.GatwayProcessors;

using System.Threading;
using System.Threading.Tasks;

public interface IGatewayProcessor
{
    Task<TResult> ProcessAsync<TRequest, TResult>(TRequest request, CancellationToken cancellationToken = default);
}

