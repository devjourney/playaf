using PlayAf;

return Run(args);

static int Run(string[] args)
{
    PlaybackOptions options;
    try
    {
        options = ArgumentParser.Parse(args);
    }
    catch (ArgumentException ex)
    {
        Console.Error.WriteLine($"Error: {ex.Message}");
        PrintUsage();
        return 1;
    }

    if (options.ShowHelp)
    {
        PrintUsage();
        return 0;
    }

    if (options.FilePath == null)
    {
        Console.Error.WriteLine("Error: no audio file specified");
        PrintUsage();
        return 1;
    }

    if (!File.Exists(options.FilePath))
    {
        Console.Error.WriteLine($"Error: file not found: {options.FilePath}");
        return 1;
    }

    try
    {
        using var player = new AudioPlayer();
        player.Play(options);
        return 0;
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"Error: {ex.Message}");
        return 1;
    }
}

static void PrintUsage()
{
    Console.Error.WriteLine("""
    Usage: playaf [option...] audio_file

    Options:
      -v VOLUME, --volume VOLUME
            Set the volume for playback (0 = silent, 1 = normal/default, up to 255)
      -h, --help
            Show this help
      -t TIME, --time TIME
            Play for TIME seconds then stop
      -r RATE, --rate RATE
            Playback rate (0.4 = slow, 3.0 = fast, default 1.0)
      -q QUALITY, --rQuality QUALITY
            Quality for rate-scaled playback (0 = low, 1 = high, default 0)
      -d, --debug
            Enable debug output

    Supported formats: WAV, MP3, AIFF, WMA
    """);
}
