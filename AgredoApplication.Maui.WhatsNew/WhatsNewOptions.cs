using System.Globalization;
using AgredoApplication.WhatsNew;

namespace AgredoApplication.Maui.WhatsNew;

/// <summary>Set in <c>UseAgredoWhatsNew</c>.</summary>
public sealed class WhatsNewOptions
{
    /// <summary>The version of the app. Null takes the one that is installed.</summary>
    public string? Version { get; set; }

    /// <summary>Older notes are left out, so the dialog does not grow forever.</summary>
    public int MaximumReleases { get; set; } = 10;

    public WhatsNewTheme Theme { get; set; } = WhatsNewTheme.Light;

    /// <summary>Used while the app is dark. Set it to null to always use <see cref="Theme"/>.</summary>
    public WhatsNewTheme? DarkTheme { get; set; } = WhatsNewTheme.Dark;

    public WhatsNewLabels Labels { get; } = new();

    internal WhatsNewTheme CurrentTheme =>
        DarkTheme is { } dark && Application.Current?.RequestedTheme == AppTheme.Dark ? dark : Theme;
}

/// <summary>
/// The texts of the dialog itself. German and English are built in and follow the language of the app. Set the
/// functions to use your own resources.
/// </summary>
public sealed class WhatsNewLabels
{
    public Func<string> Title { get; set; } = () => Pick("Was ist neu?", "What’s new?");
    public Func<string> Close { get; set; } = () => Pick("Alles klar", "Got it");

    /// <summary>The line above the notes of a version.</summary>
    public Func<Release, string> Version { get; set; } = release =>
        release.Date is { } date ? $"Version {release.Version} · {date.ToString("d", CultureInfo.CurrentUICulture)}" : $"Version {release.Version}";

    public Func<ChangeKind, string> Kind { get; set; } = kind => kind switch
    {
        ChangeKind.Feature => Pick("Neu", "New"),
        ChangeKind.Improvement => Pick("Verbessert", "Improved"),
        _ => Pick("Behoben", "Fixed"),
    };

    private static string Pick(string german, string english) =>
        CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "de" ? german : english;
}
