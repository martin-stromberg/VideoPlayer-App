using System.Text.Json;
using VideoPlayer.E2E.Tests.Support;

namespace VideoPlayer.E2E.Tests.Tests;

/// <summary>Windows reproduction of Issue 113 on unchanged application code.</summary>
[Trait("Category", "OsInterface")]
public sealed class SourceBrowsingRegressionTests : E2ETestBase
{
    private const long SourceId = 41;
    private static readonly string Evidence = Path.Combine(RepositoryRoot.Find(), ".work", "issue113", "screenshots");

    /// <summary>Uses the shared sequential app fixture.</summary>
    /// <param name="fixture">Debug build fixture.</param>
    public SourceBrowsingRegressionTests(AppFixture fixture) : base(fixture) { }

    /// <summary>Replays the reported controls, navigation, and real UIA scrolling with 114 named films.</summary>
    [Fact]
    public async Task Filme_GenreSearchReopenScroll_RemainsResponsive()
    {
        using var server = NewServer();
        using var app = await StartAppAsync();
        await OpenAsync(app, server);
        await WaitItemsAsync(app, m => m.SourceBrowserItemTitles?.Count >= 20);
        await CaptureAsync(app, "flow-01-filme");
        await app.DevApi.InvokeAsync("GenresCollection", 1, Ct);
        await WaitItemsAsync(app, m => m.SourceBrowserSelectedGenreId == 4 && m.SourceBrowserItemTitles?.Count >= 20);
        await ScrollUntilAsync(app, 48);
        await CaptureAsync(app, "flow-02-action-scrolled");
        await app.DevApi.InvokeAsync("GenresCollection", 0, Ct);
        await WaitItemsAsync(app, m => m.SourceBrowserSelectedGenreId == 0 && m.SourceBrowserItemTitles?.Count >= 20);
        await CaptureAsync(app, "flow-03-alle");
        await app.DevApi.SetTextAsync("MediaSearchBar", "Stern", Ct);
        app.Ui.PressEnter("MediaSearchBar");
        await WaitItemsAsync(app, m => m.SourceBrowserSearchText == "Stern" && m.SourceBrowserItemTitles?.Count == 18);
        await CaptureAsync(app, "flow-04-suche");
        await app.DevApi.InvokeAsync("GenresCollection", 2, Ct);
        await WaitItemsAsync(app, m => m.SourceBrowserSelectedGenreId == 8 && m.SourceBrowserItemTitles?.Count == 9);
        await CaptureAsync(app, "flow-05-abenteuer");
        await app.DevApi.InvokeAsync("GenresCollection", 0, Ct);
        await WaitItemsAsync(app, m => m.SourceBrowserSelectedGenreId == 0 && m.SourceBrowserItemTitles?.Count == 18);
        await CaptureAsync(app, "flow-06-alle-suche");
        app.Ui.OpenFlyoutItem("Startseite");
        await app.DevApi.WaitForModelAsync(m => m.CurrentPage == "Home", cancellationToken: Ct);
        app.Ui.OpenFlyoutItem("Filme");
        await WaitItemsAsync(app, m => m.SourceBrowserSearchText == "" && m.SourceBrowserItemTitles?.Count >= 20);
        await CaptureAsync(app, "flow-07-reopened");
        await ScrollUntilAsync(app, 114);
        var final = await app.DevApi.GetModelAsync(Ct);
        Assert.Equal(server.SourceItems.Select(i => i.Title), final.SourceBrowserItemTitles);
        Assert.True(app.Ui.GetVerticalScrollPercent("ItemsCollection") > 1);
        await CaptureAsync(app, "flow-08-reopened-scrolled");
        Assert.False(app.Process.HasExited);
    }

