namespace PlayAf;

public class PlaybackOptions
{
    public string? FilePath { get; set; }
    public float Volume { get; set; } = 1.0f;
    public float Rate { get; set; } = 1.0f;
    public double? TimeLimitSeconds { get; set; }
    public int Quality { get; set; } = 0;
    public bool Debug { get; set; }
    public bool ShowHelp { get; set; }
}
