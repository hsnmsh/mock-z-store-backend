using Microsoft.Extensions.Logging;
using MockZStore.BuildingBlocks.Abstractions.Cqrs;
using MockZStore.BuildingBlocks.Abstractions.GatwayProcessors;

namespace MockZStore.BuildingBlocks.Infrastructure.GatwayProcessors;

/// <summary>
/// Default gateway processor that implements specialized gateway interfaces and the general IGatewayProcessor.
/// It delegates to the IDispatcher to execute commands and queries and lets the dispatcher's pipelines run.
/// </summary>
public class GatewayProcessor : IGatewayProcessor, ICommandGateway, IRequestGateway, IQueryGateway
{
    private readonly IDispatcher _dispatcher;
    private readonly ILogger<GatewayProcessor> _logger;

    public GatewayProcessor(IDispatcher dispatcher, ILogger<GatewayProcessor> logger)
    {
        _dispatcher = dispatcher;
        _logger = logger;
    }

    public Task SendAsync<TCommand>(TCommand command, CancellationToken cancellationToken = default) where TCommand : MockZStore.BuildingBlocks.Abstractions.Cqrs.ICommand
    {
        _logger.LogDebug("Dispatching command {CommandType}", typeof(TCommand).FullName);

        return _dispatcher.SendAsync(command, cancellationToken);
    }

    public Task<TResult> SendAsync<TCommand, TResult>(TCommand command, CancellationToken cancellationToken = default) where TCommand : MockZStore.BuildingBlocks.Abstractions.Cqrs.ICommand<TResult>
    {
        _logger.LogDebug("Dispatching request command {CommandType} expecting {ResultType}", typeof(TCommand).FullName, typeof(TResult).FullName);
        return _dispatcher.SendAsync<TCommand, TResult>(command, cancellationToken);
    }

    public Task<TResult> QueryAsync<TQuery, TResult>(TQuery query, CancellationToken cancellationToken = default) where TQuery : MockZStore.BuildingBlocks.Abstractions.Cqrs.IQuery<TResult>
    {
        _logger.LogDebug("Dispatching query {QueryType}", typeof(TQuery).FullName);
        return _dispatcher.QueryAsync<TQuery, TResult>(query, cancellationToken);
    }

    public Task<TResult> ProcessAsync<TRequest, TResult>(TRequest request, CancellationToken cancellationToken = default)
    {
        // Use the runtime request type (actual derived type) for dispatching
        var runtimeReqType = request?.GetType() ?? typeof(TRequest);

        // Query: IQuery<TResult>
        if (typeof(IQuery<TResult>).IsAssignableFrom(runtimeReqType))
        {
            return InvokeDispatcherQueryAsync<TResult>(runtimeReqType, request!, cancellationToken);
        }

        // Command with result: ICommand<TResult>
        if (typeof(ICommand<TResult>).IsAssignableFrom(runtimeReqType))
        {
            return InvokeDispatcherSendWithResultAsync<TResult>(runtimeReqType, request!, cancellationToken);
        }

        // Command without result but expecting Unit
        if (typeof(ICommand).IsAssignableFrom(runtimeReqType)
            && typeof(TResult) == typeof(Unit))
        {
            return InvokeDispatcherSendWithoutResultAsync<TResult>(runtimeReqType, request!, cancellationToken);
        }

        throw new InvalidOperationException($"Unsupported request type {runtimeReqType.FullName} for gateway processing");
    }

