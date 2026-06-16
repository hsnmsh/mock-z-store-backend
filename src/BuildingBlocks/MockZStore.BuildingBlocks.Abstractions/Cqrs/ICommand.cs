namespace MockZStore.BuildingBlocks.Abstractions.Cqrs;

// Marker interface for commands that do not return a result
public interface ICommand { }

// Marker interface for commands that return a result of type TResult
public interface ICommand<TResult> { }
