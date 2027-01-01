// Die Developer-API ist auf DEBUG/DEV_API kompiliert — in Release fehlt
// der Namespace und diese Tests haetten kein Compile-Ziel.
#if DEBUG || DEV_API
using System.Text.Json;
using VideoPlayer.Mvu;
using VideoPlayer.Mvu.DevApi;
using VideoPlayer.Storage;

namespace VideoPlayer.Maui.Tests;

/// <summary>
/// Einzeltests des kuratierten Modell-Snapshots der Developer-API
/// (<see cref="DevApiModelSnapshot"/>): Feldübernahme, camelCase-JSON und
/// Abwesenheit geheimhaltungsbedürftiger Schlüssel.
/// </summary>
public class DevApiModelSnapshotTests
{
    /// <summary>Der Snapshot übernimmt die Zustandsfelder des Modells.</summary>
    [Fact]
    public void FromModel_CopiesStateFields()
    {
        var model = new AppModel
        {
            CurrentPage = AppPage.ServerSetup,
            ConnectionState = ConnectionState.NeedsServerSetup,
            ServerHealth = ServerHealthStatus.Unreachable,
            IsStartupRunning = false,
            IsOnline = false,
            ActiveServerAddress = "http://server/videoplayer/",
            IsPairingRequired = true,
            ServerSetupError = "Server nicht erreichbar",
            LoginUsername = "martin",
            StorageNotice = "Ablage neu initialisiert",
            KnownServers =
            [
                new KnownServer
                {
                    Address = "http://server/videoplayer/",
                    DisplayName = "Wohnzimmer",
                    LastUsedAtUtc = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc)
                }
            ]
        };

        var snapshot = DevApiModelSnapshot.FromModel(model);

