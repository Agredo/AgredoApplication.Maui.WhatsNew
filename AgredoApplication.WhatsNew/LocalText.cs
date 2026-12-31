using System.Globalization;

namespace AgredoApplication.WhatsNew;

/// <summary>
/// A text in one or more languages. It is chosen when it is shown, so a change of the language is picked up.
/// </summary>
public sealed class LocalText
{
    private const string Fallback = "en";

    private readonly Func<string> read;

    /// <summary>For texts from resources.</summary>
    public LocalText(Func<string> read) => this.read = read;

    /// <param name="languages">
    /// A text for each language, such as "de" or "pt-BR". Without one for the language of the app, English is used, or
    /// else the first one.
    /// </param>
    public LocalText(IReadOnlyDictionary<string, string> languages) => read = () => Pick(languages);

    public static LocalText Empty { get; } = new(() => string.Empty);

    public string Value => read();

    public bool IsEmpty => string.IsNullOrWhiteSpace(Value);

    public static implicit operator LocalText(string text) => new(() => text);

    public override string ToString() => Value;

    private static string Pick(IReadOnlyDictionary<string, string> languages)
    {
        for (var culture = CultureInfo.CurrentUICulture; culture.Name.Length > 0; culture = culture.Parent)
        {
            if (languages.TryGetValue(culture.Name, out var text))
            {
                return text;
            }
        }

        return languages.GetValueOrDefault(Fallback) ?? languages.Values.FirstOrDefault() ?? string.Empty;
    }
}
