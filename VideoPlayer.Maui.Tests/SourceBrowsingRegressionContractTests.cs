using System.Xml.Linq;
using VideoPlayer.Maui.Tests.Stubs;

namespace VideoPlayer.Maui.Tests;

/// <summary>Prüft Sichtbarkeitsselektoren und Abschlusszäune der Quellen-E2E-Tests.</summary>
public sealed class SourceBrowsingRegressionContractTests
{
    private static readonly string Root = RepositoryRoot.Find();
    private static string Regression => File.ReadAllText(Path.Combine(Root,
        "VideoPlayer.E2E.Tests", "Tests", "SourceBrowsingRegressionTests.cs"));

    /// <summary>Die Wiederöffnung trennt Items von beiden Genre-Antwortarten.</summary>
    [Fact]
    public void Reopen_SeparatesSerialItemsAndGenreCases()
    {
        var source = Regression;
        Assert.Contains("[InlineData(\"items\", false)]", source, StringComparison.Ordinal);
        Assert.Contains("[InlineData(\"genres\", false)]", source, StringComparison.Ordinal);
        Assert.Contains("[InlineData(\"genres\", true)]", source, StringComparison.Ordinal);
        Assert.DoesNotContain("Task.WhenAll(oldItems.Entered.Task, oldGenres.Entered.Task)", source, StringComparison.Ordinal);
        Assert.Contains("var firstGate = oldResponseKind == \"items\" ? oldItems : oldGenres", source, StringComparison.Ordinal);
        var release = source.IndexOf("oldGenres.Release();", StringComparison.Ordinal);
        Assert.True(source.IndexOf("await oldItems.Entered.Task", release, StringComparison.Ordinal) > release);
    }

    /// <summary>Alle negativen Altantwortprüfungen warten auf eine korrelierte App-Verarbeitung.</summary>
    /// <param name="start">Beginn des zu prüfenden Quelltextausschnitts.</param>
    /// <param name="end">Ende des zu prüfenden Quelltextausschnitts.</param>
    [Theory]
    [InlineData("Filme_LateResponses_DoNotRestorePreviousResults", "LateFailure_DuringCurrentLoad_KeepsCurrentState")]
    [InlineData("LateFailure_DuringCurrentLoad_KeepsCurrentState", "ReopenSameSource_IgnoresOldItemsAndGenres")]
    [InlineData("ReopenSameSource_IgnoresOldItemsAndGenres", "InitialLoadRetry_ShowsCurrentResults")]
    [InlineData("FilterChanged_IgnoresOldAppend", "private sealed class ResponseGate")]
    public void OldResponseAssertions_AwaitCorrelatedCompletion(string start, string end)
    {
        var source = Regression;
        var method = source[source.IndexOf(start, StringComparison.Ordinal)..source.IndexOf(end, StringComparison.Ordinal)];
        Assert.Contains("WaitForSourceResponseAsync(oldRequestId", method, StringComparison.Ordinal);
        Assert.DoesNotContain("await old.Delivered", method, StringComparison.Ordinal);
        Assert.DoesNotContain("await oldAppend.Delivered", method, StringComparison.Ordinal);
        Assert.DoesNotContain("await delivered.Task", method, StringComparison.Ordinal);
    }

    /// <summary>Der App-Zaun umfasst den tatsächlichen MainThread-Dispatch und ist Debug-begrenzt.</summary>
    [Fact]
    public void CompletionFence_ObservesActualHostCompletionOnlyInsideDebugBlock()
    {
        var source = File.ReadAllText(Path.Combine(Root, "VideoPlayer.Maui", "Services", "ShellAppEffectHandler.cs"));
        var method = source[source.IndexOf("private async Task DispatchMessageAsync", StringComparison.Ordinal)
            ..source.IndexOf("private async Task AttemptAutoLoginAsync", StringComparison.Ordinal)];
        var start = method.IndexOf("#if DEBUG || DEV_API", StringComparison.Ordinal);
        Assert.True(start >= 0);
        var block = method[start..method.IndexOf("#endif", start, StringComparison.Ordinal)];
        Assert.Contains("SourceItemsLoadedMessage items => items.RequestId", block, StringComparison.Ordinal);
        Assert.Contains("SourceGenresLoadedMessage genres => genres.RequestId", block, StringComparison.Ordinal);
        Assert.Contains("await VideoPlayer.Mvu.DevApi.SourceResponseDiagnostics.Shared.ObserveAsync", block, StringComparison.Ordinal);
        Assert.Contains("() => MainThread.InvokeOnMainThreadAsync(() => host.DispatchAsync(message))", block, StringComparison.Ordinal);
        Assert.DoesNotContain("SourceResponseDiagnostics", method[(method.IndexOf("#endif", start, StringComparison.Ordinal) + 6)..], StringComparison.Ordinal);
    }

    /// <summary>Die Debug-Startliste wird am tatsächlichen Beginn beider Quellenabruf-Handler ohne Release-Auswirkung vermerkt.</summary>
    [Fact]
    public void StartJournal_ObservesActualSourceEffectEntryOnlyInsideDebugBlock()
    {
        var source = File.ReadAllText(Path.Combine(Root, "VideoPlayer.Maui", "Services", "ShellAppEffectHandler.cs"));
        foreach (var (method, request) in new[]
        {
            ("private async Task LoadSourceGenresAsync", "genres.RequestId"),
            ("private async Task LoadSourceItemsAsync", "items.RequestId")
        })
        {
            var start = source.IndexOf(method, StringComparison.Ordinal);
            Assert.True(start >= 0, method);
            var bodyEnd = source.IndexOf("\n    private async Task", start + method.Length, StringComparison.Ordinal);
            var body = source[start..bodyEnd];
            var observe = body.IndexOf($"SourceResponseDiagnostics.Shared.ObserveStarted({request})", StringComparison.Ordinal);
            var service = body.IndexOf("GetRequiredService<SourceBrowserService>", StringComparison.Ordinal);
            Assert.True(observe >= 0, method);
            Assert.True(service > observe, method);
            Assert.Contains("#if DEBUG || DEV_API", body[..observe], StringComparison.Ordinal);
        }
    }