    /// <summary>Correctness assertion intentionally stays red if an old Action response overwrites newer adventure results.</summary>
    [Fact]
    public async Task Filme_LateResponses_DoNotRestorePreviousResults()
    {
        using var server = NewServer();
        using var app = await StartAppAsync();
        await OpenAsync(app, server);
        await WaitItemsAsync(app, m => m.SourceBrowserItemTitles?.Count >= 20);
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        server.BeforeResponseAsync = async (path, ct) =>
        {
            if (path.Contains("mediaSourceId=41") && path.Contains("genreId=4") && path.Contains("page=0"))
            {
                entered.TrySetResult();
                await release.Task.WaitAsync(ct);
            }
        };
        try
        {
            await app.DevApi.InvokeAsync("GenresCollection", 1, Ct);
            await entered.Task.WaitAsync(TimeSpan.FromSeconds(15), Ct);
            var oldRequestId = Assert.IsType<Guid>((await app.DevApi.GetModelAsync(Ct)).SourceBrowserPendingItemsRequestId);
            await app.DevApi.InvokeAsync("GenresCollection", 2, Ct);
            await WaitItemsAsync(app, m => m.SourceBrowserSelectedGenreId == 8 && m.SourceBrowserItemTitles?.FirstOrDefault() == "Abenteuer Stern 01");
            await CaptureAsync(app, "late-01-new-abenteuer");
            release.TrySetResult();
            await app.DevApi.WaitForSourceResponseAsync(oldRequestId, Ct);
            await CaptureAsync(app, "late-02-after-old-action");
            var model = await app.DevApi.GetModelAsync(Ct);
            Assert.Equal(8, model.SourceBrowserSelectedGenreId);
            Assert.False(app.Process.HasExited);
            Assert.All(model.SourceBrowserItemTitles!, title => Assert.StartsWith("Abenteuer ", title));
            await AssertUiTitlesAsync(app, "Abenteuer Stern 01");
        }
        finally { release.TrySetResult(); }
    }

    /// <summary>Ein überholter Fehler beendet weder die aktuelle Ladung noch zeigt er ein Fehlerpanel.</summary>
    [Fact]
    public async Task LateFailure_DuringCurrentLoad_KeepsCurrentState()
    {
        using var server = NewServer();
        using var app = await StartAppAsync();
        await OpenAsync(app, server);
        await WaitItemsAsync(app, m => m.SourceBrowserItemTitles?.Count == 20);
        var old = new ResponseGate();
        var current = new ResponseGate();
        var actionAttempts = 0;
        server.SourceResponseStatus = path => path.Contains("genreId=4") && path.Contains("page=0") ? 500 : 200;
        server.BeforeResponseAsync = (path, ct) =>
        {
            if (path.Contains("genreId=4") && path.Contains("page=0")
                && Interlocked.Increment(ref actionAttempts) == 4) return old.HoldAsync(ct);
            if (path.Contains("genreId=8") && path.Contains("page=0")) return current.HoldAsync(ct);
            return Task.CompletedTask;
        };
        try
        {
            await app.DevApi.InvokeAsync("GenresCollection", 1, Ct);
            await old.Entered.Task.WaitAsync(TimeSpan.FromSeconds(25), Ct);
            var oldRequestId = Assert.IsType<Guid>((await app.DevApi.GetModelAsync(Ct)).SourceBrowserPendingItemsRequestId);
            await app.DevApi.InvokeAsync("GenresCollection", 2, Ct);
            await current.Entered.Task.WaitAsync(TimeSpan.FromSeconds(15), Ct);
            var currentRequestId = Assert.IsType<Guid>((await app.DevApi.GetModelAsync(Ct)).SourceBrowserPendingItemsRequestId);
            await AssertVisibleAsync(app, "InitialLoadingIndicator", true);
            await CaptureAsync(app, "late-failure-01-current-waits");
            old.Release();
            var afterOldFailure = await app.DevApi.WaitForSourceResponseAsync(oldRequestId, Ct);
            Assert.Equal(8, afterOldFailure.SourceBrowserSelectedGenreId);
            Assert.Equal(currentRequestId, afterOldFailure.SourceBrowserPendingItemsRequestId);
            Assert.Empty(afterOldFailure.SourceBrowserItemTitles!);
            await AssertVisibleAsync(app, "InitialLoadingIndicator", true);
            await AssertVisibleAsync(app, "ErrorPanel", false);
            await CaptureAsync(app, "late-failure-02-old-error");
            current.Release();
            await WaitItemsAsync(app, m => m.SourceBrowserSelectedGenreId == 8
                && m.SourceBrowserItemTitles?.FirstOrDefault() == "Abenteuer Stern 01");
            await AssertVisibleAsync(app, "InitialLoadingIndicator", false);
            await AssertVisibleAsync(app, "ErrorPanel", false);
            await AssertUiTitlesAsync(app, "Abenteuer Stern 01");
            await CaptureAsync(app, "late-failure-03-current-result");
        }
        finally { old.Release(); current.Release(); }
    }

