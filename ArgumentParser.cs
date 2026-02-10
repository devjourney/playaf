namespace PlayAf;

public static class ArgumentParser
{
    public static PlaybackOptions Parse(string[] args)
    {
        var options = new PlaybackOptions();
        int i = 0;

        while (i < args.Length)
        {
            var arg = args[i];

            switch (arg)
            {
                case "-h":
                case "--help":
                    options.ShowHelp = true;
                    i++;
                    break;

                case "-d":
                case "--debug":
                    options.Debug = true;
                    i++;
                    break;

                case "-v":
                case "--volume":
                    if (i + 1 >= args.Length)
                        throw new ArgumentException("Missing value for volume");
                    if (!float.TryParse(args[i + 1], out var volume))
                        throw new ArgumentException($"Invalid volume value: {args[i + 1]}");
                    options.Volume = volume;
                    i += 2;
                    break;

                case "-t":
                case "--time":
                    if (i + 1 >= args.Length)
                        throw new ArgumentException("Missing value for time");
                    if (!double.TryParse(args[i + 1], out var time) || time <= 0)
                        throw new ArgumentException($"Invalid time value: {args[i + 1]}");
                    options.TimeLimitSeconds = time;
                    i += 2;
                    break;

                case "-r":
                case "--rate":
                    if (i + 1 >= args.Length)
                        throw new ArgumentException("Missing value for rate");
                    if (!float.TryParse(args[i + 1], out var rate))
                        throw new ArgumentException($"Invalid rate value: {args[i + 1]}");
                    options.Rate = rate;
                    i += 2;
                    break;

                case "-q":
                case "--rQuality":
                    if (i + 1 >= args.Length)
                        throw new ArgumentException("Missing value for quality");
                    if (!int.TryParse(args[i + 1], out var quality) || quality < 0 || quality > 1)
                        throw new ArgumentException($"Invalid quality value: {args[i + 1]} (must be 0 or 1)");
                    options.Quality = quality;
                    i += 2;
                    break;

                default:
                    if (arg.StartsWith('-'))
                        throw new ArgumentException($"Unknown option: {arg}");
                    if (options.FilePath != null)
                        throw new ArgumentException($"Unexpected argument: {arg}");
                    options.FilePath = arg;
                    i++;
                    break;
            }
        }

        return options;
    }
}
