using VideoPlayer.Mvu;

namespace VideoPlayer.Maui.Tests;

/// <summary>Prüft die Reihenfolge asynchroner Quellenantworten.</summary>
public class AppUpdateTests_SourceResponseOrder
{
    private static AppModel Connected() => new()
    {
        ConnectionState = ConnectionState.Connected,
        IsStartupRunning = false
    };

    private static SourceMediaItem Item(long id) => new()
    {
        Id = id,
        Title = $"Eintrag {id}",
        MediaType = "moviecollection"
    };

    /// <summary>Ein überholter Filterabruf darf aktuelle Treffer nicht ersetzen.</summary>
    [Fact]
    public void UpdateSourceItemsLoaded_GenreAndSearchChanged_LateResponseRestoresOldResults()
    {
        var selected = AppUpdate.Update(Connected(), new SourceSelectedMessage(new SourceItem { Id = 5, Name = "Filme" }));
        var action = AppUpdate.Update(selected.Model, new SourceGenreSelectedMessage(4));
        var searched = AppUpdate.Update(action.Model, new SourceSearchSubmittedMessage("Stern"));
        var adventure = AppUpdate.Update(searched.Model, new SourceGenreSelectedMessage(8));
        var oldRequest = Assert.IsType<LoadSourceItemsEffect>(Assert.Single(action.Effects));
        var currentRequest = Assert.IsType<LoadSourceItemsEffect>(Assert.Single(adventure.Effects));
        var current = AppUpdate.Update(adventure.Model,
            new SourceItemsLoadedMessage(5, 0, [Item(8)], false, false, null, currentRequest.RequestId));

        var late = AppUpdate.Update(current.Model,
            new SourceItemsLoadedMessage(5, 0, [Item(4)], false, false, null, oldRequest.RequestId));

        Assert.Equal(8, Assert.Single(late.Model.SourceBrowser.Items).Id);
    }

    /// <summary>Ein alter Fehler darf den aktuellen Ladevorgang nicht beenden.</summary>
    [Fact]
    public void UpdateSourceItemsLoaded_OldFailureDuringCurrentLoad_KeepsSpinnerAndError()
    {
        var selected = AppUpdate.Update(Connected(), new SourceSelectedMessage(new SourceItem { Id = 5, Name = "Filme" }));
        var action = AppUpdate.Update(selected.Model, new SourceGenreSelectedMessage(4));
        var adventure = AppUpdate.Update(action.Model, new SourceGenreSelectedMessage(8));
        var oldRequest = Assert.IsType<LoadSourceItemsEffect>(Assert.Single(action.Effects));

        var late = AppUpdate.Update(adventure.Model,
            new SourceItemsLoadedMessage(5, 0, [], false, false, "Alter Fehler", oldRequest.RequestId));

        Assert.True(late.Model.SourceBrowser.IsLoading);
        Assert.Null(late.Model.SourceBrowser.Error);
    }

    /// <summary>Alte Genres dürfen eine erneut geöffnete Quelle nicht verändern.</summary>
    [Fact]
    public void UpdateSourceGenresLoaded_ReopenedSameSource_OldGenresDoNotReplaceCurrent()
    {
        var first = AppUpdate.Update(Connected(), new SourceSelectedMessage(new SourceItem { Id = 5, Name = "Filme" }));
        var second = AppUpdate.Update(first.Model, new SourceSelectedMessage(new SourceItem { Id = 5, Name = "Filme" }));
        var oldRequest = Assert.IsType<LoadSourceGenresEffect>(first.Effects[1]);
        var currentRequest = Assert.IsType<LoadSourceGenresEffect>(second.Effects[1]);
        var current = AppUpdate.Update(second.Model,
            new SourceGenresLoadedMessage(5, [new SourceGenreItem { Id = 8, Name = "Neu" }], currentRequest.RequestId));

        var late = AppUpdate.Update(current.Model,
            new SourceGenresLoadedMessage(5, [new SourceGenreItem { Id = 4, Name = "Alt" }], oldRequest.RequestId));

        Assert.Equal("Neu", Assert.Single(late.Model.SourceBrowser.Genres).Name);
    }