    private Task<TResult> InvokeDispatcherQueryAsync<TResult>(Type requestType, object request, CancellationToken cancellationToken)
    {
        var method = typeof(IDispatcher).GetMethods()
        .FirstOrDefault
        (
            m => m.Name == nameof(IDispatcher.QueryAsync) &&
            m.IsGenericMethodDefinition && 
            m.GetGenericArguments().Length == 2
        );

        if (method is null)
        {
            throw new InvalidOperationException("Dispatcher does not expose QueryAsync generic method");
        }

        var generic = method.MakeGenericMethod(requestType, typeof(TResult));
        var invokeResult = generic.Invoke(_dispatcher, new object[] { request, cancellationToken });

        if (invokeResult is Task<TResult> taskT)
        {
            return taskT;
        }

        if (invokeResult != null)
        {
            var asTask = invokeResult.GetType().GetMethod("AsTask", Type.EmptyTypes);

            if (asTask != null)
            {
                var t = asTask.Invoke(invokeResult, null);

                return (Task<TResult>)t!;
            }
        }

        throw new InvalidOperationException("Unsupported return type from dispatcher QueryAsync");
    }

    private Task<TResult> InvokeDispatcherSendWithResultAsync<TResult>(Type commandType, object command, CancellationToken cancellationToken)
    {
        var method = typeof(IDispatcher).GetMethods()
            .FirstOrDefault
            (
                m => m.Name == nameof(IDispatcher.SendAsync) &&
                m.IsGenericMethodDefinition && 
                m.GetGenericArguments().Length == 2
            );

        if (method is null)
        {
            throw new InvalidOperationException("Dispatcher does not expose SendAsync<TCommand, TResult> generic method");
        }

        var generic = method.MakeGenericMethod(commandType, typeof(TResult));
        var invokeResult = generic.Invoke(_dispatcher, new object[] { command, cancellationToken });

        if (invokeResult is Task<TResult> taskT)
        {
            return taskT;
        }

        if (invokeResult != null)
        {
            var asTask = invokeResult.GetType().GetMethod("AsTask", Type.EmptyTypes);

            if (asTask != null)
            {
                var t = asTask.Invoke(invokeResult, null);

                return (Task<TResult>)t!;
            }
        }

        throw new InvalidOperationException("Unsupported return type from dispatcher SendAsync<TCommand, TResult>");
    }

    private Task<TResult> InvokeDispatcherSendWithoutResultAsync<TResult>(Type commandType, object command, CancellationToken cancellationToken)
    {
        var method = typeof(IDispatcher).GetMethods()
        .FirstOrDefault
        (
            m => m.Name == nameof(IDispatcher.SendAsync) && 
            m.IsGenericMethodDefinition && 
            m.GetGenericArguments().Length == 1
        );

        if (method is null)
        {
            throw new InvalidOperationException("Dispatcher does not expose SendAsync<TCommand> generic method");
        }

        var generic = method.MakeGenericMethod(commandType);
        var invokeResult = generic.Invoke(_dispatcher, new object[] { command, cancellationToken });

        // invokeResult expected to be Task or ValueTask
        if (invokeResult is Task t)
        {
            var tcs = new TaskCompletionSource<TResult>();

            t.ContinueWith(task =>
            {
                if (task.IsFaulted && task.Exception != null)
                {
                    tcs.SetException(task.Exception.InnerExceptions);
                }
                else if (task.IsCanceled)
                {
                    tcs.SetCanceled();
                }
                else
                {
                    tcs.SetResult((TResult)(object)Unit.Value);
                }

            }, TaskScheduler.Default);

            return tcs.Task;
        }

        if (invokeResult != null)
        {
            var asTask = invokeResult.GetType().GetMethod("AsTask", Type.EmptyTypes);

            if (asTask != null)
            {
                var taskObj = (Task)asTask.Invoke(invokeResult, null)!;
                var tcs = new TaskCompletionSource<TResult>();

                taskObj.ContinueWith(task =>
                {
                    if (task.IsFaulted && task.Exception != null)
                    {
                        tcs.SetException(task.Exception.InnerExceptions);
                    }
                    else if (task.IsCanceled)
                    {
                        tcs.SetCanceled();
                    }
                    else
                    {
                        tcs.SetResult((TResult)(object)Unit.Value);
                    }

                }, TaskScheduler.Default);

                return tcs.Task;
            }
        }

        throw new InvalidOperationException("Unsupported return type from dispatcher SendAsync<TCommand>");
    }
}
