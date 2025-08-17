namespace Shared.Application.Interfaces;

public interface IBackgroundQueueService<T>
{
    Task EnqueueAsync(T data, CancellationToken cancellationToken = default);
    ValueTask<bool> WaitToReadAsync(CancellationToken cancellationToken = default);
    ValueTask<T> ReadAsync(CancellationToken cancellationToken = default);
}
