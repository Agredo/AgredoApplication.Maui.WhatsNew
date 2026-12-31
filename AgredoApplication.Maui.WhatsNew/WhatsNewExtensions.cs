using AgredoApplication.WhatsNew;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace AgredoApplication.Maui.WhatsNew;

public static class WhatsNewExtensions
{
    /// <summary>
    /// Registers the dialog. Services that are registered before this call win, for example an
    /// <see cref="IWhatsNewStore"/> of your own.
    /// </summary>
    /// <param name="builder">The builder of the app.</param>
    /// <param name="notes">Where the notes come from, for example <see cref="ReleaseNotes.FromResource"/>.</param>
    /// <param name="configure">The look and the texts of the buttons.</param>
    public static MauiAppBuilder UseAgredoWhatsNew(this MauiAppBuilder builder, Func<ReleaseNotes> notes, Action<WhatsNewOptions>? configure = null)
    {
        var options = new WhatsNewOptions();
        configure?.Invoke(options);
        builder.Services.AddSingleton(options);
        builder.Services.TryAddSingleton<IWhatsNewStore>(_ => new PreferencesWhatsNewStore(Preferences.Default));
        builder.Services.TryAddSingleton<IWhatsNewService>(services =>
            new WhatsNewService(options.Version ?? AppInfo.Current.VersionString, notes, services.GetRequiredService<IWhatsNewStore>()));
        builder.Services.TryAddSingleton<IWhatsNewPresenter, WhatsNewPresenter>();
        return builder;
    }
}
