namespace AgredoApplication.WhatsNew;

/// <summary>Remembers the version whose notes the user has seen. Replace it to keep that in a database or an account.</summary>
public interface IWhatsNewStore
{
    /// <returns>Null if nothing was ever saved.</returns>
    Task<string?> LoadAsync();

    Task SaveAsync(string version);
}

public sealed class MemoryWhatsNewStore : IWhatsNewStore
{
    private string? version;

    public Task<string?> LoadAsync() => Task.FromResult(version);

    public Task SaveAsync(string version)
    {
        this.version = version;
        return Task.CompletedTask;
    }
}
