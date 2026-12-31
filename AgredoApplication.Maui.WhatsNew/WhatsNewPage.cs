using AgredoApplication.WhatsNew;
using Microsoft.Maui.Controls.PlatformConfiguration;
using Microsoft.Maui.Controls.Shapes;
using AppleModalStyle = Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific.UIModalPresentationStyle;
using ApplePage = Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific.Page;

namespace AgredoApplication.Maui.WhatsNew;

/// <summary>A card in front of the page below, which stays visible.</summary>
internal sealed class WhatsNewPage : ContentPage
{
    private const uint FadeMilliseconds = 160;

    private readonly TaskCompletionSource closed = new();
    private readonly WhatsNewTheme theme;
    private readonly WhatsNewLabels labels;

    public WhatsNewPage(IReadOnlyList<Release> releases, WhatsNewTheme theme, WhatsNewLabels labels)
    {
        this.theme = theme;
        this.labels = labels;
        BackgroundColor = theme.Scrim;
        Shell.SetNavBarIsVisible(this, false);
        NavigationPage.SetHasNavigationBar(this, false);

        // Otherwise the iPhone takes the page below away, and the scrim lies on black.
        ApplePage.SetModalPresentationStyle(On<iOS>(), AppleModalStyle.OverFullScreen);

        var notes = new VerticalStackLayout { Spacing = theme.Spacing * 2 };
        foreach (var release in releases)
        {
            notes.Add(CreateRelease(release));
        }

        var title = CreateTitle(labels.Title(), theme.TitleSize);
        SemanticProperties.SetHeadingLevel(title, SemanticHeadingLevel.Level1);
        var close = new Button
        {
            Text = labels.Close(),
            BackgroundColor = theme.Accent,
            TextColor = theme.OnAccent,
            FontFamily = theme.TitleFontFamily ?? theme.FontFamily,
            FontAttributes = theme.TitleFontFamily is null ? FontAttributes.Bold : FontAttributes.None,
            FontSize = theme.TextSize,
            CornerRadius = theme.ButtonCornerRadius,
            MinimumHeightRequest = 48,
        };
        close.Clicked += (_, _) => Close();

        // Not Fill: then the middle row is only as high as the notes, up to what the screen has room for.
        var card = new Grid
        {
            RowDefinitions = [new RowDefinition(GridLength.Auto), new RowDefinition(GridLength.Star), new RowDefinition(GridLength.Auto)],
            RowSpacing = theme.Spacing,
            VerticalOptions = LayoutOptions.Start,
        };
        card.Add(title);
        card.Add(new ScrollView { Content = notes }, 0, 1);
        card.Add(close, 0, 2);
        Content = new Grid
        {
            Padding = theme.Margin,
            Children =
            {
                new Border
                {
                    BackgroundColor = theme.Surface,
                    Stroke = theme.Stroke,
                    StrokeShape = new RoundRectangle { CornerRadius = theme.CornerRadius },
                    Padding = theme.Padding,
                    MaximumWidthRequest = theme.MaximumWidth,
                    VerticalOptions = LayoutOptions.Center,
                    Content = card,
                },
            },
        };
    }

    /// <summary>Ends when the user closes the dialog.</summary>
    public Task Closed => closed.Task;

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Content.Opacity = 0;
        _ = Content.FadeToAsync(1, FadeMilliseconds);
    }

    protected override bool OnBackButtonPressed()
    {
        Close();
        return true;
    }

    private void Close() => closed.TrySetResult();

    private VerticalStackLayout CreateRelease(Release release)
    {
        var version = CreateText(labels.Version(release), theme.SmallTextSize, theme.SecondaryText);
        SemanticProperties.SetHeadingLevel(version, SemanticHeadingLevel.Level2);
        var heading = new VerticalStackLayout { Spacing = 2, Children = { version } };
        if (!release.Title.IsEmpty)
        {
            heading.Add(CreateTitle(release.Title.Value, theme.SubtitleSize));
        }

        var block = new VerticalStackLayout { Spacing = theme.Spacing, Children = { heading } };
        foreach (var changes in release.Changes.GroupBy(change => change.Kind).OrderBy(group => group.Key))
        {
            block.Add(CreateBadge(changes.Key));
            foreach (var change in changes)
            {
                block.Add(CreateChange(change));
            }
        }

        return block;
    }

    /// <summary>Filled for new things, so they can be found at a glance.</summary>
    private Border CreateBadge(ChangeKind kind)
    {
        var isNew = kind == ChangeKind.Feature;
        var text = CreateText(labels.Kind(kind), theme.SmallTextSize, isNew ? theme.OnAccent : theme.Text);
        SemanticProperties.SetHeadingLevel(text, SemanticHeadingLevel.Level3);
        return new Border
        {
            BackgroundColor = isNew ? theme.Accent : Colors.Transparent,
            Stroke = isNew ? theme.Accent : theme.Stroke,
            StrokeShape = new RoundRectangle { CornerRadius = theme.SmallTextSize },
            Padding = new Thickness(12, 3),
            HorizontalOptions = LayoutOptions.Start,
            Content = text,
        };
    }

    private VerticalStackLayout CreateChange(Change change)
    {
        var view = new VerticalStackLayout { Spacing = 2 };
        if (!change.Title.IsEmpty)
        {
            view.Add(CreateTitle(change.Title.Value, theme.TextSize));
        }

        view.Add(CreateText(change.Text.Value, theme.TextSize, change.Title.IsEmpty ? theme.Text : theme.SecondaryText));
        return view;
    }

    private Label CreateTitle(string text, double size) => new()
    {
        Text = text,
        TextColor = theme.Text,
        FontSize = size,
        FontFamily = theme.TitleFontFamily ?? theme.FontFamily,
        FontAttributes = theme.TitleFontFamily is null ? FontAttributes.Bold : FontAttributes.None,
    };

    private Label CreateText(string text, double size, Color color) => new()
    {
        Text = text,
        TextColor = color,
        FontSize = size,
        FontFamily = theme.FontFamily,
    };
}
