using System.Collections.Specialized;
using VideoPlayer.Mvu;

namespace VideoPlayer.Maui.Tests;

/// <summary>
/// Benachrichtigungsform des granularen Listenabgleichs: Ersetzungen werden
/// als gebündelter Reset gemeldet, damit die Windows-CollectionView keine
/// reentrante Verarbeitung einzelner Entfernen-Ereignisse ausführen muss.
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
}
