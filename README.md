# playaf

A Windows command-line audio player, modeled after the macOS [`afplay`](https://ss64.com/mac/afplay.html) utility.

Built with .NET 8 and [NAudio](https://github.com/naudio/NAudio).

## Usage

```
playaf [option...] audio_file
```

### Options

| Option | Description |
|--------|-------------|
| `-v VOLUME`, `--volume VOLUME` | Set playback volume (0 = silent, 1 = normal/default, up to 255) |
| `-t TIME`, `--time TIME` | Play for TIME seconds then stop |
| `-r RATE`, `--rate RATE` | Playback rate (0.4 = slow, 3.0 = fast, default 1.0) |
| `-q QUALITY`, `--rQuality QUALITY` | Quality for rate-scaled playback (0 = low, 1 = high, default 0) |
| `-d`, `--debug` | Enable debug output |
| `-h`, `--help` | Show help |

Press **Ctrl-C** to interrupt playback.

### Examples

```bash
# Play a file
playaf music.mp3

# Play at half volume
playaf -v 0.5 music.mp3

# Play the first 10 seconds
playaf -t 10 music.mp3

# Play at 1.5x speed
playaf -r 1.5 music.mp3

# Combine options
playaf -v 2 -r 0.8 -t 30 music.mp3
```

## Supported Formats

WAV, MP3, AIFF, WMA (via Windows Media Foundation)

## Building

Requires [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
# Build
dotnet build

# Run directly
dotnet run -- music.mp3

# Publish as a single self-contained executable
dotnet publish -c Release -r win-x64

# Output: bin\Release\net8.0\win-x64\publish\playaf.exe
```

## License

[Unlicense](LICENSE) — public domain
