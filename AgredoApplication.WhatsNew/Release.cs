namespace AgredoApplication.WhatsNew;

public enum ChangeKind
{
    Feature,
    Improvement,
    Fix,
}

/// <summary>One thing that is different. <see cref="Title"/> is optional.</summary>
public sealed record Change(ChangeKind Kind, LocalText Text)
{
    public LocalText Title { get; init; } = LocalText.Empty;
}

/// <summary>A version of the app and what it brought.</summary>
/// <param name="Version">Such as "1.4.0". Missing parts count as 0, and anything after a "-" or "+" is ignored.</param>
/// <param name="Changes">Shown in this order within their kind.</param>
public sealed record Release(string Version, params IReadOnlyList<Change> Changes)
{
    public DateOnly? Date { get; init; }

    public LocalText Title { get; init; } = LocalText.Empty;
}
