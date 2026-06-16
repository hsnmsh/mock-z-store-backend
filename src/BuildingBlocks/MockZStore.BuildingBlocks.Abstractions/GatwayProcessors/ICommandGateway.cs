namespace MockZStore.BuildingBlocks.Abstractions.GatwayProcessors;

/// <summary>
/// Gateway for sending commands that do not return a result.
/// </summary>
public interface ICommandGateway
{
    Task SendAsync<TCommand>(TCommand command, CancellationToken cancellationToken = default) where TCommand : MockZStore.BuildingBlocks.Abstractions.Cqrs.ICommand;
}
