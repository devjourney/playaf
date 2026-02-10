using NAudio.Wave;

namespace PlayAf;

public class AudioPlayer : IDisposable
{
    private WaveOutEvent? _outputDevice;
    private AudioFileReader? _reader;
    private readonly ManualResetEventSlim _playbackDone = new(false);

    public void Play(PlaybackOptions options)
    {
        _reader = new AudioFileReader(options.FilePath);
        _reader.Volume = options.Volume;

        if (options.Debug)
        {
            Console.Error.WriteLine($"File:       {options.FilePath}");
            Console.Error.WriteLine($"Format:     {_reader.WaveFormat}");
            Console.Error.WriteLine($"Duration:   {_reader.TotalTime:hh\\:mm\\:ss\\.fff}");
            Console.Error.WriteLine($"Volume:     {options.Volume}");
            Console.Error.WriteLine($"Rate:       {options.Rate}");
            Console.Error.WriteLine($"Quality:    {options.Quality}");
            if (options.TimeLimitSeconds.HasValue)
                Console.Error.WriteLine($"Time limit: {options.TimeLimitSeconds.Value}s");
        }

        ISampleProvider provider = _reader;

        if (Math.Abs(options.Rate - 1.0f) > 0.001f)
        {
            provider = new RateTransformProvider(provider, options.Rate, options.Quality);
        }

        _outputDevice = new WaveOutEvent();
        _outputDevice.PlaybackStopped += (_, _) => _playbackDone.Set();
        _outputDevice.Init(provider);

        Console.CancelKeyPress += OnCancelKeyPress;

        _outputDevice.Play();

        if (options.TimeLimitSeconds.HasValue)
        {
            var timeLimit = TimeSpan.FromSeconds(options.TimeLimitSeconds.Value);
            if (_playbackDone.Wait(timeLimit))
                return;
            _outputDevice.Stop();
        }
        else
        {
            _playbackDone.Wait();
        }
    }

    private void OnCancelKeyPress(object? sender, ConsoleCancelEventArgs e)
    {
        e.Cancel = true;
        _outputDevice?.Stop();
    }

    public void Dispose()
    {
        Console.CancelKeyPress -= OnCancelKeyPress;
        _outputDevice?.Dispose();
        _reader?.Dispose();
        _playbackDone.Dispose();
    }
}