    /// <summary>Erneutes Öffnen derselben Quelle ignoriert alte Items und Genreerfolg oder Fallback.</summary>
    /// <param name="oldResponseKind">Isoliert gehaltener Abruf: Items oder Genres.</param>
    /// <param name="oldGenreFails">Alte Genreantwort liefert HTTP 500.</param>
    [Theory]
    [InlineData("items", false)]
    [InlineData("genres", false)]
    [InlineData("genres", true)]
    public async Task ReopenSameSource_IgnoresOldItemsAndGenres(string oldResponseKind, bool oldGenreFails)
    {
        using var server = NewServer();
        server.SourceItems.Clear();
        server.SourceItems.Add(new MockSourceItem { Id = 901, Title = "Alt Sitzung 01", MediaSourceId = SourceId, GenreIds = { 4 } });
        server.SourceGenres[SourceId] = [new() { Id = 4, Name = "Altgenre" }];
        var oldItems = new ResponseGate();
        var oldGenres = new ResponseGate();
        var itemsCount = 0;
        var genreCount = 0;
        var genreRoutes = 0;
        server.BeforeResponseAsync = (path, ct) =>
        {
            if (path.Contains("mediaSourceId=41")
                && Interlocked.Increment(ref itemsCount) == (oldResponseKind == "items" ? 1 : 2))
                return oldItems.HoldAsync(ct);
            if (path.Contains("/api/SourceGenres/41", StringComparison.OrdinalIgnoreCase)
                && Interlocked.Increment(ref genreCount) == 1 && oldResponseKind == "genres")
                return oldGenres.HoldAsync(ct);
            return Task.CompletedTask;
        };
        server.SourceResponseStatus = path => oldGenreFails
            && path.Contains("/api/SourceGenres/41", StringComparison.OrdinalIgnoreCase)
            && Interlocked.Increment(ref genreRoutes) != 2 ? 500 : 200;
        using var app = await StartAppAsync();
        try
        {
            await OpenAsync(app, server);
            var firstGate = oldResponseKind == "items" ? oldItems : oldGenres;
            await firstGate.Entered.Task.WaitAsync(TimeSpan.FromSeconds(15), Ct);
            var first = await app.DevApi.GetModelAsync(Ct);
            var oldItemsRequestId = Assert.IsType<Guid>(first.SourceBrowserPendingItemsRequestId);
            var oldRequestId = oldResponseKind == "items" ? oldItemsRequestId
                : Assert.IsType<Guid>(first.SourceBrowserPendingGenresRequestId);
            app.Ui.OpenFlyoutItem("Startseite");
            await app.DevApi.WaitForModelAsync(m => m.CurrentPage == "Home", cancellationToken: Ct);
            server.SourceItems.Clear();
            server.SourceItems.Add(new MockSourceItem { Id = 902, Title = "Neu Sitzung 01", MediaSourceId = SourceId, GenreIds = { 8 } });
            server.SourceGenres[SourceId] = [new() { Id = 8, Name = "Neugenre" }];
            app.Ui.OpenFlyoutItem("Filme");
            await WaitItemsAsync(app, m => m.SourceBrowserItemTitles?.SequenceEqual(["Neu Sitzung 01"]) == true
                && m.SourceBrowserGenreNames?.SequenceEqual(["Alle", "Neugenre"]) == true);
            await AssertVisibleAsync(app, "GenresCollection", true);
            var scenario = $"reopen-{oldResponseKind}-{oldGenreFails}";
            await AssertCurrentReopenedAsync(app);
            await CaptureAsync(app, $"{scenario}-01-new");
            if (oldResponseKind == "genres")
            {
                server.SourceItems.Clear();
                server.SourceItems.Add(new MockSourceItem { Id = 901, Title = "Alt Sitzung 01", MediaSourceId = SourceId, GenreIds = { 4 } });
                oldGenres.Release();
                await oldItems.Entered.Task.WaitAsync(TimeSpan.FromSeconds(30), Ct);
                await app.DevApi.WaitForSourceResponseAsync(oldRequestId, Ct);
                await AssertCurrentReopenedAsync(app);
                await CaptureAsync(app, $"{scenario}-02-old-genres");
            }
            oldItems.Release();
            await app.DevApi.WaitForSourceResponseAsync(oldItemsRequestId, Ct);
            await AssertCurrentReopenedAsync(app);
            await CaptureAsync(app, $"{scenario}-03-old-items");
        }
        finally { oldItems.Release(); oldGenres.Release(); }
    }

