using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.Pipelines;
using System.Collections;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace MockZStore.BuildingBlocks.Infrastructure.Cqrs;

public class DefaultDispatcher : IDispatcher
{
    private readonly IServiceProvider _provider;

    public DefaultDispatcher(IServiceProvider provider)
    {
        _provider = provider;
    }

    public async Task SendAsync<TCommand>(TCommand command, CancellationToken cancellationToken = default) where TCommand : ICommand
    {
        using var scope = _provider.CreateScope();
        var sp = scope.ServiceProvider;

        Task<Unit> Final() => ExecuteCommandHandlerAsync<TCommand>(command, cancellationToken, sp);

        await ExecuteWithPipelinesAsync<TCommand, Unit>(command, Final, cancellationToken, sp).ConfigureAwait(false);
    }

    public async Task<TResult> SendAsync<TCommand, TResult>(TCommand command, CancellationToken cancellationToken = default) where TCommand : ICommand<TResult>
    {
        using var scope = _provider.CreateScope();
        var sp = scope.ServiceProvider;

        Task<TResult> Final() => ExecuteCommandHandlerWithResultAsync<TCommand, TResult>(command, cancellationToken, sp);

        return await ExecuteWithPipelinesAsync<TCommand, TResult>(command, Final, cancellationToken, sp).ConfigureAwait(false);
    }

    public async Task<TResult> QueryAsync<TQuery, TResult>(TQuery query, CancellationToken cancellationToken = default) where TQuery : IQuery<TResult>
    {
        using var scope = _provider.CreateScope();
        var sp = scope.ServiceProvider;

        Task<TResult> Final() => ExecuteQueryHandlerAsync<TQuery, TResult>(query, cancellationToken, sp);

        return await ExecuteWithPipelinesAsync<TQuery, TResult>(query, Final, cancellationToken, sp).ConfigureAwait(false);
    }

    public Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default) where TEvent : class
    {
        // Basic in-process publish: resolve all handlers of type Action<TEvent> or INotificationHandler<TEvent> if present
        // For now this is a no-op placeholder; real publish should be implemented using Wolverine messaging when available.
        return Task.CompletedTask;
    }

    private async Task<TResult> ExecuteWithPipelinesAsync<TRequest, TResult>(TRequest request, Func<Task<TResult>> finalHandler, CancellationToken cancellationToken, IServiceProvider serviceProvider)
    {
        var pipelineType = typeof(IPipeline<,>).MakeGenericType(typeof(TRequest), typeof(TResult));
        var enumerableType = typeof(IEnumerable<>).MakeGenericType(pipelineType);
        var pipelinesObj = serviceProvider.GetService(enumerableType) as IEnumerable;

        Func<Task<TResult>> current = finalHandler;

        if (pipelinesObj != null)
        {
            var list = new List<object>();

            foreach (var p in pipelinesObj)
            {
                list.Add(p!);
            }

            list.Reverse();

            foreach (var p in list)
            {
                var method = p.GetType().GetMethod("HandleAsync", BindingFlags.Public | BindingFlags.Instance)!;
                var localP = p;
                var next = current;

                current = () => (Task<TResult>)method.Invoke(localP, new object[] { request!, next, cancellationToken })!;
            }
        }

        return await current().ConfigureAwait(false);
    }

    private Task<Unit> ExecuteCommandHandlerAsync<TCommand>(TCommand command, CancellationToken cancellationToken, IServiceProvider serviceProvider) where TCommand : ICommand
    {
        var handlerType = typeof(ICommandHandler<>).MakeGenericType(typeof(TCommand));
        var handler = serviceProvider.GetService(handlerType);

        if (handler is null)
        {
            throw new InvalidOperationException($"No handler registered for command type {typeof(TCommand).FullName}");
        }

        var method = handlerType.GetMethod("HandleAsync")!;
        var task = (Task?)method.Invoke(handler, new object[] { command, cancellationToken });

        if (task != null)
        {
            return task.ContinueWith(t => Unit.Value);
        }

        return Task.FromResult(Unit.Value);
    }

    private Task<TResult> ExecuteCommandHandlerWithResultAsync<TCommand, TResult>(TCommand command, CancellationToken cancellationToken, IServiceProvider serviceProvider) where TCommand : ICommand<TResult>
    {
        var handlerType = typeof(ICommandHandler<,>).MakeGenericType(typeof(TCommand), typeof(TResult));
        var handler = serviceProvider.GetService(handlerType);

        if (handler is null)
        {
            throw new InvalidOperationException($"No handler registered for command type {typeof(TCommand).FullName}");
        }

        var method = handlerType.GetMethod("HandleAsync")!;
        var task = (Task<TResult>)method.Invoke(handler, new object[] { command, cancellationToken })!;

        return task;
    }

    private Task<TResult> ExecuteQueryHandlerAsync<TQuery, TResult>(TQuery query, CancellationToken cancellationToken, IServiceProvider serviceProvider) where TQuery : IQuery<TResult>
    {
        var handlerType = typeof(IQueryHandler<,>).MakeGenericType(typeof(TQuery), typeof(TResult));
        var handler = serviceProvider.GetService(handlerType);

        if (handler is null)
        {
            throw new InvalidOperationException($"No handler registered for query type {typeof(TQuery).FullName}");
        }

        var method = handlerType.GetMethod("HandleAsync")!;
        var task = (Task<TResult>)method.Invoke(handler, new object[] { query, cancellationToken })!;

        return task;
    }
}
