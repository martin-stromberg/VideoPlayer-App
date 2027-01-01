using System.Collections.Specialized;
using VideoPlayer.Mvu;

namespace VideoPlayer.Maui.Tests;

/// <summary>
/// Benachrichtigungsform des granularen Listenabgleichs: Ersetzungen werden
/// als gebündelter Reset gemeldet, damit die Windows-CollectionView keine
/// reentrante Verarbeitung einzelner Entfernen-Ereignisse ausführen muss;
/// Mehrfach-Anhänge können als eine gebündelte Einfügung gemeldet werden.
/// </summary>
public sealed class SourceItemListSyncTests_Notifications
{
    private static SourceMediaItem Item(long id) =>
        new() { Id = id, Title = $"Eintrag {id}", MediaType = "movie" };

    /// <summary>Prüft Sync: ein Filter-/Suchersatz löst genau einen Reset statt eines Remove-Bursts aus.</summary>
    [Fact]
    public void Sync_ReplacedItems_UsesSingleResetNotification()
    {
        var viewItems = new SourceMediaItemCollection();
        SourceItemListSync.Sync(viewItems, [Item(1), Item(2), Item(3)]);
        var events = new List<NotifyCollectionChangedEventArgs>();
        viewItems.CollectionChanged += (_, e) => events.Add(e);

        SourceItemListSync.Sync(viewItems, [Item(9), Item(8)]);

        var reset = Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Reset, reset.Action);
        Assert.Equal([9L, 8L], viewItems.Select(item => item.Id));
    }

    /// <summary>Prüft Sync: die Erstbefüllung einer leeren Liste wird als ein Reset statt vieler einzelner Adds gemeldet.</summary>
    [Fact]
    public void Sync_InitialFill_UsesSingleResetNotification()
    {
        var viewItems = new SourceMediaItemCollection();
        var events = new List<NotifyCollectionChangedEventArgs>();
        viewItems.CollectionChanged += (_, e) => events.Add(e);

        SourceItemListSync.Sync(viewItems, [Item(1), Item(2), Item(3)]);

        var reset = Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Reset, reset.Action);
        Assert.Equal([1L, 2L, 3L], viewItems.Select(item => item.Id));
    }

    /// <summary>Prüft Sync: ein gebündelter Seitenanhang löst genau eine Mehrfach-Add-Benachrichtigung aus.</summary>
    [Fact]
    public void Sync_BatchAppend_MultipleItems_UsesSingleAddNotification()
    {
        var viewItems = new SourceMediaItemCollection();
        SourceItemListSync.Sync(viewItems, [Item(1)]);
        var events = new List<NotifyCollectionChangedEventArgs>();
        viewItems.CollectionChanged += (_, e) => events.Add(e);

        SourceItemListSync.Sync(
            viewItems,
            [Item(1), Item(2), Item(3)],
            appendItemsIndividually: false);

        var add = Assert.Single(events);
        Assert.Equal(NotifyCollectionChangedAction.Add, add.Action);
        Assert.Equal(2, add.NewItems?.Count);
        Assert.Equal(1, add.NewStartingIndex);
        Assert.Equal([1L, 2L, 3L], viewItems.Select(item => item.Id));
    }
}
