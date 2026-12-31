using AgredoApplication.WhatsNew;

namespace WhatsNew.Sample;

public sealed class MainPage : ContentPage
{
    private readonly IWhatsNewPresenter presenter;
    private readonly Label result = new() { HorizontalOptions = LayoutOptions.Center };

    public MainPage(IWhatsNewPresenter presenter, IWhatsNewService service, IWhatsNewStore store)
    {
        this.presenter = presenter;
        Title = "What’s new";
        Content = new VerticalStackLayout
        {
            Padding = 24,
            Spacing = 12,
            MaximumWidthRequest = 480,
            Children =
            {
                CreateButton("Update from 1.1.0", () => StartAfterAsync(() => store.SaveAsync("1.1.0"))),
                CreateButton("Update from 0.9.0", () => StartAfterAsync(() => store.SaveAsync("0.9.0"))),
                CreateButton("New user", () => StartAfterAsync(service.MarkAsSeenAsync)),
                CreateButton("All notes", presenter.ShowAsync),
                result,
            },
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await StartAsync();
    }

    private static Button CreateButton(string text, Func<Task> action)
    {
        var button = new Button { Text = text };
        button.Clicked += async (_, _) => await action();
        return button;
    }

    private async Task StartAfterAsync(Func<Task> prepare)
    {
        await prepare();
        await StartAsync();
    }

    private async Task StartAsync() => result.Text = await presenter.ShowIfNewAsync() ? "There was something new." : "Nothing new.";
}
