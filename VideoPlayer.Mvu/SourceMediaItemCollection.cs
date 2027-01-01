using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace VideoPlayer.Mvu;

/// <summary>
/// Gebundene Eintragsliste der Quellen-Übersicht mit einem plattformverträglichen
/// Sammelersatz des veränderten Endabschnitts. Einzelne <c>RemoveAt</c>-Bursts
/// erzeugen unter Windows reentrante <c>CollectionChanged</c>-Verarbeitung in der
/// CollectionView; der Sammelersatz meldet den Austausch daher als genau ein
/// <c>Reset</c>-Ereignis. Reine Seitenanhänge verwenden weiterhin einzelne
/// <c>Add</c>-Ereignisse am Ende, damit die Scrollposition erhalten bleibt.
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
}
