namespace AgredoApplication.Maui.WhatsNew;

/// <summary>Colours, fonts and shapes. Copy one of the presets with <c>with { … }</c> and change what you need.</summary>
public sealed record WhatsNewTheme
{
    public static WhatsNewTheme Light { get; } = new();

    public static WhatsNewTheme Dark { get; } = new()
    {
        Scrim = Color.FromArgb("#B3000000"),
        Surface = Color.FromArgb("#1E1E1E"),
        Stroke = Color.FromArgb("#3A3A3A"),
        Text = Color.FromArgb("#F5F5F5"),
        SecondaryText = Color.FromArgb("#B5B5B5"),
        Accent = Color.FromArgb("#8AB4FF"),
        OnAccent = Color.FromArgb("#0B1730"),
    };

    /// <summary>Lies over the page behind the dialog.</summary>
    public Color Scrim { get; init; } = Color.FromArgb("#80000000");

    public Color Surface { get; init; } = Colors.White;
    public Color Stroke { get; init; } = Color.FromArgb("#D5D9E0");
    public Color Text { get; init; } = Color.FromArgb("#15181E");
    public Color SecondaryText { get; init; } = Color.FromArgb("#5A6270");
    public Color Accent { get; init; } = Color.FromArgb("#2457D6");
    public Color OnAccent { get; init; } = Colors.White;

    /// <summary>Null uses the font of the system.</summary>
    public string? FontFamily { get; init; }

    /// <summary>For titles and the button. Null makes them bold instead.</summary>
    public string? TitleFontFamily { get; init; }

    public double TitleSize { get; init; } = 22;
    public double SubtitleSize { get; init; } = 17;
    public double TextSize { get; init; } = 15;
    public double SmallTextSize { get; init; } = 13;
    public int CornerRadius { get; init; } = 20;
    public int ButtonCornerRadius { get; init; } = 12;
    public Thickness Margin { get; init; } = new(20);
    public Thickness Padding { get; init; } = new(20);
    public double Spacing { get; init; } = 12;

    /// <summary>Keeps lines readable on tablets and computers.</summary>
    public double MaximumWidth { get; init; } = 480;
}
