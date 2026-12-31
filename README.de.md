# AgredoApplication.Maui.WhatsNew

[English](https://github.com/Agredo/AgredoApplication.Maui.WhatsNew/blob/main/README.md) · **Deutsch**

Ein „Was ist neu?“-Dialog für .NET MAUI. Nach einem Update zeigt er einmal die Neuigkeiten, auch die der Versionen, die jemand übersprungen hat. Die Texte stehen in einer JSON-Datei in deiner App, in beliebig vielen Sprachen.

<img src="https://raw.githubusercontent.com/Agredo/AgredoApplication.Maui.WhatsNew/main/docs/dialog.png" width="480" alt="Der Dialog mit den Neuigkeiten einer Version, sortiert nach neu, verbessert und behoben">

## Einrichten

Braucht .NET 11. Läuft auf Android ab 24, iOS ab 15, Mac Catalyst ab 15, Windows ab 10.0.17763 und mit reinem `net11.0`, zum Beispiel in Avalonia-Apps unter Linux.

```
dotnet add package AgredoApplication.Maui.WhatsNew
```

ViewModels und Services in eigenen Projekten brauchen nur `AgredoApplication.WhatsNew`. Das kennt MAUI nicht.

**1. Neuigkeiten schreiben**, in `whats-new.json`:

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

| Feld | Bedeutung |
|---|---|
| `version` | die Version der App, zu der die Neuigkeiten gehören |
| `date` | freiwillig, `yyyy-MM-dd` |
| `kind` | `feature` (neu), `improvement` (verbessert) oder `fix` (behoben) |
| `title` | freiwillig, für eine Version und für eine Änderung |
| `text` | was sich geändert hat |
| `platforms` | freiwillig, für eine Änderung, die es nur auf manchen Systemen gibt, etwa `["android", "ios"]`. Außerdem `maccatalyst`, `windows` und `linux` |

Ein Text ist entweder eine Zeichenkette für alle oder einer pro Sprache. Fehlt eine Sprache, erscheint der englische Text, sonst der erste. Die Reihenfolge der Versionen ist egal.

**2. Datei einbetten**, im Projekt der App:

```xml
<EmbeddedResource Include="whats-new.json" />
```

**3. Dialog anmelden:**

```csharp
builder.UseAgredoWhatsNew(() => ReleaseNotes.FromResource(typeof(App).Assembly, "whats-new.json"));
```

**4. Anzeigen**, wenn die erste Seite erscheint, und über einen Knopf in den Einstellungen:

```csharp
await whatsNew.ShowIfNewAsync(); // Nur nach einem Update und nur einmal.
await whatsNew.ShowAsync();      // Immer.
```

`whatsNew` ist ein `IWhatsNewPresenter`. Beide Aufrufe enden, wenn der Dialog geschlossen wird.

## Wer sieht was

| Wer | Dialog |
|---|---|
| kommt von der Version davor | die Neuigkeiten der neuen Version |
| hat Versionen übersprungen | die Neuigkeiten von allen, die neueste zuerst |
| kommt zur ersten Version mit diesem Paket | die Neuigkeiten dieser Version |
| hat die App gerade erst installiert | siehe unten |

Für neue Nutzer ist alles neu, sie brauchen keine Neuigkeiten. Das Paket kann sie nicht von Leuten unterscheiden, die die App schon hatten, bevor es den Dialog gab. Hat deine App eine Einführung, ruf an deren Ende das auf:

```csharp
await whatsNewService.MarkAsSeenAsync(); // IWhatsNewService
```

Eine Version ohne Neuigkeiten zeigt nichts. Texte für eine Version, die noch nicht erschienen ist, warten auf sie.

## Anpassen

```csharp
builder.UseAgredoWhatsNew(LoadNotes, options =>
{
    options.Theme = WhatsNewTheme.Light with { Accent = Colors.Teal, TitleFontFamily = "OpenSansSemibold" };
    options.Labels.Close = () => Strings.Continue;
});
```

- **Aussehen:** `WhatsNewTheme` hat Farben, Schriften, Größen und Abstände. `DarkTheme` gilt im dunklen Modus; setz es auf null, wenn deine App immer gleich aussieht.
- **Texte des Dialogs:** `options.Labels`. Deutsch und Englisch sind eingebaut.
- **Länge:** `options.MaximumReleases` lässt ältere Neuigkeiten weg, normalerweise nach zehn Versionen.
- **Neuigkeiten im Code:** `new ReleaseNotes(new Release("1.2.0", new Change(ChangeKind.Feature, "Teilen")))`. Mit `new LocalText(() => Strings.Sharing)` kommen die Texte aus Ressourcen.
- **Anderer Speicherort:** Melde vor `UseAgredoWhatsNew` einen eigenen `IWhatsNewStore` an.
- **Eigener Dialog:** `IWhatsNewService` sagt, welche Neuigkeiten neu sind.

## Die Neuigkeiten nicht vergessen

Ein Test verhindert, dass eine Version ohne Neuigkeiten erscheint. Er findet auch Fehler in der Datei, denn `FromResource` nennt die Version, in der sie stehen:

```csharp
[Fact]
public void The_version_has_notes() =>
    Assert.Contains(ReleaseNotes.FromResource(typeof(App).Assembly, "whats-new.json").Releases, release => release.Version == "1.2.0");
```

## Aufbau

```
AgredoApplication.WhatsNew        → Neuigkeiten, Versionen und was gesehen wurde, ohne Oberfläche
AgredoApplication.Maui.WhatsNew   → Dialog, Theme, Anzeige
AgredoApplication.WhatsNew.Tests  → xUnit v3
samples/WhatsNew.Sample           → Updates, neue Nutzer und alle Neuigkeiten ausprobieren
```

[UniFit](https://github.com/Agredo/UniFit) benutzt dieses Paket.

## Veröffentlichen

Jeder gemergte Pull Request veröffentlicht beide Pakete auf nuget.org und legt ein GitHub-Release an. Normalerweise folgt auf 0.1.0 die 0.1.1. Die Labels `minor` und `major` erhöhen stattdessen diesen Teil, `no-release` veröffentlicht nichts, und reine Änderungen an der Dokumentation ebenfalls nichts. Der Workflow lässt sich auch von Hand starten.

## Lizenz

[MIT](https://github.com/Agredo/AgredoApplication.Maui.WhatsNew/blob/main/LICENSE)
