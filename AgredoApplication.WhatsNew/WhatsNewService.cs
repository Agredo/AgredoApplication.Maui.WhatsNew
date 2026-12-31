namespace AgredoApplication.WhatsNew;

/// <summary>Knows which notes the user has not seen yet.</summary>
public interface IWhatsNewService
{
    /// <summary>
    /// The notes of all versions since the last one the user has seen, newest first, or none. If nothing was ever saved,
    /// only those of the running version.
    /// </summary>
    Task<IReadOnlyList<Release>> GetUnseenAsync();

    /// <summary>The notes of the running version and everything before it, newest first, without changes of other platforms.</summary>
    IReadOnlyList<Release> GetAll();

    /// <summary>
    /// Call it for people who have just installed the app, for example after the onboarding. For them everything is new,
    /// so they need no notes.
    /// </summary>
    Task MarkAsSeenAsync();
}

/// <param name="version">The version of the running app.</param>
/// <param name="notes">Only called when the notes are needed, which most starts of an app do not.</param>
/// <param name="store">Remembers what was seen.</param>
public sealed class WhatsNewService(string version, Func<ReleaseNotes> notes, IWhatsNewStore store) : IWhatsNewService
{
    private readonly Version current = ReleaseVersion.Read(version);
    private readonly Lazy<ReleaseNotes> notes = new(notes);

    public async Task<IReadOnlyList<Release>> GetUnseenAsync()
    {
        var seen = ReleaseVersion.TryRead(await store.LoadAsync());
        if (seen >= current)
        {
            return [];
        }

        return [.. GetAll().Where(release => ReleaseVersion.Read(release.Version) is var other && (seen is null ? other == current : other > seen))];
    }

    // The file may already have notes for the next version.
    public IReadOnlyList<Release> GetAll() =>
    [
        .. notes.Value.Releases
            .SkipWhile(release => ReleaseVersion.Read(release.Version) > current)
            .Select(release => release with { Changes = [.. release.Changes.Where(change => change.IsHere)] })
            .Where(release => release.Changes.Count > 0),
    ];

    public Task MarkAsSeenAsync() => store.SaveAsync(version);
}

/// <summary>Shows the notes. View models use this; the MAUI package brings the implementation.</summary>
public interface IWhatsNewPresenter
{
    /// <summary>For the start of the app: shows what the user has not seen yet, once.</summary>
    /// <returns>Whether there was something. The task ends when the dialog is closed.</returns>
    Task<bool> ShowIfNewAsync();

    /// <summary>For a button: shows the notes of this version and the ones before.</summary>
    Task ShowAsync();
}
