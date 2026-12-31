using System.Globalization;
using Xunit;

namespace AgredoApplication.WhatsNew.Tests;

public sealed class WhatsNewTests : IDisposable
{
    private readonly CultureInfo culture = CultureInfo.CurrentUICulture;
    private readonly MemoryWhatsNewStore store = new();

    public void Dispose() => CultureInfo.CurrentUICulture = culture;

    [Fact]
    public async Task An_update_shows_its_notes_once()
    {
        await store.SaveAsync("1.0.0");
        var service = Service("1.1.0", "1.0.0", "1.1.0");

        Assert.Equal(["1.1.0"], Versions(await service.GetUnseenAsync()));
        Assert.Equal(["1.1.0"], Versions(await service.GetUnseenAsync()));

        await service.MarkAsSeenAsync();
        Assert.Empty(await service.GetUnseenAsync());
        Assert.Empty(await Service("1.1.0", "1.0.0", "1.1.0").GetUnseenAsync());
    }

    [Fact]
    public async Task Whoever_skips_versions_sees_all_of_them_newest_first()
    {
        await store.SaveAsync("0.9");

        Assert.Equal(["0.12", "0.11.1", "0.10.0"], Versions(await Service("0.12.0", "0.10.0", "0.9.0", "0.12", "0.11.1", "0.8").GetUnseenAsync()));
    }

    [Fact]
    public async Task Without_a_memory_only_the_running_version_counts()
    {
        Assert.Equal(["1.2"], Versions(await Service("1.2.0", "1.0", "1.1", "1.2").GetUnseenAsync()));
        Assert.Empty(await Service("1.2.1", "1.0", "1.1", "1.2").GetUnseenAsync());
    }

    [Fact]
    public async Task New_users_see_nothing()
    {
        var service = Service("1.2.0", "1.1", "1.2");
        await service.MarkAsSeenAsync();
        Assert.Empty(await service.GetUnseenAsync());

        // But the next update.
        Assert.Equal(["1.3"], Versions(await Service("1.3", "1.1", "1.2", "1.3").GetUnseenAsync()));
    }

    [Fact]
    public async Task Notes_for_the_next_version_wait_for_it()
    {
        await store.SaveAsync("1.0");
        var service = Service("1.1", "1.0", "1.1", "1.2");

        Assert.Equal(["1.1"], Versions(await service.GetUnseenAsync()));
        Assert.Equal(["1.1", "1.0"], Versions(service.GetAll()));
    }

    [Theory]
    [InlineData("1.4.0", "1.4.0.0")]
    [InlineData("1.4", "1.4.0")]
    [InlineData("1.4.0", "1.4.0-beta.2")]
    [InlineData("1.4.0", "1.4.0+abc")]
    [InlineData("2", "2.0")]
    public async Task Different_spellings_are_the_same_version(string seen, string running)
    {
        await store.SaveAsync(seen);
        Assert.Empty(await Service(running, "1.4", "2").GetUnseenAsync());
        Assert.NotEmpty(Service(running, "1.4", "2").GetAll());
    }

    [Theory]
    [InlineData("2.0.0")]
    [InlineData("1.4.0")]
    public async Task An_older_or_equal_version_shows_nothing(string seen)
    {
        await store.SaveAsync(seen);
        Assert.Empty(await Service("1.4.0", "1.3", "1.4").GetUnseenAsync());
    }

    [Fact]
    public async Task A_damaged_memory_counts_as_none()
    {
        await store.SaveAsync("???");
        Assert.Equal(["1.4"], Versions(await Service("1.4", "1.3", "1.4").GetUnseenAsync()));
    }

    [Fact]
    public async Task The_file_is_only_read_when_something_is_new()
    {
        await store.SaveAsync("1.4");
        var service = new WhatsNewService("1.4.0", () => throw new InvalidOperationException("Read"), store);
        Assert.Empty(await service.GetUnseenAsync());
    }

