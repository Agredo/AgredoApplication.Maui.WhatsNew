using AgredoApplication.WhatsNew;

namespace AgredoApplication.Maui.WhatsNew;

/// <summary>Keeps the version in the preferences of the app.</summary>
public sealed class PreferencesWhatsNewStore(IPreferences preferences) : IWhatsNewStore
{
    private const string Key = "AgredoApplication.WhatsNew.Version";

    public Task<string?> LoadAsync() => Task.FromResult(preferences.Get<string?>(Key, null));

    public Task SaveAsync(string version)
    {
        preferences.Set(Key, version);
        return Task.CompletedTask;
    }
}
