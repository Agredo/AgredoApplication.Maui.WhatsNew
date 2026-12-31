# AgredoApplication.Maui.WhatsNew

**English** · [Deutsch](https://github.com/Agredo/AgredoApplication.Maui.WhatsNew/blob/main/README.de.md)

A “What’s new” dialog for .NET MAUI. After an update it shows the release notes once, including those of versions the user has skipped. The notes are a JSON file in your app, in as many languages as you like.

<img src="https://raw.githubusercontent.com/Agredo/AgredoApplication.Maui.WhatsNew/main/docs/dialog.png" width="480" alt="The dialog with the notes of a version, grouped into new, improved and fixed">

## Setup

Requires .NET 11. Runs on Android 24+, iOS 15+, Mac Catalyst 15+, Windows 10.0.17763+ and plain `net11.0`, for example in Avalonia apps on Linux.

```
dotnet add package AgredoApplication.Maui.WhatsNew
```

View models and services in projects of their own only need `AgredoApplication.WhatsNew`, which does not know MAUI.

**1. Write the notes** in `whats-new.json`:

```json
{
  "releases": [
    {
      "version": "1.2.0",
      "date": "2026-12-31",
      "title": { "en": "Share your lists", "de": "Teile deine Listen" },
      "changes": [
        {
          "kind": "feature",
          "title": { "en": "Sharing", "de": "Teilen" },
          "text": { "en": "Send a list to a friend.", "de": "Schick eine Liste an Freunde." }
        },
        { "kind": "fix", "text": "Reminders also arrive after a restart." }
      ]
    }
  ]
}
```

| Field | Meaning |
|---|---|
| `version` | the version of the app the notes belong to |
| `date` | optional, `yyyy-MM-dd` |
| `kind` | `feature`, `improvement` or `fix` |
| `title` | optional, for a release and for a change |
| `text` | what changed |
| `platforms` | optional, for a change that only exists on some systems, such as `["android", "ios"]`. Also `maccatalyst`, `windows` and `linux` |

A text is either one string for everybody or one per language. A language without a text of its own gets the English one, or else the first. The order of the releases does not matter.

**2. Embed the file** in the project of the app:

```xml
<EmbeddedResource Include="whats-new.json" />
```

**3. Register the dialog:**

```csharp
builder.UseAgredoWhatsNew(() => ReleaseNotes.FromResource(typeof(App).Assembly, "whats-new.json"));
```

**4. Show it** when the first page appears, and from a button in the settings:

```csharp
await whatsNew.ShowIfNewAsync(); // Only after an update, and only once.
await whatsNew.ShowAsync();      // Always.
```

`whatsNew` is an `IWhatsNewPresenter`. Both calls end when the user closes the dialog.

## Who sees what

| User | Dialog |
|---|---|
| updates from the version before | the notes of the new version |
| has skipped versions | the notes of all of them, newest first |
| updates to the first version with this package | the notes of that version |
| has just installed the app | see below |

For new users everything is new, so they need no notes. The package cannot tell them apart from people who had the app before it had this dialog. If your app has an onboarding, call this at its end:

```csharp
await whatsNewService.MarkAsSeenAsync(); // IWhatsNewService
```

A version without notes shows nothing. Notes for a version that is not out yet wait for it.

## Customizing

```csharp
builder.UseAgredoWhatsNew(LoadNotes, options =>
{
    options.Theme = WhatsNewTheme.Light with { Accent = Colors.Teal, TitleFontFamily = "OpenSansSemibold" };
    options.Labels.Close = () => Strings.Continue;
});
```

- **Look:** `WhatsNewTheme` has colors, fonts, sizes and spacing. `DarkTheme` is used in dark mode; set it to null if your app always looks the same.
- **Texts of the dialog:** `options.Labels`. German and English are built in.
- **Length:** `options.MaximumReleases` leaves out older notes, by default after ten versions.
- **Notes from code:** `new ReleaseNotes(new Release("1.2.0", new Change(ChangeKind.Feature, "Sharing")))`. With `new LocalText(() => Strings.Sharing)` the texts come from resources.
- **Another place for the memory:** register your own `IWhatsNewStore` before `UseAgredoWhatsNew`.
- **Your own dialog:** `IWhatsNewService` tells which notes are new.

## Do not forget the notes

A test keeps you from releasing a version without notes. It also finds mistakes in the file, because `FromResource` names the version they are in:

```csharp
[Fact]
public void The_version_has_notes() =>
    Assert.Contains(ReleaseNotes.FromResource(typeof(App).Assembly, "whats-new.json").Releases, release => release.Version == "1.2.0");
```

## Structure

```
AgredoApplication.WhatsNew        → notes, versions and what was seen, no user interface
AgredoApplication.Maui.WhatsNew   → dialog, theme, presentation
AgredoApplication.WhatsNew.Tests  → xUnit v3
samples/WhatsNew.Sample           → try out updates, new users and all notes
```

[UniFit](https://github.com/Agredo/UniFit) uses this package.

## Publishing

Every merged pull request publishes both packages on nuget.org and creates a GitHub release. By default 0.1.0 is followed by 0.1.1. The labels `minor` and `major` raise that part instead, `no-release` publishes nothing, and changes to documentation alone publish nothing either. The workflow can also be started by hand.

## License

[MIT](https://github.com/Agredo/AgredoApplication.Maui.WhatsNew/blob/main/LICENSE)
