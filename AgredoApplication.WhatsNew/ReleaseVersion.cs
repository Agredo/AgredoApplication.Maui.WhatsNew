namespace AgredoApplication.WhatsNew;

/// <summary>Compares versions by their numbers. As text, "0.10" would be older than "0.9".</summary>
internal static class ReleaseVersion
{
    /// <summary>Always with four parts, because Windows says "1.4.0.0" where the others say "1.4.0".</summary>
    public static Version? TryRead(string? text)
    {
        var numbers = (text ?? string.Empty).Split('-', '+')[0].Trim();
        return Version.TryParse(numbers.Contains('.') ? numbers : $"{numbers}.0", out var version)
            ? new Version(version.Major, version.Minor, Math.Max(version.Build, 0), Math.Max(version.Revision, 0))
            : null;
    }

    public static Version Read(string text) => TryRead(text) ?? throw new FormatException($"'{text}' is not a version such as 1.4.0.");
}
