#if DEBUG || DEV_API
using VideoPlayer.Mvu;
using VideoPlayer.Mvu.DevApi;

namespace VideoPlayer.Maui.Tests;

/// <summary>Prüft Korrelation und tatsächlichen Verarbeitungsabschluss ohne UI oder Modellmutation zur Diagnose.</summary>
public sealed class SourceResponseDiagnosticsTests_Completion
{
    /// <summary>Ein gehaltener Altfehler erzeugt erst nach abgeschlossenem MVU-Zyklus einen Beleg.</summary>
    /// <param name="acceptOldFailure">Negativkontrolle: der ersetzte Reducer übernimmt den Altfehler absichtlich.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ObserveAsync_DelayedOldFailure_ReportsAfterHostCompletion(bool acceptOldFailure)
    {
        var ct = TestContext.Current.CancellationToken;
        var selected = AppUpdate.Update(new AppModel { ConnectionState = ConnectionState.Connected },
            new SourceSelectedMessage(new SourceItem { Id = 41, Name = "Filme" }));
        var old = Assert.Single(selected.Effects.OfType<LoadSourceItemsEffect>());
        var current = AppUpdate.Update(selected.Model, new SourceGenreSelectedMessage(8)).Model;
        var host = new MvuHost(new NoEffects(), (model, message) => message is SourceItemsLoadedMessage response
            ? AppUpdate.Update(model, acceptOldFailure ? response with { RequestId = model.SourceBrowser.PendingItemsRequestId!.Value } : response)
            : new AppTransition(current, []));
        await host.DispatchAsync(new NavigatedMessage(AppPage.Home), ct);
        var before = host.Model;
        var diagnostics = new SourceResponseDiagnostics();
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var processing = diagnostics.ObserveAsync(old.RequestId, async () =>
        {
            entered.TrySetResult();
            await release.Task.WaitAsync(ct);
            await host.DispatchAsync(new SourceItemsLoadedMessage(41, 0, [], false, false, "Alter Fehler", old.RequestId), ct);
        });
        try
        {
            await entered.Task.WaitAsync(ct);
            AssertCurrentLoad(before, host.Model);
            Assert.False(processing.IsCompleted);
            Assert.DoesNotContain(old.RequestId, diagnostics.Snapshot());
            release.TrySetResult();
            await processing;
            Assert.Contains(old.RequestId, diagnostics.Snapshot());
            if (acceptOldFailure)
                Assert.NotNull(Record.Exception(() => AssertCurrentLoad(before, host.Model)));
            else
                AssertCurrentLoad(before, host.Model);
        }
        finally { release.TrySetResult(); }
    }

    /// <summary>Fehlgeschlagene oder abgebrochene App-Verarbeitung wird nicht als Abschluss vermerkt.</summary>
    [Fact]
    public async Task ObserveAsync_FailedProcessing_DoesNotPublishCompletion()
    {
        var diagnostics = new SourceResponseDiagnostics();
        var id = Guid.NewGuid();

        await Assert.ThrowsAsync<InvalidOperationException>(() => diagnostics.ObserveAsync(id,
            () => Task.FromException(new InvalidOperationException("Verarbeitung fehlgeschlagen"))));

        Assert.Empty(diagnostics.Snapshot());
    }

    /// <summary>Der Abschluss wartet auch auf die nach dem Reducer ausgeführten Effekte des Hosts.</summary>
    [Fact]
    public async Task ObserveAsync_HostStillExecutingEffect_DoesNotPublishEarly()
    {
        var ct = TestContext.Current.CancellationToken;
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var host = new MvuHost(new HeldEffect(entered, release), (model, _) =>
            new AppTransition(model, [new NavigateToPageEffect(AppPage.Home)]));
        var diagnostics = new SourceResponseDiagnostics();
        var id = Guid.NewGuid();
        var processing = diagnostics.ObserveAsync(id,
            () => host.DispatchAsync(new NavigatedMessage(AppPage.Home), ct));
        try
        {
            await entered.Task.WaitAsync(ct);
            Assert.False(processing.IsCompleted);
            Assert.Empty(diagnostics.Snapshot());
            release.TrySetResult();
            await processing;
            Assert.Equal([id], diagnostics.Snapshot());
        }
        finally { release.TrySetResult(); }
    }

