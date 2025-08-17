using Shared.Application.Interfaces;
using System.Threading.Channels;

namespace Shared.Infrastructure.Services;

public class BackgroundQueueService<T> : IBackgroundQueueService<T>
{
    private readonly Channel<T> _channel;

    public BackgroundQueueService(Channel<T> channel)
    {
        _channel = channel;
    }

    public ChannelReader<T> Reader
        => _channel.Reader;

    public async Task EnqueueAsync(T data, CancellationToken cancellationToken = default)
        => await _channel.Writer.WriteAsync(data, cancellationToken);

    public ValueTask<bool> WaitToReadAsync(CancellationToken cancellationToken = default)
        => _channel.Reader.WaitToReadAsync(cancellationToken);

    public ValueTask<T> ReadAsync(CancellationToken cancellationToken = default)
        => _channel.Reader.ReadAsync(cancellationToken);
}
