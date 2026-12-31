using AgredoApplication.WhatsNew;

namespace AgredoApplication.Maui.WhatsNew;

/// <summary>Shows the notes in a dialog above everything else.</summary>
public sealed class WhatsNewPresenter(IWhatsNewService service, WhatsNewOptions options) : IWhatsNewPresenter
{
    private Task? running;

    public async Task<bool> ShowIfNewAsync()
    {
        if (running is { IsCompleted: false } || await service.GetUnseenAsync() is not { Count: > 0 } releases)
        {
            return false;
        }

        await OpenAsync(releases, service.MarkAsSeenAsync);
        return true;
    }

    public Task ShowAsync() => service.GetAll() is { Count: > 0 } releases ? OpenAsync(releases, () => Task.CompletedTask) : Task.CompletedTask;

    /// <summary>A second call while the dialog is open waits for that one.</summary>
    private Task OpenAsync(IReadOnlyList<Release> releases, Func<Task> shown) =>
        running is { IsCompleted: false } ? running : running = RunAsync(releases, shown);

    private async Task RunAsync(IReadOnlyList<Release> releases, Func<Task> shown)
    {
        var below = Application.Current?.Windows.FirstOrDefault()?.Page
            ?? throw new InvalidOperationException("The app needs a window before the notes can be shown.");
        await WaitUntilLoadedAsync(below);
        var page = new WhatsNewPage([.. releases.Take(options.MaximumReleases)], options.CurrentTheme, options.Labels);
        await below.Navigation.PushModalAsync(page, animated: false);

        // Not before, so notes that never made it to the screen come again.
        await shown();
        await page.Closed;
        await below.Navigation.PopModalAsync(animated: false);
    }

    /// <summary>Right after the start of the app the first page may not be on the screen yet.</summary>
    private static async Task WaitUntilLoadedAsync(Page page)
    {
        if (page.IsLoaded)
        {
            return;
        }

        var loaded = new TaskCompletionSource();
        void OnLoaded(object? sender, EventArgs e) => loaded.TrySetResult();
        page.Loaded += OnLoaded;
        await loaded.Task;
        page.Loaded -= OnLoaded;
    }
}
