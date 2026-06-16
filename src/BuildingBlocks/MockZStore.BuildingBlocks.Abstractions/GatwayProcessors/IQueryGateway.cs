namespace MockZStore.BuildingBlocks.Abstractions.GatwayProcessors;

/// <summary>
/// Gateway for executing queries that return a result.
/// </summary>
public interface IQueryGateway
{
    Task<TResult> QueryAsync<TQuery, TResult>(TQuery query, CancellationToken cancellationToken = default) where TQuery : MockZStore.BuildingBlocks.Abstractions.Cqrs.IQuery<TResult>;
}