    /// <summary>Ein sichtbarer Erstladefehler kann mit dem bestehenden Button wiederholt werden.</summary>
    [Fact]
    public async Task InitialLoadRetry_ShowsCurrentResults()
    {
        using var server = NewServer();
        var calls = 0;
        var retry = new ResponseGate();
        server.SourceResponseStatus = path => path.Contains("mediaSourceId=41")
            && Interlocked.Increment(ref calls) <= 4 ? 500 : 200;
        server.BeforeResponseAsync = (path, ct) => path.Contains("mediaSourceId=41")
            && Volatile.Read(ref calls) == 5 ? retry.HoldAsync(ct) : Task.CompletedTask;
        using var app = await StartAppAsync();
        try
        {
            await OpenAsync(app, server);
            await AssertVisibleAsync(app, "ErrorPanel", true);
            Assert.NotNull(app.Ui.FindByName("Erneut versuchen"));
            await CaptureAsync(app, "initial-retry-01-error");
            app.Ui.ClickByName("Erneut versuchen");
            await retry.Entered.Task.WaitAsync(TimeSpan.FromSeconds(15), Ct);
            await AssertVisibleAsync(app, "InitialLoadingIndicator", true);
            await CaptureAsync(app, "initial-retry-02-loading");
            retry.Release();
            await WaitItemsAsync(app, m => m.SourceBrowserItemTitles?.FirstOrDefault() == "Action Stern 01");
            await AssertVisibleAsync(app, "ErrorPanel", false);
            await AssertVisibleAsync(app, "InitialLoadingIndicator", false);
            await AssertUiTitlesAsync(app, "Action Stern 01");
            await CaptureAsync(app, "initial-retry-03-results");
        }
        finally { retry.Release(); }
    }