    /// <summary>Eine fremde Kennung darf einen erwarteten Seitenabruf nicht verändern.</summary>
    /// <param name="append">Gibt an, ob ein Append- statt eines Ersetzungsabrufs aussteht.</param>
    /// <param name="page">Seite der verspäteten Altantwort.</param>
    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 1)]
    public void UpdateSourceItemsLoaded_OldFailureDuringReplaceOrAppend_KeepsPendingState(bool append, int page)
    {
        var selected = AppUpdate.Update(Connected(), new SourceSelectedMessage(new SourceItem { Id = 5, Name = "Filme" }));
        var oldRequest = Assert.Single(selected.Effects.OfType<LoadSourceItemsEffect>());
        var loaded = AppUpdate.Update(selected.Model,
            new SourceItemsLoadedMessage(5, 0, [Item(1)], true, false, null, oldRequest.RequestId));
        var pending = append
            ? AppUpdate.Update(loaded.Model, new SourceItemsNextPageRequestedMessage())
            : AppUpdate.Update(loaded.Model, new SourceGenreSelectedMessage(8));
        var model = pending.Model;

        var late = AppUpdate.Update(model,
            new SourceItemsLoadedMessage(5, page, [], false, append, "Alter Fehler", oldRequest.RequestId));

        Assert.Same(model, late.Model);
        Assert.Empty(late.Effects);
    }

    /// <summary>Ein überholter Anhang derselben Seite bleibt wirkungslos.</summary>
    [Fact]
    public void UpdateSourceItemsLoaded_OldAppendForSamePage_DoesNotMixItems()
    {
        var selected = AppUpdate.Update(Connected(), new SourceSelectedMessage(new SourceItem { Id = 5, Name = "Filme" }));
        var firstRequest = Assert.IsType<LoadSourceItemsEffect>(selected.Effects[2]);
        var loaded = AppUpdate.Update(selected.Model,
            new SourceItemsLoadedMessage(5, 0, [Item(1)], true, false, null, firstRequest.RequestId));
        var oldAppend = AppUpdate.Update(loaded.Model, new SourceItemsNextPageRequestedMessage());
        var oldRequest = Assert.IsType<LoadSourceItemsEffect>(Assert.Single(oldAppend.Effects));
        var changed = AppUpdate.Update(oldAppend.Model, new SourceGenreSelectedMessage(8));
        var changedRequest = Assert.IsType<LoadSourceItemsEffect>(Assert.Single(changed.Effects));
        var current = AppUpdate.Update(changed.Model,
            new SourceItemsLoadedMessage(5, 0, [Item(8)], true, false, null, changedRequest.RequestId));
        var newAppend = AppUpdate.Update(current.Model, new SourceItemsNextPageRequestedMessage());

        var late = AppUpdate.Update(newAppend.Model,
            new SourceItemsLoadedMessage(5, 1, [Item(2)], false, true, null, oldRequest.RequestId));

        Assert.Same(newAppend.Model, late.Model);
    }

    /// <summary>Ein zweites Ergebnis desselben Versuchs verändert die Liste nicht.</summary>
    [Fact]
    public void UpdateSourceItemsLoaded_DuplicateSuccess_IsIgnored()
    {
        var selected = AppUpdate.Update(Connected(), new SourceSelectedMessage(new SourceItem { Id = 5, Name = "Filme" }));
        var request = Assert.IsType<LoadSourceItemsEffect>(selected.Effects[2]);
        var result = new SourceItemsLoadedMessage(5, 0, [Item(1)], false, false, null, request.RequestId);
        var first = AppUpdate.Update(selected.Model, result);

        var duplicate = AppUpdate.Update(first.Model, result);

        Assert.Same(first.Model, duplicate.Model);
    }

    /// <summary>Ein zweites Genreergebnis desselben Versuchs verändert die Leiste nicht.</summary>
    [Fact]
    public void UpdateSourceGenresLoaded_DuplicateFallback_IsIgnored()
    {
        var selected = AppUpdate.Update(Connected(), new SourceSelectedMessage(new SourceItem { Id = 5, Name = "Filme" }));
        var request = Assert.IsType<LoadSourceGenresEffect>(selected.Effects[1]);
        var first = AppUpdate.Update(selected.Model,
            new SourceGenresLoadedMessage(5, [new SourceGenreItem { Id = 0, Name = "Alle" }], request.RequestId));

        var duplicate = AppUpdate.Update(first.Model,
            new SourceGenresLoadedMessage(5, [new SourceGenreItem { Id = 8, Name = "Alt" }], request.RequestId));

        Assert.Same(first.Model, duplicate.Model);
    }

    /// <summary>Ein Retry erhält eine neue Kennung und nimmt dessen Antwort an.</summary>
    [Fact]
    public void UpdateSourceItemsLoaded_InitialRetry_AcceptsOnlyNewAttempt()
    {
        var selected = AppUpdate.Update(Connected(), new SourceSelectedMessage(new SourceItem { Id = 5, Name = "Filme" }));
        var oldRequest = Assert.IsType<LoadSourceItemsEffect>(selected.Effects[2]);
        var failed = AppUpdate.Update(selected.Model,
            new SourceItemsLoadedMessage(5, 0, [], false, false, "Fehler", oldRequest.RequestId));
        var retry = AppUpdate.Update(failed.Model, new SourceItemsRetryRequestedMessage());
        var newRequest = Assert.IsType<LoadSourceItemsEffect>(Assert.Single(retry.Effects));
        var late = AppUpdate.Update(retry.Model,
            new SourceItemsLoadedMessage(5, 0, [Item(1)], false, false, null, oldRequest.RequestId));
        var current = AppUpdate.Update(late.Model,
            new SourceItemsLoadedMessage(5, 0, [Item(8)], false, false, null, newRequest.RequestId));

        Assert.Equal(8, Assert.Single(current.Model.SourceBrowser.Items).Id);
        Assert.NotEqual(oldRequest.RequestId, newRequest.RequestId);
    }

    /// <summary>Ein Appendfehler lässt Seite und Bestand für einen neuen Versuch stehen.</summary>
    [Fact]
    public void UpdateSourceItemsLoaded_AppendRetry_AppendsCurrentPageOnce()
    {
        var selected = AppUpdate.Update(Connected(), new SourceSelectedMessage(new SourceItem { Id = 5, Name = "Filme" }));
        var initial = Assert.IsType<LoadSourceItemsEffect>(selected.Effects[2]);
        var loaded = AppUpdate.Update(selected.Model,
            new SourceItemsLoadedMessage(5, 0, [Item(1)], true, false, null, initial.RequestId));
        var append = AppUpdate.Update(loaded.Model, new SourceItemsNextPageRequestedMessage());
        var oldRequest = Assert.IsType<LoadSourceItemsEffect>(Assert.Single(append.Effects));
        var failed = AppUpdate.Update(append.Model,
            new SourceItemsLoadedMessage(5, 1, [], false, true, "Fehler", oldRequest.RequestId));
        Assert.True(failed.Model.SourceBrowser.AppendFailed);
        var retry = AppUpdate.Update(failed.Model, new SourceItemsRetryRequestedMessage());
        Assert.False(retry.Model.SourceBrowser.AppendFailed);
        var newRequest = Assert.IsType<LoadSourceItemsEffect>(Assert.Single(retry.Effects));
        var late = AppUpdate.Update(retry.Model,
            new SourceItemsLoadedMessage(5, 1, [Item(9)], false, true, null, oldRequest.RequestId));
        Assert.Same(retry.Model, late.Model);
        Assert.Empty(late.Effects);
        var current = AppUpdate.Update(late.Model,
            new SourceItemsLoadedMessage(5, 1, [Item(2)], false, true, null, newRequest.RequestId));

        Assert.Equal([1L, 2L], current.Model.SourceBrowser.Items.Select(i => i.Id));
        Assert.False(current.Model.SourceBrowser.AppendFailed);
        Assert.Equal(2, current.Model.SourceBrowser.NextPage);
        Assert.NotEqual(oldRequest.RequestId, newRequest.RequestId);
    }

    /// <summary>Der erneut gleiche Filter akzeptiert keine Antwort des früheren Versuchs.</summary>
    /// <param name="fails">Die alte Antwort enthält einen Fehler.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UpdateSourceItemsLoaded_FilterReturnsToOriginal_IgnoresOldAttempt(bool fails)
    {
        var selected = AppUpdate.Update(Connected(), new SourceSelectedMessage(new SourceItem { Id = 5, Name = "Filme" }));
        var first = AppUpdate.Update(selected.Model, new SourceGenreSelectedMessage(4));
        var changed = AppUpdate.Update(first.Model, new SourceGenreSelectedMessage(8));
        var returned = AppUpdate.Update(changed.Model, new SourceGenreSelectedMessage(4));
        var oldRequest = Assert.IsType<LoadSourceItemsEffect>(Assert.Single(first.Effects));
        var currentRequest = Assert.IsType<LoadSourceItemsEffect>(Assert.Single(returned.Effects));

        var late = AppUpdate.Update(returned.Model,
            new SourceItemsLoadedMessage(5, 0, [Item(4)], false, false, fails ? "Alter Fehler" : null, oldRequest.RequestId));

        Assert.Same(returned.Model, late.Model);
        Assert.Empty(late.Effects);
        Assert.NotEqual(oldRequest.RequestId, currentRequest.RequestId);
        var current = AppUpdate.Update(late.Model,
            new SourceItemsLoadedMessage(5, 0, [Item(8)], false, false, null, currentRequest.RequestId));
        Assert.Equal(8, Assert.Single(current.Model.SourceBrowser.Items).Id);
        Assert.False(current.Model.SourceBrowser.IsLoading);
    }

    /// <summary>Eine neue Quellensitzung verwirft alte Eintragsantworten.</summary>
    /// <param name="visitOtherSource">Zwischenzeitlich wird eine andere Quelle ausgewählt.</param>
    /// <param name="fails">Die alte Antwort enthält einen Fehler.</param>
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void UpdateSourceItemsLoaded_SourceReselected_IgnoresOldSession(bool visitOtherSource, bool fails)
    {
        var first = AppUpdate.Update(Connected(), new SourceSelectedMessage(new SourceItem { Id = 5, Name = "Filme" }));
        var previous = visitOtherSource
            ? AppUpdate.Update(first.Model, new SourceSelectedMessage(new SourceItem { Id = 6, Name = "Serien" })).Model
            : first.Model;
        var reopened = AppUpdate.Update(previous, new SourceSelectedMessage(new SourceItem { Id = 5, Name = "Filme" }));
        var oldRequest = Assert.Single(first.Effects.OfType<LoadSourceItemsEffect>());
        var currentRequest = Assert.Single(reopened.Effects.OfType<LoadSourceItemsEffect>());
        var current = AppUpdate.Update(reopened.Model,
            new SourceItemsLoadedMessage(5, 0, [Item(8)], true, false, null, currentRequest.RequestId));

        var late = AppUpdate.Update(current.Model,
            new SourceItemsLoadedMessage(5, 0, [Item(4)], false, false, fails ? "Alter Fehler" : null, oldRequest.RequestId));

        Assert.Same(current.Model, late.Model);
        Assert.Empty(late.Effects);
        Assert.NotEqual(first.Model.SourceBrowser.SessionId, reopened.Model.SourceBrowser.SessionId);
        Assert.NotEqual(oldRequest.RequestId, currentRequest.RequestId);
    }

    /// <summary>Ein Fehler nach verbrauchter Kennung bleibt wirkungslos.</summary>
    /// <param name="firstFails">Der angenommene erste Abschluss enthält bereits einen Fehler.</param>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UpdateSourceItemsLoaded_DuplicateFailureAfterConsumedAttempt_IsIgnored(bool firstFails)
    {
        var selected = AppUpdate.Update(Connected(), new SourceSelectedMessage(new SourceItem { Id = 5, Name = "Filme" }));
        var request = Assert.Single(selected.Effects.OfType<LoadSourceItemsEffect>());
        var completed = AppUpdate.Update(selected.Model,
            new SourceItemsLoadedMessage(5, 0, [Item(1)], false, false, firstFails ? "Erster Fehler" : null, request.RequestId));

        var duplicate = AppUpdate.Update(completed.Model,
            new SourceItemsLoadedMessage(5, 0, [], false, false, "Duplikatfehler", request.RequestId));

        Assert.Same(completed.Model, duplicate.Model);
        Assert.Empty(duplicate.Effects);
    }

    /// <summary>Eine gültige leere Eintragsantwort beendet das Laden und zeigt den Leerzustand.</summary>
    [Fact]
    public void UpdateSourceItemsLoaded_CurrentEmptyResponse_ShowsEmptyState()
    {
        var selected = AppUpdate.Update(Connected(), new SourceSelectedMessage(new SourceItem { Id = 5, Name = "Filme" }));
        var request = Assert.Single(selected.Effects.OfType<LoadSourceItemsEffect>());

        var current = AppUpdate.Update(selected.Model,
            new SourceItemsLoadedMessage(5, 0, [], false, false, null, request.RequestId));

        Assert.True(current.Model.SourceBrowser.ShowEmpty);
        Assert.Empty(current.Model.SourceBrowser.Items);
        Assert.False(current.Model.SourceBrowser.IsLoading);
        Assert.False(current.Model.SourceBrowser.HasError);
        Assert.False(current.Model.SourceBrowser.HasMore);
        Assert.Equal(1, current.Model.SourceBrowser.NextPage);
        Assert.Null(current.Model.SourceBrowser.PendingItemsRequestId);
    }
}