    [Fact]
    public async Task Changes_of_other_platforms_stay_out()
    {
        var here = OperatingSystem.IsWindows() ? "windows" : OperatingSystem.IsMacOS() ? "macos" : "linux";
        var service = new WhatsNewService("1.2", () => ReleaseNotes.FromJson($$"""
            [
              { "version": "1.1", "changes": [{ "kind": "fix", "text": "Elsewhere", "platforms": ["tvos"] }] },
              {
                "version": "1.2",
                "changes": [
                  { "kind": "fix", "text": "Elsewhere", "platforms": ["tvos", "browser"] },
                  { "kind": "fix", "text": "Here", "platforms": ["tvos", "{{here}}"] },
                  { "kind": "fix", "text": "Everywhere" }
                ]
              }
            ]
            """), store);

        Assert.Equal(["Here", "Everywhere"], Assert.Single(service.GetAll()).Changes.Select(change => change.Text.Value));
        await store.SaveAsync("1.0");
        Assert.Equal(["1.2"], Versions(await service.GetUnseenAsync()));
    }

    [Fact]
    public void Json_contains_versions_kinds_and_languages()
    {
        var notes = ReleaseNotes.FromJson("""
            {
              "releases": [
                { "version": "1.0", "changes": [{ "kind": "fix", "text": "The same everywhere" }] },
                {
                  "version": "1.1", "date": "2026-12-31", "title": { "en": "Second", "de": "Zweite" },
                  "changes": [
                    { "kind": "feature", "title": { "en": "Dialog", "de": "Fenster" }, "text": { "en": "New", "de": "Neu", "pt-BR": "Novo" } },
                    { "kind": "Improvement", "text": { "fr": "Mieux" } } // Comments are fine.
                  ],
                },
              ]
            }
            """);

        Assert.Equal(["1.1", "1.0"], Versions(notes.Releases));
        var release = notes.Releases[0];
        Assert.Equal(new DateOnly(2026, 12, 31), release.Date);
        Assert.Equal([ChangeKind.Feature, ChangeKind.Improvement], release.Changes.Select(change => change.Kind));
        Assert.True(release.Changes[1].Title.IsEmpty);
        Assert.Null(notes.Releases[1].Date);

        CultureInfo.CurrentUICulture = new CultureInfo("de-AT");
        Assert.Equal(("Zweite", "Fenster", "Neu"), (release.Title.Value, release.Changes[0].Title.Value, release.Changes[0].Text.Value));
        CultureInfo.CurrentUICulture = new CultureInfo("pt-BR");
        Assert.Equal("Novo", release.Changes[0].Text.Value);
        CultureInfo.CurrentUICulture = new CultureInfo("it-IT");
        Assert.Equal(("New", "Mieux"), (release.Changes[0].Text.Value, release.Changes[1].Text.Value));
        Assert.Equal("The same everywhere", notes.Releases[1].Changes[0].Text.Value);
    }

    [Fact]
    public void The_file_may_also_be_a_plain_list() => Assert.Equal(["1.0"], Versions(ReleaseNotes.FromJson("""[{ "version": "1.0", "changes": [] }]""").Releases));

    [Theory]
    [InlineData("", "cannot be read")]
    [InlineData("{}", "cannot be read")]
    [InlineData("""[{ "changes": [] }]""", "'version' is missing")]
    [InlineData("""[{ "version": "one", "changes": [] }]""", "'one' is not a version")]
    [InlineData("""[{ "version": "1.0" }]""", "version 1.0")]
    [InlineData("""[{ "version": "1.0", "date": "31.12.2026", "changes": [] }]""", "version 1.0")]
    [InlineData("""[{ "version": "1.0", "changes": [{ "kind": "new", "text": "A" }] }]""", "'new' does not exist")]
    [InlineData("""[{ "version": "1.0", "changes": [{ "kind": "fix" }] }]""", "no text")]
    [InlineData("""[{ "version": "1.0", "changes": [] }, { "version": "1.0.0", "changes": [] }]""", "two releases")]
    public void Mistakes_in_the_file_say_where_they_are(string json, string message) =>
        Assert.Contains(message, Assert.Throws<FormatException>(() => ReleaseNotes.FromJson(json)).Message);

    private static IEnumerable<string> Versions(IEnumerable<Release> releases) => releases.Select(release => release.Version);

    private WhatsNewService Service(string version, params string[] releases) =>
        new(version, () => new ReleaseNotes(releases.Select(release => new Release(release, new Change(ChangeKind.Feature, release)))), store);
}
