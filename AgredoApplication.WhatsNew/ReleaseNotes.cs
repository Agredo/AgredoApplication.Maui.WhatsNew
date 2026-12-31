using System.Globalization;
using System.Reflection;
using System.Text.Json;

namespace AgredoApplication.WhatsNew;

/// <summary>The notes of all versions, newest first. Written in code or read from a JSON file.</summary>
public sealed class ReleaseNotes
{
    /// <exception cref="FormatException">A version is not one, or exists twice.</exception>
    public ReleaseNotes(params IEnumerable<Release> releases)
    {
        Releases = [.. releases.OrderByDescending(release => ReleaseVersion.Read(release.Version))];
        if (Releases.GroupBy(release => ReleaseVersion.Read(release.Version)).FirstOrDefault(group => group.Count() > 1) is { } twice)
        {
            throw new FormatException($"There are two releases with the version {twice.First().Version}.");
        }
    }

    public IReadOnlyList<Release> Releases { get; }

    /// <param name="assembly">The assembly with the file as an embedded resource.</param>
    /// <param name="name">The name of the resource, or its end if that is unique: "whats-new.json" finds "MyApp.whats-new.json".</param>
    /// <exception cref="FormatException">The content is not what the README describes.</exception>
    public static ReleaseNotes FromResource(Assembly assembly, string name)
    {
        var names = assembly.GetManifestResourceNames();
        var resource = names.FirstOrDefault(candidate => candidate == name)
            ?? names.SingleOrDefault(candidate => candidate.EndsWith($".{name}", StringComparison.Ordinal))
            ?? throw new ArgumentException($"{assembly.GetName().Name} has no embedded resource '{name}', only: {string.Join(", ", names)}", nameof(name));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(resource)!);
        return FromJson(reader.ReadToEnd());
    }

    /// <exception cref="FormatException">The content is not what the README describes.</exception>
    public static ReleaseNotes FromJson(string json)
    {
        try
        {
            using var document = JsonDocument.Parse(json, new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
            var root = document.RootElement;
            return new ReleaseNotes((root.ValueKind == JsonValueKind.Array ? root : root.GetProperty("releases")).EnumerateArray().Select(ReadRelease).ToList());
        }
        catch (Exception exception) when (exception is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new FormatException($"The release notes cannot be read: {exception.Message}", exception);
        }
    }

    // By hand, because a serializer would need reflection, which trimmed apps do not have.
    private static Release ReadRelease(JsonElement release)
    {
        var version = Required(release, "version");
        try
        {
            return new Release(version, [.. release.GetProperty("changes").EnumerateArray().Select(ReadChange)])
            {
                Date = release.TryGetProperty("date", out var date) ? DateOnly.ParseExact(date.GetString()!, "yyyy-MM-dd", CultureInfo.InvariantCulture) : null,
                Title = ReadText(release, "title"),
            };
        }
        catch (Exception exception) when (exception is FormatException or KeyNotFoundException or InvalidOperationException)
        {
            throw new FormatException($"The notes of version {version} cannot be read: {exception.Message}", exception);
        }
    }

    private static Change ReadChange(JsonElement change)
    {
        var kind = Required(change, "kind");
        if (!Enum.TryParse<ChangeKind>(kind, ignoreCase: true, out var value) || !Enum.IsDefined(value))
        {
            throw new FormatException($"The kind '{kind}' does not exist, only feature, improvement and fix.");
        }

        var text = ReadText(change, "text");
        return text.IsEmpty ? throw new FormatException("A change has no text.") : new Change(value, text)
        {
            Title = ReadText(change, "title"),
            Platforms = change.TryGetProperty("platforms", out var platforms) ? [.. platforms.EnumerateArray().Select(platform => platform.GetString()!)] : [],
        };
    }

    /// <summary>Either one text for all languages or one for each.</summary>
    private static LocalText ReadText(JsonElement parent, string name)
    {
        if (!parent.TryGetProperty(name, out var text))
        {
            return LocalText.Empty;
        }

        return text.ValueKind == JsonValueKind.String
            ? text.GetString()!
            : new LocalText(text.EnumerateObject().ToDictionary(language => language.Name, language => language.Value.GetString()!, StringComparer.OrdinalIgnoreCase));
    }

    private static string Required(JsonElement parent, string name) =>
        parent.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String && value.GetString() is { Length: > 0 } text
            ? text
            : throw new FormatException($"'{name}' is missing.");
}
