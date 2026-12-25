using System.Threading.Channels;

namespace PhotoMap.Api.Services.Services;

/// <summary>
/// Tells the generation of the albums that photos or videos were saved, deleted or given a location. Signals given
/// while it is busy come down to one, which is enough: each round generates the albums of every user from all of
/// their photos and videos together.
/// </summary>
public class AlbumsSignal
{
    private readonly Channel<bool> _channel = Channel.CreateBounded<bool>(
        new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropWrite });

    public void Notify()
    {
        _channel.Writer.TryWrite(true);
    }

    /// <summary>
    /// Waits for photos or videos to be saved, deleted or located, returns right away if they were since the last
    /// wait.
    /// </summary>
    public async Task WaitAsync(CancellationToken cancellationToken)
    {
        await _channel.Reader.ReadAsync(cancellationToken);
    }
}