    /// <summary>Ein Appendfehler lässt die vorhandenen Titel stehen und die nächste Scrollgeste wiederholt die Seite.</summary>
    [Fact]
    public async Task AppendRetry_KeepsItemsAndAppendsOnce()
    {
        using var server = NumberedServer(25);
        var pageOneCalls = 0;
        var failure = new ResponseGate();
        var retry = new ResponseGate();
        server.SourceResponseStatus = path => path.Contains("mediaSourceId=41") && path.Contains("page=1")
            && Interlocked.Increment(ref pageOneCalls) <= 4 ? 500 : 200;
        server.BeforeResponseAsync = (path, ct) =>
        {
            if (!path.Contains("mediaSourceId=41") || !path.Contains("page=1")) return Task.CompletedTask;
            return Volatile.Read(ref pageOneCalls) switch
            {
                4 => failure.HoldAsync(ct),
                5 => retry.HoldAsync(ct),
                _ => Task.CompletedTask
            };
        };
        using var app = await StartAppAsync();
        try
        {
            await OpenAsync(app, server);
            await WaitItemsAsync(app, m => m.SourceBrowserItemTitles?.Count == 20);
            app.Ui.ScrollToEnd("ItemsCollection");
            await failure.Entered.Task.WaitAsync(TimeSpan.FromSeconds(25), Ct);
            var failureRequestId = Assert.IsType<Guid>((await app.DevApi.GetModelAsync(Ct)).SourceBrowserPendingItemsRequestId);
            await AssertVisibleAsync(app, "FooterLoadingIndicator", true);
            var anchor = Assert.Single((await app.DevApi.GetModelAsync(Ct)).SourceBrowserItemTitles!
                .Where(title => app.Ui.IsNameVisibleWithin("ItemsCollection", title)).TakeLast(1));
            await CaptureAsync(app, "append-retry-00-error-held");
            failure.Release();
            await app.DevApi.WaitForSourceResponseAsync(failureRequestId, Ct);
            await AssertVisibleAsync(app, "FooterLoadingIndicator", false);
            Assert.Equal(20, (await app.DevApi.GetModelAsync(Ct)).SourceBrowserItemTitles?.Count);
            Assert.True(app.Ui.IsNameVisibleWithin("ItemsCollection", anchor));
            await CaptureAsync(app, "append-retry-01-failed");
            var beforeUp = app.Ui.GetVerticalScrollPercent("ItemsCollection");
            app.Ui.ScrollUp("ItemsCollection");
            Assert.True(app.Ui.GetVerticalScrollPercent("ItemsCollection") < beforeUp);
            app.Ui.ScrollToEnd("ItemsCollection");
            await retry.Entered.Task.WaitAsync(TimeSpan.FromSeconds(15), Ct);
            await AssertVisibleAsync(app, "FooterLoadingIndicator", true);
            await CaptureAsync(app, "append-retry-02-loading");
            retry.Release();
            await WaitItemsAsync(app, m => m.SourceBrowserItemTitles?.Count == 25);
            await AssertVisibleAsync(app, "FooterLoadingIndicator", false);
            var titles = (await app.DevApi.GetModelAsync(Ct)).SourceBrowserItemTitles!;
            Assert.Equal(25, titles.Distinct().Count());
            Assert.Equal("Eintrag 01", titles[0]);
            Assert.Equal("Eintrag 25", titles[^1]);
            Assert.True(app.Ui.GetVerticalScrollPercent("ItemsCollection") > 1);
            Assert.True(app.Ui.IsNameVisibleWithin("ItemsCollection", anchor));
            await CaptureAsync(app, "append-retry-03-results");
            app.Ui.ScrollToEnd("ItemsCollection");
            Assert.True(app.Ui.IsNameVisibleWithin("ItemsCollection", "Eintrag 25"));
            await CaptureAsync(app, "append-retry-04-end");
            app.Ui.ScrollToStart("ItemsCollection");
            Assert.True(app.Ui.IsNameVisibleWithin("ItemsCollection", "Eintrag 01"));
            await CaptureAsync(app, "append-retry-05-start");
            Assert.Equal(5, Volatile.Read(ref pageOneCalls));
            Assert.Equal(25, (await app.DevApi.GetModelAsync(Ct)).SourceBrowserItemTitles?.Distinct().Count());
        }
        finally { failure.Release(); retry.Release(); }
    }

