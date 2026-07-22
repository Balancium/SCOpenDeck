using NAudio.Wave;

namespace SCStreamDeck.Services.Audio;

internal sealed class AudioReaderAdapter(
    ISampleProvider source,
    IDisposable? disposeTarget = null)
    : ISampleProvider,
      IDisposable
{
    private readonly IDisposable? _disposeTarget =
        disposeTarget ?? source as IDisposable;

    private bool _disposed;

    public WaveFormat WaveFormat => source.WaveFormat;

    public int Read(Span<float> buffer)
    {
        if (_disposed)
        {
            return 0;
        }

        int samplesRead = source.Read(buffer);

        if (samplesRead == 0)
        {
            Dispose();
        }

        return samplesRead;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposeTarget?.Dispose();
        _disposed = true;
    }
}