        Assert.Equal("ServerSetup", snapshot.CurrentPage);
        Assert.Equal("NeedsServerSetup", snapshot.ConnectionState);
        Assert.Equal("Unreachable", snapshot.ServerHealth);
        Assert.False(snapshot.IsStartupRunning);
        Assert.False(snapshot.IsOnline);
        Assert.False(snapshot.IsOffline);
        Assert.True(snapshot.IsPairingRequired);
        Assert.Equal("Server nicht erreichbar", snapshot.ServerSetupError);
        Assert.Equal("martin", snapshot.LoginUsername);
        Assert.Equal("Ablage neu initialisiert", snapshot.StorageNotice);
        var known = Assert.Single(snapshot.KnownServers);
        Assert.Equal("Wohnzimmer", known.NameOrAddress);
        Assert.Equal("http://server/videoplayer/", known.Address);
    }

    /// <summary>Der Snapshot mappt den Wiedergabezustand des Modells.</summary>
    [Fact]
    public void DevApiModelSnapshot_MapsPlayerState()
    {
        var model = new AppModel
        {
            Player = new PlayerState
            {
                MediaType = "movie",
                MediaId = 4711,
                IsPlaying = true,
                Position = TimeSpan.FromSeconds(42.5),
                Error = "Die Wiedergabe ist fehlgeschlagen."
            }
        };

        var snapshot = DevApiModelSnapshot.FromModel(model);

        Assert.True(snapshot.PlayerIsActive);
        Assert.Equal(4711, snapshot.PlayerMediaId);
        Assert.True(snapshot.PlayerIsPlaying);
        Assert.Equal(42.5, snapshot.PlayerPositionSeconds);
        Assert.Equal("Die Wiedergabe ist fehlgeschlagen.", snapshot.PlayerError);
    }

    /// <summary>Der Snapshot mappt die Fortsetzungsliste des Players (Folgevideo-Messpunkt des Weiterschauen-Direktstarts).</summary>
    [Fact]
    public void DevApiModelSnapshot_MapsUpcomingEpisodes()
    {
        var model = new AppModel
        {
            Player = new PlayerState
            {
                MediaType = "tvshowepisode",
                MediaId = 31,
                IsPlaying = true,
                UpcomingEpisodes =
                [
                    new PlayerEpisodeRef { MediaId = 32, Title = "Folge 2" },
                    new PlayerEpisodeRef { MediaId = 33, Title = "Folge 3" }
                ]
            }
        };

        var snapshot = DevApiModelSnapshot.FromModel(model);

        Assert.Equal(31, snapshot.PlayerMediaId);
        Assert.Equal(2, snapshot.PlayerUpcomingEpisodeCount);
    }

    /// <summary>Der Snapshot mappt den Zustand des Quellen-Browsers (Genre-Leiste, Auswahl, Einträge).</summary>
    [Fact]
    public void DevApiModelSnapshot_MapsSourceBrowser()
    {
        var sessionId = Guid.NewGuid();
        var pendingId = Guid.NewGuid();
        var model = new AppModel
        {
            SourceBrowser = new SourceBrowserState
            {
                SourceId = 5,
                SessionId = sessionId,
                SelectedGenreId = 4,
                SearchText = "Matrix",
                PendingItemsRequestId = pendingId,
                PendingItemsPage = 1,
                PendingItemsAppend = true,
                NextPage = 1,
                HasMore = true,
                IsLoadingMore = true,
                Attempted = true,
                Genres =
                [
                    new SourceGenreItem { Id = 0, Name = "Alle" },
                    new SourceGenreItem { Id = 4, Name = "Komödie", IsSelected = true }
                ],
                Items =
                [
                    new SourceMediaItem { Id = 1, Title = "Eintrag A", MediaType = "moviecollection" }
                ]
            }
        };

        var snapshot = DevApiModelSnapshot.FromModel(model);

        Assert.Equal(5, snapshot.SourceBrowserSourceId);
        Assert.Equal(sessionId, snapshot.SourceBrowserSessionId);
        Assert.Equal(new[] { "Alle", "Komödie" }, snapshot.SourceBrowserGenreNames);
        Assert.Equal(4, snapshot.SourceBrowserSelectedGenreId);
        Assert.True(snapshot.SourceBrowserShowGenreFilter);
        Assert.Equal("Matrix", snapshot.SourceBrowserSearchText);
        Assert.Equal(new[] { "Eintrag A" }, snapshot.SourceBrowserItemTitles);
        Assert.Equal(pendingId, snapshot.SourceBrowserPendingItemsRequestId);
        Assert.Equal(1, snapshot.SourceBrowserPendingItemsPage);
        Assert.True(snapshot.SourceBrowserPendingItemsAppend);
        Assert.Equal(1, snapshot.SourceBrowserNextPage);
        Assert.True(snapshot.SourceBrowserHasMore);
        Assert.False(snapshot.SourceBrowserIsLoading);
        Assert.True(snapshot.SourceBrowserIsLoadingMore);
        Assert.True(snapshot.SourceBrowserAttempted);
        Assert.Null(snapshot.SourceBrowserError);
    }

    /// <summary>GET /model serialisiert echte Pending- und abgeschlossene Abrufkennungen unverändert.</summary>
    [Fact]
    public async Task SourceResponseCompletion_SerializesCorrelatedReadOnlySnapshot()
    {
        var itemsId = Guid.NewGuid();
        var genresId = Guid.NewGuid();
        var completedId = Guid.NewGuid();
        var model = new AppModel
        {
            SourceBrowser = new SourceBrowserState { PendingItemsRequestId = itemsId, PendingGenresRequestId = genresId }
        };
        SourceResponseDiagnostics.Shared.ObserveStarted(itemsId);
        await SourceResponseDiagnostics.Shared.ObserveAsync(completedId, () => Task.CompletedTask);
        var router = new msTools.DeveloperApi.DevApiRouter();
        msTools.DeveloperApi.DevApiRouterExtensions.MapModel(router, () => SourceResponseDiagnostics.Shared.Capture(() => model));

        var response = await router.RouteAsync(new msTools.DeveloperApi.DevApiRequest { Method = "GET", Path = "/model" },
            TestContext.Current.CancellationToken);

        using var json = JsonDocument.Parse(response.Body);
        Assert.Equal(itemsId, json.RootElement.GetProperty("sourceBrowserPendingItemsRequestId").GetGuid());
        Assert.Equal(genresId, json.RootElement.GetProperty("sourceBrowserPendingGenresRequestId").GetGuid());
        Assert.Contains(itemsId, json.RootElement.GetProperty("sourceResponseStartedRequestIds").EnumerateArray().Select(e => e.GetGuid()));
        Assert.Contains(completedId, json.RootElement.GetProperty("sourceResponseCompletedRequestIds").EnumerateArray().Select(e => e.GetGuid()));
        Assert.DoesNotContain(itemsId, json.RootElement.GetProperty("sourceResponseCompletedRequestIds").EnumerateArray().Select(e => e.GetGuid()));
        Assert.Equal(itemsId, model.SourceBrowser.PendingItemsRequestId);
        Assert.Equal(genresId, model.SourceBrowser.PendingGenresRequestId);
    }

    /// <summary>Die JSON-Serialisierung nutzt camelCase-Feldnamen.</summary>
    [Fact]
    public void Snapshot_SerializesCamelCase()
    {
        var json = JsonSerializer.Serialize(
            DevApiModelSnapshot.FromModel(new AppModel()),
            new JsonSerializerOptions(JsonSerializerDefaults.Web));

        Assert.Contains("\"currentPage\"", json, StringComparison.Ordinal);
        Assert.Contains("\"connectionState\"", json, StringComparison.Ordinal);
        Assert.Contains("\"isPairingRequired\"", json, StringComparison.Ordinal);
        Assert.Contains("\"serverHealthText\"", json, StringComparison.Ordinal);
    }

    /// <summary>Der Snapshot enthält per Konstruktion keine Geheimnis-Felder.</summary>
    [Fact]
    public void Snapshot_ContainsNoSecretFields()
    {
        var json = JsonSerializer.Serialize(
            DevApiModelSnapshot.FromModel(new AppModel()),
            new JsonSerializerOptions(JsonSerializerDefaults.Web)).ToLowerInvariant();

        Assert.DoesNotContain("token", json, StringComparison.Ordinal);
        Assert.DoesNotContain("password", json, StringComparison.Ordinal);
        Assert.DoesNotContain("secret", json, StringComparison.Ordinal);
    }
}
#endif