    /// <summary>Eine alte Action-Folgeseite wird nach einem Filterwechsel nicht in Abenteuer gemischt.</summary>
    [Fact]
    public async Task FilterChanged_IgnoresOldAppend()
    {
        using var server = NumberedServer(45);
        foreach (var item in server.SourceItems.Take(25)) item.GenreIds.Add(4);
        foreach (var item in server.SourceItems.Skip(25)) item.GenreIds.Add(8);
        var oldAppend = new ResponseGate();
        var currentAppend = new ResponseGate();
        server.BeforeResponseAsync = (path, ct) =>
        {
            if (!path.Contains("mediaSourceId=41") || !path.Contains("page=1")) return Task.CompletedTask;
            if (path.Contains("genreId=4")) return oldAppend.HoldAsync(ct);
            if (path.Contains("genreId=8")) return currentAppend.HoldAsync(ct);
            return Task.CompletedTask;
        };
        using var app = await StartAppAsync();
        try
        {
            await OpenAsync(app, server);
            await WaitItemsAsync(app, m => m.SourceBrowserGenreNames?.Count == 3, server);
            await app.DevApi.InvokeAsync("GenresCollection", 1, Ct);
            await WaitItemsAsync(app, m => m.SourceBrowserSelectedGenreId == 4 && m.SourceBrowserItemTitles?.Count == 20, server);
            app.Ui.ScrollToEnd("ItemsCollection");
            await oldAppend.Entered.Task.WaitAsync(TimeSpan.FromSeconds(15), Ct);
            var oldRequestId = Assert.IsType<Guid>((await app.DevApi.GetModelAsync(Ct)).SourceBrowserPendingItemsRequestId);
            await app.DevApi.InvokeAsync("GenresCollection", 2, Ct);
            await WaitItemsAsync(app, m => m.SourceBrowserSelectedGenreId == 8 && m.SourceBrowserItemTitles?.Count == 20, server);
            await AssertVisibleAsync(app, "InitialLoadingIndicator", false);
            await AssertVisibleAsync(app, "FooterLoadingIndicator", false);
            var currentTitles = (await app.DevApi.GetModelAsync(Ct)).SourceBrowserItemTitles!.ToArray();
            var currentScroll = app.Ui.GetVerticalScrollPercent("ItemsCollection");
            await CaptureAsync(app, "filter-append-01-current");
            oldAppend.Release();
            await app.DevApi.WaitForSourceResponseAsync(oldRequestId, Ct);
            var model = await app.DevApi.GetModelAsync(Ct);
            Assert.Equal(8, model.SourceBrowserSelectedGenreId);
            Assert.Equal(server.SourceItems.Skip(25).Take(20).Select(i => i.Title), model.SourceBrowserItemTitles);
            Assert.Equal(currentTitles, model.SourceBrowserItemTitles);
            Assert.Equal(currentScroll, app.Ui.GetVerticalScrollPercent("ItemsCollection"), 2);
            await AssertVisibleAsync(app, "ErrorPanel", false);
            await AssertVisibleAsync(app, "InitialLoadingIndicator", false);
            await AssertVisibleAsync(app, "FooterLoadingIndicator", false);
            Assert.False(currentAppend.Entered.Task.IsCompleted);
            await AssertUiTitlesAsync(app, "Eintrag 26");
            await CaptureAsync(app, "filter-append-02-old-released");
            app.Ui.ScrollToEnd("ItemsCollection");
            await currentAppend.Entered.Task.WaitAsync(TimeSpan.FromSeconds(15), Ct);
            await AssertVisibleAsync(app, "FooterLoadingIndicator", true);
            Assert.Equal(currentTitles, (await app.DevApi.GetModelAsync(Ct)).SourceBrowserItemTitles);
            lock (server.SourceItemRequests)
            {
                Assert.Single(server.SourceItemRequests, path => path.Contains("genreId=8") && path.Contains("page=1"));
                Assert.DoesNotContain(server.SourceItemRequests, path => path.Contains("genreId=8") && path.Contains("page=2"));
            }
            currentAppend.Release();
            await AssertVisibleAsync(app, "FooterLoadingIndicator", false);
            Assert.Equal(currentTitles, (await app.DevApi.GetModelAsync(Ct)).SourceBrowserItemTitles);
            await CaptureAsync(app, "filter-append-03-next-page-unchanged");
        }
        finally { oldAppend.Release(); currentAppend.Release(); }
    }

    private sealed class ResponseGate
    {
        public TaskCompletionSource Entered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly TaskCompletionSource released = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public async Task HoldAsync(CancellationToken ct)
        {
            Entered.TrySetResult();
            await released.Task.WaitAsync(ct);
        }
        public void Release() => released.TrySetResult();
    }

    private static MockVideoServer NumberedServer(int count)
    {
        var server = NewServer();
        server.SourceItems.Clear();
        for (var i = 1; i <= count; i++)
            server.SourceItems.Add(new MockSourceItem { Id = 500 + i, Title = $"Eintrag {i:D2}", MediaSourceId = SourceId });
        return server;
    }

    private static async Task AssertVisibleAsync(AppInstance app, string id, bool visible)
    {
        var deadline = DateTime.UtcNow.AddSeconds(15);
        var lastTreeState = "noch kein Baum gelesen";
        while (DateTime.UtcNow < deadline)
        {
            var tree = await app.DevApi.GetTreeAsync(Ct);
            var nodes = FindAllByAutomationId(tree, id);
            var node = nodes.FirstOrDefault();
            lastTreeState = DescribeNodes(id, nodes);
            if (node?.IsVisible == visible) return;
            await Task.Delay(250, Ct);
        }
        var model = await app.DevApi.GetModelAsync(Ct);
        Assert.Fail($"{id} hat nicht die erwartete Sichtbarkeit {visible}. Letzter Baumbefund: {lastTreeState}. {DescribeSourceBrowser(model)}");
    }

