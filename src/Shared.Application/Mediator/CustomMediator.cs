using MediatR;

namespace Shared.Application.Mediator;

public class CustomMediator : MediatR.Mediator
{
    private readonly Dictionary<PublishStrategy, IMediator> _publishStrategies;
    private readonly Func<IEnumerable<NotificationHandlerExecutor>, INotification, CancellationToken, Task> _publish;

    private CustomMediator(
        IServiceProvider serviceProvider,
        INotificationPublisher publisher,
        Func<IEnumerable<NotificationHandlerExecutor>, INotification, CancellationToken, Task> publish) : base(serviceProvider, publisher)
    {
        _publishStrategies = default!;
        _publish = publish;
    }

    public CustomMediator(IServiceProvider serviceProvider, INotificationPublisher publisher) : base(serviceProvider, publisher)
    {
        _publishStrategies = new Dictionary<PublishStrategy, IMediator>
        {
            [PublishStrategy.Async] = new CustomMediator(serviceProvider, publisher, AsyncContinueOnException),
            [PublishStrategy.ParallelNoWait] = new CustomMediator(serviceProvider, publisher, ParallelNoWait),
            [PublishStrategy.ParallelWhenAll] = new CustomMediator(serviceProvider, publisher, ParallelWhenAll),
            [PublishStrategy.ParallelWhenAny] = new CustomMediator(serviceProvider, publisher, ParallelWhenAny),
            [PublishStrategy.SyncContinueOnException] = new CustomMediator(serviceProvider, publisher, SyncContinueOnException),
            [PublishStrategy.SyncStopOnException] = new CustomMediator(serviceProvider, publisher, SyncStopOnException)
        };
    }

    protected override Task PublishCore(IEnumerable<NotificationHandlerExecutor> handlerExecutors, INotification notification, CancellationToken cancellationToken)
    {
        return _publish(handlerExecutors, notification, cancellationToken);
    }

    public Task Publish<TNotification>(TNotification notification, PublishStrategy strategy, CancellationToken cancellationToken)
    {
        if (!_publishStrategies.TryGetValue(strategy, out var mediator))
        {
            throw new ArgumentException($"Unknown strategy: {strategy}");
        }

        return mediator.Publish(notification, cancellationToken);
    }

    private static Task ParallelWhenAll(IEnumerable<NotificationHandlerExecutor> handlers, INotification notification, CancellationToken cancellationToken)
    {
        var tasks = handlers
            .Select(handler => handler.HandlerCallback(notification, cancellationToken))
            .ToArray();

        return Task.WhenAll(tasks);
    }

    private static Task ParallelWhenAny<TNotification>(IEnumerable<NotificationHandlerExecutor> handlers, TNotification notification, CancellationToken cancellationToken) where TNotification : INotification
    {
        var tasks = handlers
            .Select(handler => handler.HandlerCallback(notification, cancellationToken))
            .ToArray();

        return Task.WhenAny(tasks);
    }

    private static Task ParallelNoWait<TNotification>(IEnumerable<NotificationHandlerExecutor> handlers, TNotification notification, CancellationToken cancellationToken) where TNotification : INotification
    {
        foreach (var handler in handlers)
        {
            Task.Run(() => handler.HandlerCallback(notification, cancellationToken), cancellationToken);
        }

        return Task.CompletedTask;
    }

    private static async Task AsyncContinueOnException<TNotification>(IEnumerable<NotificationHandlerExecutor> handlers, TNotification notification, CancellationToken cancellationToken) where TNotification : INotification
    {
        var tasks = new List<Task>();
        var exceptions = new List<Exception>();

        foreach (var handler in handlers)
        {
            try
            {
                tasks.Add(handler.HandlerCallback(notification, cancellationToken));
            }
            catch (Exception ex) when (ex is not (OutOfMemoryException or StackOverflowException))
            {
                exceptions.Add(ex);
            }
        }

        try
        {
            await Task.WhenAll(tasks).ConfigureAwait(false);
        }
        catch (AggregateException ex)
        {
            exceptions.AddRange(ex.Flatten().InnerExceptions);
        }
        catch (Exception ex) when (ex is not (OutOfMemoryException or StackOverflowException))
        {
            exceptions.Add(ex);
        }

        if (exceptions.Any())
        {
            throw new AggregateException(exceptions);
        }
    }

    private static async Task SyncStopOnException<TNotification>(IEnumerable<NotificationHandlerExecutor> handlers, TNotification notification, CancellationToken cancellationToken) where TNotification : INotification
    {
        foreach (var handler in handlers)
        {
            await handler.HandlerCallback(notification, cancellationToken).ConfigureAwait(false);
        }
    }

    private static async Task SyncContinueOnException<TNotification>(IEnumerable<NotificationHandlerExecutor> handlers, TNotification notification, CancellationToken cancellationToken) where TNotification : INotification
    {
        var exceptions = new List<Exception>();

        foreach (var handler in handlers)
        {
            try
            {
                await handler.HandlerCallback(notification, cancellationToken).ConfigureAwait(false);
            }
            catch (AggregateException ex)
            {
                exceptions.AddRange(ex.Flatten().InnerExceptions);
            }
            catch (Exception ex) when (ex is not (OutOfMemoryException or StackOverflowException))
            {
                exceptions.Add(ex);
            }
        }

        if (exceptions.Any())
        {
            throw new AggregateException(exceptions);
        }
    }
}