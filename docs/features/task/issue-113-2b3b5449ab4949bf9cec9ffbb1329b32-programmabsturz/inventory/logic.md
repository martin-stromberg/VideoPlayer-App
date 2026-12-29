# Logik und UI

## `SourceOverviewPage`
Datei: `VideoPlayer.Maui/Pages/SourceOverviewPage.xaml.cs` und `VideoPlayer.Maui/Pages/SourceOverviewPage.xaml`

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---|---|---|
| `SourceOverviewPage(MvuHost)` | `public` | Bindet den MVU-Host, setzt die stabile `browserItems`-Collection als ItemsSource und initialisiert die UI. |
| `SourceId`, `SourceName` | `public` setter | Liest Query-Properties der Navigation. |
| `OnAppearing`, `OnDisappearing` | `protected override` | Abonniert bzw. entfernt `ModelChanged`; öffnet den Browserzustand, falls Quelle/Zustand nicht geladen ist. |
| `OnModelChanged` | `private` | Ruft UI-Update auf dem MainThread auf, solange sichtbar. |
| `UpdateUi` | `private` | Synchronisiert Liste, Fehler-/Leerzustand und gespiegelten aktiven Suchtext. |
| `OnGenreTapped` | `private` | Dispatcht `SourceGenreSelectedMessage`. |
| `OnSearchButtonPressed` | `private` | Dispatcht `SourceSearchSubmittedMessage`. |
| `OnMediaItemSelected` | `private` | Dispatcht Auswahl und hebt die UI-Auswahl wieder auf. |
| `OnRemainingItemsThresholdReached` | `private` | Dispatcht Paging-Anforderung. |
| `OnRetryClicked` | `private` | Dispatcht Retry-Anforderung. |

XAML zeigt Genre-Leiste, initialen Ladeindikator, Fehler-Retry, Leerezustand und dreispaltiges Poster-Raster. Das Raster nutzt eine stabile `ItemsSource`; das XAML hat außerdem Ladeanzeige und Fehler-Retry für Folgeseiten.

## `SourceItemListSync`
Datei: `VideoPlayer.Mvu/SourceItemListSync.cs`

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---|---|---|
| `Sync(ObservableCollection<SourceMediaItem>, IReadOnlyList<SourceMediaItem>)` | `public static` | Findet das gemeinsame Präfix per `Id`, entfernt den Rest der gebundenen Liste und hängt die restlichen Modellitems an. |

Abonnierte/publizierte Events: keine. Verwendet von `SourceOverviewPage.UpdateUi`.

## `SourceBrowserService`
Datei: `VideoPlayer.Mvu/SourceBrowserService.cs`

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---|---|---|
| `SourceBrowserService(AuthSessionService)` | `public` | Prüft und speichert den Session-Service. |
| `LoadSourcesAsync(CancellationToken)` | `public async` | Lädt Quellen und filtert ungültige IDs bzw. einen Teil versteckter Quellen. |
| `LoadGenresAsync(long, CancellationToken)` | `public async` | Liefert „Alle" plus gültige Server-Genres. |
| `LoadItemsAsync(long, int, string?, long?, CancellationToken)` | `public async` | Lädt paginierte Einträge, überspringt ungültige IDs/Typen und mappt Summaries. |
| `MapSummaryType(string)` | `internal static` | Mappt Summary-Typen auf normalisierte Medientypen. |

