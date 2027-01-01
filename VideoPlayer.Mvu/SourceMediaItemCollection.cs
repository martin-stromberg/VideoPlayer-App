using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace VideoPlayer.Mvu;

/// <summary>
/// Gebundene Eintragsliste der Quellen-Übersicht mit einem plattformverträglichen
/// Sammelersatz des veränderten Endabschnitts. Einzelne <c>RemoveAt</c>-Bursts
/// erzeugen unter Windows reentrante <c>CollectionChanged</c>-Verarbeitung in der
/// CollectionView; der Sammelersatz meldet den Austausch daher als genau ein
/// <c>Reset</c>-Ereignis. Reine Seitenanhänge können plattformabhängig als
/// gebündelte <c>Add</c>-Einfügung gemeldet werden, damit native Adapter die
/// Datenquelle atomar mit denselben Einträgen nachführen.
/// </summary>
public sealed class SourceMediaItemCollection : ObservableCollection<SourceMediaItem>
{
    /// <summary>
    /// Ersetzt den Listenabschnitt ab <paramref name="prefix"/> durch das Ende
    /// der Modell-Liste und meldet genau einen Reset. Einträge vor
    /// <paramref name="prefix"/> bleiben unverändert in der Liste.
    /// </summary>
    /// <param name="prefix">Anzahl der fachlich unveränderten Anfangseinträge.</param>
    /// <param name="items">Die vollständige Modell-Liste.</param>
    public void ReplaceTail(int prefix, IReadOnlyList<SourceMediaItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentOutOfRangeException.ThrowIfNegative(prefix);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(prefix, Count);

        while (Items.Count > prefix)
        {
            Items.RemoveAt(Items.Count - 1);
        }

        for (var i = prefix; i < items.Count; i++)
        {
            Items.Add(items[i]);
        }

        OnPropertyChanged(new PropertyChangedEventArgs(nameof(Count)));
        OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
        OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
    }

    /// <summary>
    /// Hängt die ab <paramref name="startIndex"/> neuen Einträge an und meldet
    /// sie als genau eine gebündelte Einfügung am Ende.
    /// </summary>
    /// <param name="startIndex">Erster neuer Index; muss dem aktuellen Listenende entsprechen.</param>
    /// <param name="items">Vollständige Zielfolge einschließlich bereits vorhandener Einträge.</param>
    public void AppendTail(int startIndex, IReadOnlyList<SourceMediaItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentOutOfRangeException.ThrowIfNegative(startIndex);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(startIndex, items.Count);
        if (startIndex != Count)
            throw new ArgumentOutOfRangeException(nameof(startIndex));

        var added = new List<SourceMediaItem>();
        for (var index = startIndex; index < items.Count; index++)
        {
            Items.Add(items[index]);
            added.Add(items[index]);
        }

        if (added.Count == 0)
        {
            return;
        }

        OnPropertyChanged(new PropertyChangedEventArgs(nameof(Count)));
        OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
        OnCollectionChanged(new NotifyCollectionChangedEventArgs(
            NotifyCollectionChangedAction.Add,
            added,
            startIndex));
    }
}
