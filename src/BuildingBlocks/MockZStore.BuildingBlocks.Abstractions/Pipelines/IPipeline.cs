namespace MockZStore.BuildingBlocks.Abstractions.Pipelines;

public interface IPipeline<TRequest, TResult>
{
    Task<TResult> HandleAsync(TRequest request, Func<Task<TResult>> next, CancellationToken cancellationToken = default);
}