    /// <summary>Die echte API-Verdrahtung liest die Abschlussliste vor dem aktuellen Modell.</summary>
    [Fact]
    public void CompletionSnapshot_UsesOrderedReadInAppAdapter()
    {
        var source = File.ReadAllText(Path.Combine(Root, "VideoPlayer.Maui", "DevApi", "DevApiService.cs"));
        Assert.Contains("SourceResponseDiagnostics.Shared.Capture(() => mvuHost.Model)", source, StringComparison.Ordinal);
    }

#if !DEBUG && !DEV_API
    /// <summary>Die tatsächlich gebaute normale Release-Assembly enthält weder Diagnosezaun noch Developer-Snapshot.</summary>
    [Fact]
    public void ReleaseAssembly_ExcludesSourceResponseDiagnostics()
    {
        Assert.Null(typeof(VideoPlayer.Mvu.AppModel).Assembly.GetType("VideoPlayer.Mvu.DevApi.SourceResponseDiagnostics"));
        Assert.Null(typeof(VideoPlayer.Mvu.AppModel).Assembly.GetType("VideoPlayer.Mvu.DevApi.DevApiModelSnapshot"));
    }
#endif

    /// <summary>Der Footer-Ladezustand wird zustandsgesteuert im Seitencode statt über eine Footer-Bindung synchronisiert.</summary>
    [Fact]
    public void SourceOverview_FooterLoading_IsSynchronizedImperatively()
    {
        var page = XDocument.Load(Path.Combine(Root, "VideoPlayer.Maui", "Pages", "SourceOverviewPage.xaml"));
        var indicator = Assert.Single(page.Descendants(), e => (string?)e.Attribute("AutomationId") == "FooterLoadingIndicator");
        Assert.Equal("False", (string?)indicator.Attribute("IsVisible"));
        Assert.Equal("False", (string?)indicator.Attribute("IsRunning"));

        var codeBehind = File.ReadAllText(Path.Combine(Root, "VideoPlayer.Maui", "Pages", "SourceOverviewPage.xaml.cs"));
        Assert.Contains("FooterLoadingIndicator.IsVisible = browser.IsLoadingMore", codeBehind, StringComparison.Ordinal);
        Assert.Contains("FooterLoadingIndicator.IsRunning = browser.IsLoadingMore", codeBehind, StringComparison.Ordinal);
    }

    /// <summary>Nach einem Append-Fehler wird die Endschwelle erst nach einer erneuten Scrollbewegung wieder scharf.</summary>
    [Fact]
    public void SourceOverview_AppendFailureThreshold_RearmsOnlyAfterScroll()
    {
        var page = XDocument.Load(Path.Combine(Root, "VideoPlayer.Maui", "Pages", "SourceOverviewPage.xaml"));
        var items = Assert.Single(page.Descendants(), e => (string?)e.Attribute("AutomationId") == "ItemsCollection");
        Assert.Equal("OnItemsScrolled", (string?)items.Attribute("Scrolled"));
        Assert.Equal("KeepScrollOffset", (string?)items.Attribute("ItemsUpdatingScrollMode"));

        var codeBehind = File.ReadAllText(Path.Combine(Root, "VideoPlayer.Maui", "Pages", "SourceOverviewPage.xaml.cs"));
        Assert.Contains("if (browser.AppendFailed", codeBehind, StringComparison.Ordinal);
        Assert.Contains("appendRetrySuppressed = true", codeBehind, StringComparison.Ordinal);
        Assert.Contains("Math.Abs(e.VerticalOffset - appendSuppressionOffset) > rearmDistance", codeBehind, StringComparison.Ordinal);
        Assert.Contains("if (!appendRetrySuppressed)", codeBehind, StringComparison.Ordinal);
        Assert.Contains("appendRetryRearmed = true", codeBehind, StringComparison.Ordinal);
    }

    /// <summary>Jeder Sichtbarkeitsselektor muss genau sein Steuerelement auf der Quellenseite erreichen.</summary>
    /// <param name="id">Erwartete AutomationId des Steuerelements.</param>
    /// <param name="controlType">Erwarteter XAML-Elementtyp des Steuerelements.</param>
    [Theory]
    [InlineData("InitialLoadingIndicator", "ActivityIndicator")]
    [InlineData("ErrorPanel", "VerticalStackLayout")]
    [InlineData("FooterLoadingIndicator", "ActivityIndicator")]
    public void SourceOverview_VisibilitySelector_FindsUniqueControl(string id, string controlType)
    {
        var page = XDocument.Load(Path.Combine(Root, "VideoPlayer.Maui", "Pages", "SourceOverviewPage.xaml"));
        XNamespace x = "http://schemas.microsoft.com/winfx/2009/xaml";

        var control = Assert.Single(page.Descendants(), e => (string?)e.Attribute("AutomationId") == id);

        Assert.Equal(controlType, control.Name.LocalName);
        Assert.Equal(id, (string?)control.Attribute(x + "Name"));
    }
}
