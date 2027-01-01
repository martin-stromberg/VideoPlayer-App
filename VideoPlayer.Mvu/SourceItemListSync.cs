namespace VideoPlayer.Mvu;

/// <summary>
/// Gleicht die gebundene Eintragsliste der Quellen-Übersicht
/// (<see cref="SourceMediaItemCollection"/>)
/// mit der unveränderlichen Modell-Liste <c>SourceBrowser.Items</c> ab.
/// Die gebundene Liste bleibt als ItemsSource über alle Modell-Ticks
/// bestehen; nur Strukturänderungen erzeugen
/// <c>CollectionChanged</c>-Ereignisse. Ein nachgeladener Seiten-Anhang
/// löst so ausschließlich <c>Add</c>-Ereignisse am Ende aus — die
/// CollectionView behält ihre Scrollposition, statt wie bei einem
/// ItemsSource-Referenzwechsel an den Listenanfang zu springen. Auf
/// Plattformen mit verzögerter nativer Aktualisierung wird ein
/// Mehrfach-Anhang als eine gebündelte Einfügung gemeldet.
/// Identität eines Eintrags ist die <see cref="SourceMediaItem.Id"/>:
/// das gemeinsame Präfix bleibt unverändert, alles danach wird dem
/// Modellstand angepasst (Erstladen, Filter-/Suchwechsel ersetzen die
/// Liste ab der ersten abweichenden Position — gewünschter Neuaufbau).
/// </summary>
public static class SourceItemListSync
{
    /// <summary>
    /// Bringt die gebundene Liste auf den Stand der Modell-Liste.
    /// Einträge des gemeinsamen Präfixes (gleiche <see cref="SourceMediaItem.Id"/>
    /// an gleicher Position) bleiben unverändert; dahinter wird die
    /// gebundene Liste entfernt und das Modell-Ende angehängt.
    /// </summary>
    /// <param name="viewItems">Die gebundene Liste (ItemsSource der Seite).</param>
    /// <param name="items">Die Modell-Liste (kumuliert über alle geladenen Seiten).</param>
    public static void Sync(
        SourceMediaItemCollection viewItems,
        IReadOnlyList<SourceMediaItem> items)
    {
        Sync(viewItems, items, OperatingSystem.IsWindows());
    }

    internal static void Sync(
        SourceMediaItemCollection viewItems,
        IReadOnlyList<SourceMediaItem> items,
        bool appendItemsIndividually)
    {
        ArgumentNullException.ThrowIfNull(viewItems);
        ArgumentNullException.ThrowIfNull(items);

        var prefix = 0;
        var shared = Math.Min(viewItems.Count, items.Count);
        while (prefix < shared && viewItems[prefix].Id == items[prefix].Id)
        {
            prefix++;
        }

        var initialFill = viewItems.Count == 0 && items.Count > 0;
        if (prefix < viewItems.Count || initialFill)
        {
            // Ersetzungen und die Erstbefüllung gebündelt als ein Reset
            // melden: einzelne RemoveAt-/Add-Folgen können die plattform-
            // eigenen CollectionViews reentrant bzw. bei verzögerter
            // nativer Aktualisierung inkonsistent machen.
            viewItems.ReplaceTail(prefix, items);
            return;
        }

        // Reines Anhängen bleibt eine Add-Benachrichtigung am Ende, damit
        // die CollectionView ihre Scrollposition behält. Auf Windows bleibt
        // die bereits stabil geprüfte granulare Meldung erhalten; Plattformen
        // mit verzögerter nativer Aktualisierung erhalten die Einträge als
        // eine atomare Mehrfach-Einfügung, damit Datenquelle und nativer
        // Adapter denselben Endstand sehen.
        if (appendItemsIndividually)
        {
            for (var i = prefix; i < items.Count; i++)
            {
                viewItems.Add(items[i]);
            }
        }
        else
        {
            viewItems.AppendTail(prefix, items);
        }
    }
}
