namespace MockZStore.BuildingBlocks.Abstractions.GatwayProcessors;

/// <summary>
/// Gateway for sending commands that return a result (request/response).
/// </summary>
public interface IRequestGateway
{
    Task<TResult> SendAsync<TCommand, TResult>(TCommand command, CancellationToken cancellationToken = default) where TCommand : MockZStore.BuildingBlocks.Abstractions.Cqrs.ICommand<TResult>;
}