    private static async Task AssertCurrentReopenedAsync(AppInstance app)
    {
        var model = await app.DevApi.GetModelAsync(Ct);
        Assert.Equal(["Neu Sitzung 01"], model.SourceBrowserItemTitles);
        Assert.Equal(["Alle", "Neugenre"], model.SourceBrowserGenreNames);
        await AssertVisibleAsync(app, "GenresCollection", true);
        await AssertVisibleAsync(app, "ErrorPanel", false);
        await AssertVisibleAsync(app, "InitialLoadingIndicator", false);
        await AssertUiTitlesAsync(app, "Neu Sitzung 01");
    }

    private static async Task AssertUiTitlesAsync(AppInstance app, params string[] expected)
    {
        var tree = await app.DevApi.GetTreeAsync(Ct);
        var nodes = FindAllByAutomationId(tree, "ItemsCollection");
        var collection = nodes.FirstOrDefault();
        if (collection?.IsVisible == true
            && collection.Items is not null
            && expected.All(title => collection.Items.Any(item => item.Text == title)))
        {
            return;
        }

        var model = await app.DevApi.GetModelAsync(Ct);
        Assert.Fail($"ItemsCollection enthält nicht alle erwarteten Titel [{string.Join(", ", expected)}]. Baumbefund: {DescribeNodes("ItemsCollection", nodes)}. {DescribeSourceBrowser(model)}");
    }

    private static List<DevApiTreeNode> FindAllByAutomationId(DevApiTreeNode node, string automationId)
    {
        var result = new List<DevApiTreeNode>();
        CollectByAutomationId(node, automationId, result);
        return result;
    }

    private static void CollectByAutomationId(DevApiTreeNode node, string automationId, List<DevApiTreeNode> result)
    {
        if (node.AutomationId == automationId)
        {
            result.Add(node);
        }

        foreach (var child in node.Children)
        {
            CollectByAutomationId(child, automationId, result);
        }
    }

    private static string DescribeNodes(string automationId, IReadOnlyList<DevApiTreeNode> nodes)
    {
        if (nodes.Count == 0)
        {
            return $"{automationId} fehlt im logischen Baum";
        }

        return $"{automationId} kommt {nodes.Count}x vor: " + string.Join(" | ", nodes.Select((node, index) =>
        {
            var items = node.Items is null
                ? "Items=null"
                : $"Items={node.Items.Count} [{string.Join(", ", node.Items.Take(8).Select(item => item.Text ?? "<null>"))}{(node.Items.Count > 8 ? ", …" : string.Empty)}]";
            var bounds = node.Bounds is null
                ? "Bounds=null"
                : $"Bounds={node.Bounds.X:0.#},{node.Bounds.Y:0.#} {node.Bounds.Width:0.#}x{node.Bounds.Height:0.#}";
            return $"#{index + 1} Typ={node.Type}, IsVisible={node.IsVisible}, {bounds}, {items}";
        }));
    }

    private static string DescribeSourceBrowser(DevApiModel model) =>
        "Browserzustand: " +
        $"SourceId={model.SourceBrowserSourceId}, Session={model.SourceBrowserSessionId}, " +
        $"Genre={model.SourceBrowserSelectedGenreId}, Titel={model.SourceBrowserItemTitles?.Count.ToString() ?? "null"}, " +
        $"Pending={model.SourceBrowserPendingItemsRequestId?.ToString() ?? "null"}, " +
        $"PendingPage={model.SourceBrowserPendingItemsPage?.ToString() ?? "null"}, " +
        $"PendingAppend={model.SourceBrowserPendingItemsAppend?.ToString() ?? "null"}, " +
        $"NextPage={model.SourceBrowserNextPage}, HasMore={model.SourceBrowserHasMore}, " +
        $"IsLoading={model.SourceBrowserIsLoading}, IsLoadingMore={model.SourceBrowserIsLoadingMore}, " +
        $"Attempted={model.SourceBrowserAttempted}, Error={model.SourceBrowserError ?? "null"}, " +
        $"Started={model.SourceResponseStartedRequestIds.Count}" +
        $"(PendingGestartet={model.SourceBrowserPendingItemsRequestId is Guid startedId && model.SourceResponseStartedRequestIds.Contains(startedId)}), " +
        $"Completed={model.SourceResponseCompletedRequestIds.Count}" +
        $"(PendingAbgeschlossen={model.SourceBrowserPendingItemsRequestId is Guid completedId && model.SourceResponseCompletedRequestIds.Contains(completedId)})";