    /// <summary>Alte Genre-Erfolge und Alle-Fallbacks werden ohne Änderung des Modells vollständig beobachtet.</summary>
    /// <param name="fallback">Die alte Antwort enthält nur den Alle-Fallback.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ObserveAsync_DiscardedGenreResponse_RecordsCompletionWithoutChangingModel(bool fallback)
    {
        var ct = TestContext.Current.CancellationToken;
        var first = AppUpdate.Update(new AppModel { ConnectionState = ConnectionState.Connected },
            new SourceSelectedMessage(new SourceItem { Id = 41, Name = "Filme" }));
        var old = Assert.Single(first.Effects.OfType<LoadSourceGenresEffect>());
        var reopened = AppUpdate.Update(first.Model, new SourceSelectedMessage(new SourceItem { Id = 41, Name = "Filme" }));
        var current = Assert.Single(reopened.Effects.OfType<LoadSourceGenresEffect>());
        var loaded = AppUpdate.Update(reopened.Model, new SourceGenresLoadedMessage(41,
            [new SourceGenreItem { Id = 8, Name = "Neugenre" }], current.RequestId)).Model;
        var host = new MvuHost(new NoEffects(), (model, message) => message is SourceGenresLoadedMessage
            ? AppUpdate.Update(model, message) : new AppTransition(loaded, []));
        await host.DispatchAsync(new NavigatedMessage(AppPage.Home), ct);
        var diagnostics = new SourceResponseDiagnostics();

        await diagnostics.ObserveAsync(old.RequestId, () => host.DispatchAsync(new SourceGenresLoadedMessage(41,
            [new SourceGenreItem { Id = fallback ? 0 : 4, Name = fallback ? "Alle" : "Altgenre" }], old.RequestId), ct));

        Assert.Same(loaded, host.Model);
        Assert.Equal([old.RequestId], diagnostics.Snapshot());
    }

    /// <summary>Der Verlauf bleibt auf 128 Einträge begrenzt und gibt unabhängige Kopien zurück.</summary>
    [Fact]
    public async Task ObserveAsync_ManyCompletions_KeepsBoundedIndependentSnapshot()
    {
        var diagnostics = new SourceResponseDiagnostics();
        var ids = Enumerable.Range(0, 130).Select(_ => Guid.NewGuid()).ToArray();
        foreach (var id in ids) await diagnostics.ObserveAsync(id, () => Task.CompletedTask);

        var snapshot = diagnostics.Snapshot();
        await diagnostics.ObserveAsync(Guid.NewGuid(), () => Task.CompletedTask);

        Assert.Equal(ids.Skip(2), snapshot);
        Assert.Equal(128, diagnostics.Snapshot().Count);
    }

    /// <summary>Der Startverlauf bleibt auf 128 Einträge begrenzt und vom Abschlussverlauf getrennt.</summary>
    [Fact]
    public async Task ObserveStarted_ManyStarts_KeepsBoundedIndependentSnapshot()
    {
        var diagnostics = new SourceResponseDiagnostics();
        var ids = Enumerable.Range(0, 130).Select(_ => Guid.NewGuid()).ToArray();
        foreach (var id in ids) diagnostics.ObserveStarted(id);
        await diagnostics.ObserveAsync(ids[0], () => Task.CompletedTask);

        var snapshot = diagnostics.SnapshotStarted();

        Assert.Equal(ids.Skip(2), snapshot);
        Assert.Equal([ids[0]], diagnostics.Snapshot());
    }

    /// <summary>Ein während des Modelllesens eintreffender Start wird erst im nächsten Snapshot veröffentlicht.</summary>
    [Fact]
    public void Capture_StartWhileReadingModel_CannotPairItWithEarlierModel()
    {
        var diagnostics = new SourceResponseDiagnostics();
        var id = Guid.NewGuid();

        var snapshot = diagnostics.Capture(() =>
        {
            diagnostics.ObserveStarted(id);
            return new AppModel();
        });

        Assert.Empty(snapshot.SourceResponseStartedRequestIds);
        Assert.Equal([id], diagnostics.Capture(() => new AppModel()).SourceResponseStartedRequestIds);
    }

    /// <summary>Ein während des Modelllesens eintreffender Abschluss wird erst im nächsten Snapshot veröffentlicht.</summary>
    [Fact]
    public void Capture_CompletionWhileReadingModel_CannotPairItWithEarlierModel()
    {
        var diagnostics = new SourceResponseDiagnostics();
        var id = Guid.NewGuid();
        var earlier = new AppModel();

        var snapshot = diagnostics.Capture(() =>
        {
            var finished = diagnostics.ObserveAsync(id, () => Task.CompletedTask);
            Assert.True(finished.IsCompletedSuccessfully);
            return earlier;
        });

        Assert.Empty(snapshot.SourceResponseCompletedRequestIds);
        Assert.Equal([id], diagnostics.Capture(() => new AppModel()).SourceResponseCompletedRequestIds);
    }

    private static void AssertCurrentLoad(AppModel expected, AppModel actual)
    {
        Assert.True(actual.SourceBrowser.IsLoading);
        Assert.Null(actual.SourceBrowser.Error);
        Assert.Same(expected, actual);
    }

    private sealed class NoEffects : IAppEffectHandler
    {
        public Task HandleAsync(AppEffect effect, CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class HeldEffect(TaskCompletionSource entered, TaskCompletionSource release) : IAppEffectHandler
    {
        public async Task HandleAsync(AppEffect effect, CancellationToken cancellationToken = default)
        {
            entered.TrySetResult();
            await release.Task.WaitAsync(cancellationToken);
        }
    }
}
#endif
