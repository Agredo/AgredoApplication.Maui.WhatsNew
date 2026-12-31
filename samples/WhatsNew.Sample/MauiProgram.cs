using AgredoApplication.Maui.WhatsNew;
using AgredoApplication.WhatsNew;

namespace WhatsNew.Sample;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>().UseAgredoWhatsNew(() => ReleaseNotes.FromResource(typeof(App).Assembly, "whats-new.json"));
        builder.Services.AddSingleton<MainPage>();
        return builder.Build();
    }
}