    private static MockVideoServer NewServer()
    {
        var server = new MockVideoServer("AAAAAA", "e2e-device-issue113", "e2e@example.test", "e2e-pass");
        server.Sources.Add(new MockSource { Id = SourceId, Name = "Filme" });
        server.SourceGenres[SourceId] = [new() { Id = 4, Name = "Action" }, new() { Id = 8, Name = "Abenteuer" }];
        foreach (var (prefix, genre, count) in new[] { ("Action", 4L, 48), ("Abenteuer", 8L, 48), ("Neutral", 0L, 18) })
        {
            for (var i = 1; i <= count; i++)
            {
                server.SourceItems.Add(new MockSourceItem
                {
                    Id = 500 + server.SourceItems.Count,
                    Title = $"{prefix} {(genre != 0 && i <= 9 ? "Stern" : "Film")} {i:D2}",
                    MediaSourceId = SourceId,
                    GenreIds = { genre }
                });
            }
        }
        return server;
    }

    private static async Task OpenAsync(AppInstance app, MockVideoServer server)
    {
        await ConnectToPairingRequiredAsync(app, server);
        await PairAsync(app, server);
        await LoginAsync(app, server);
        app.Ui.OpenFlyoutItem("Filme");
    }

    private static async Task<DevApiModel> WaitItemsAsync(
        AppInstance app,
        Func<DevApiModel, bool> predicate,
        MockVideoServer? server = null)
    {
        try
        {
            return await app.DevApi.WaitForModelAsync(
                m => m.SourceBrowserSourceId == SourceId && predicate(m),
                TimeSpan.FromSeconds(30), "Issue113 named results", Ct);
        }
        catch (TimeoutException ex) when (server is not null)
        {
            throw new TimeoutException(ex.Message + " " + DescribeSourceItemRequests(server), ex);
        }
    }

    private static string DescribeSourceItemRequests(MockVideoServer server)
    {
        string[] requests;
        lock (server.SourceItemRequests)
        {
            requests = [.. server.SourceItemRequests];
        }

        return $"Quellen-Item-Abrufe in Empfangsreihenfolge ({requests.Length}): " +
            string.Join(" | ", requests.Select((path, index) => $"{index + 1}:{path}"));
    }

    private static async Task ScrollUntilAsync(AppInstance app, int count)
    {
        for (var attempt = 0; attempt < 30; attempt++)
        {
            app.Ui.ScrollToEnd("ItemsCollection");
            if ((await app.DevApi.GetModelAsync(Ct)).SourceBrowserItemTitles?.Count == count) return;
            await Task.Delay(750, Ct);
        }
        await CaptureAsync(app, "flow-scroll-timeout");
        await WaitItemsAsync(app, m => m.SourceBrowserItemTitles?.Count == count);
    }

    private static async Task CaptureAsync(AppInstance app, string name)
    {
        Directory.CreateDirectory(Evidence);
        await Task.Delay(750, Ct);
        app.Ui.CaptureWindow(Path.Combine(Evidence, name + ".png"));
        var model = await app.DevApi.GetModelAsync(Ct);
        File.WriteAllText(Path.Combine(Evidence, name + ".json"), JsonSerializer.Serialize(new
        {
            model.SourceBrowserSelectedGenreId,
            model.SourceBrowserSearchText,
            model.SourceBrowserItemTitles,
            model.SourceBrowserSessionId,
            model.SourceBrowserPendingItemsRequestId,
            model.SourceBrowserPendingItemsPage,
            model.SourceBrowserPendingItemsAppend,
            model.SourceBrowserNextPage,
            model.SourceBrowserHasMore,
            model.SourceBrowserIsLoading,
            model.SourceBrowserIsLoadingMore,
            model.SourceBrowserAttempted,
            model.SourceBrowserError,
            processAlive = !app.Process.HasExited,
            recordedAtUtc = DateTime.UtcNow
        }));
    }
}