## `AppUpdate`-Browserübergänge
Datei: `VideoPlayer.Mvu/AppUpdate.cs`

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---|---|---|
| `NewBrowser` | `private static` | Erstellt aktiven Browserzustand mit initialem Ladeflag. |
| `UpdateSourceSelected` | `private static` | Navigiert zur Quelle und löst Genres sowie erste Seite aus. |
| `UpdateSourceBrowserOpened` | `private static` | Lässt gleiche Quelle unverändert; lädt für neu zu öffnende Quelle Genres und Seite 0. |
| `UpdateSourceGenresLoaded` | `private static` | Verwirft Antworten für andere Quelle und markiert Genre-Auswahl. |
| `UpdateSourceItemsLoaded` | `private static` | Verwirft fremde Quelle/veraltete Append-Antwort; setzt Items, Paging und Fehlerstatus oder erhält vorhandene Items bei Append-Fehler. |
| `ReloadBrowserItems` | `private static` | Leert Items, setzt Paging/Ladezustand und lädt Seite 0 mit aktivem Filter. |
| `UpdateSourceGenreSelected` | `private static` | Aktualisiert Auswahl und lädt neu, wenn Genre gewechselt wird. |
| `UpdateSourceSearchSubmitted` | `private static` | Trimmt Suchtext und lädt ab Seite 0, wenn Text abweicht. |
| `UpdateSourceItemsNextPageRequested` | `private static` | Lädt nächste Seite nur bei aktiver Quelle, HasMore und keinem laufenden Request. |
| `UpdateSourceItemsRetryRequested` | `private static` | Lädt leeren Fehlerzustand neu oder wiederholt Paging. |
| `UpdateSourceMediaItemSelected` | `private static` | Navigiert für gültige Auswahl zu Mediendetails. |

Dispatch-Messages: `SourceBrowserOpenedMessage`, `SourceGenreSelectedMessage`, `SourceSearchSubmittedMessage`, `SourceItemsNextPageRequestedMessage`, `SourceItemsRetryRequestedMessage`, `SourceMediaItemSelectedMessage`. Keine projektweite Konventionsänderung ist in der Anforderung festgelegt.

## `SourceBrowserViewController`
Datei: `VideoPlayer.TvOS/Ui/SourceBrowserViewController.cs`

| Methode | Sichtbarkeit | Kurzbeschreibung |
|---|---|---|
| `SourceBrowserViewController(Func<AppMessage, Task>, TvosPosterImageService)` | `public` | Speichert Dispatch und Poster-Service. |
| `SetSource(long, string)` | `public` | Setzt Quellenkontext und Seitentitel. |
| `ViewDidLoad` | `public override` | Erstellt Suchfeld, zwei UIKit-`UICollectionView`s für Genre und Raster, Lade-/Fehleransicht sowie Quellen für UI-Aktionen. |
| `ViewWillAppear` | `public override` | Dispatcht Öffnen/Wiederherstellen der Quelle. |
| `PressesBegan` | `public override` | Schließt die modale Seite bei Menu-Taste. |
| `Render(AppModel)` | `public` | Hält das letzte Modell und rendert, wenn View geladen ist. |
| `ApplyRender` | `private` | Prüft aktive Quellen-ID und aktualisiert Suche, Genres, Einträge und Status. |
| `ApplySearchText` | `private` | Spiegelt aktiven Suchtext, sofern das Suchfeld nicht gerade editiert wird. |
| `ApplyGenres` | `private` | Aktualisiert Sichtbarkeit/Items der Genre-Collection und ruft `ReloadData` auf. |
| `ApplyItems` | `private` | Bei Inhaltsabweichung setzt es die ItemsSource und ruft `UICollectionView.ReloadData` auf. |
| `ApplyState` | `private` | Zeigt Lade-, Leer-, Fehler- und Retry-Zustände an. |

Die verschachtelte `GenreSource` liefert Genre-Zellen und dispatcht Genreauswahl. `ItemsSource` liefert Posterzellen, dispatcht Auswahl und löst Paging aus, wenn eine sichtbare Zelle in den letzten fünf Items liegt. Dieser tvOS-Pfad aktualisiert die UIKit-Collection über `ReloadData`; der Stack aus Issue nennt hingegen `ObservableCollection.Add`, was zu der MAUI-Collection-Synchronisation passt. Das grenzt die Implementierungen ab, bestimmt aber keine Fehlerursache.

