# Datenmodelle

## `SourceBrowserState`
Datei: `VideoPlayer.Mvu/SourceBrowserState.cs`

| Eigenschaft | Typ | Beschreibung / Zweck |
|---|---|---|
| `PageSize` | `const int` | Seitengröße 20. |
| `Empty` | `SourceBrowserState` | Leerer Ausgangszustand. |
| `SourceId`, `SourceName` | `long`, `string` | Aktive Quelle und Anzeigename. |
| `Genres` | `IReadOnlyList<SourceGenreItem>` | Genre-Leiste einschließlich „Alle". |
| `SelectedGenreId` | `long` | Aktiver Genre-Filter; 0 bedeutet kein Filter. |
| `SearchText` | `string` | Aktiver Suchtext. |
| `Items` | `IReadOnlyList<SourceMediaItem>` | Über Seiten kumulierte Treffer. |
| `NextPage`, `HasMore` | `int`, `bool` | Paging-Fortschritt und weitere Seite. |
| `IsLoading`, `IsLoadingMore` | `bool` | Ersetzen bzw. Anhängen lädt. |
| `Attempted` | `bool` | Mindestens ein Ladeversuch abgeschlossen. |
| `Error` | `string?` | Fehler des Ersetz-Laufs. |
| `IsActive`, `HasItems`, `HasError`, `ShowEmpty`, `ShowGenreFilter` | berechnete `bool` | Aktive Quelle, Inhalt, Fehler-/Leerzustand und Sichtbarkeit des Genre-Filters. |

## `SourceGenreItem`
Datei: `VideoPlayer.Mvu/SourceGenreItem.cs`

| Eigenschaft | Typ | Beschreibung / Zweck |
|---|---|---|
| `Id` | `long` | Genre-ID; 0 ist „Alle". |
| `Name` | `string` | Anzeigename. |
| `IsSelected` | `bool` | Aktuelle Auswahl. |

## `SourceMediaItem`
Datei: `VideoPlayer.Mvu/SourceMediaItem.cs`

| Eigenschaft | Typ | Beschreibung / Zweck |
|---|---|---|
| `Id` | `long` | Medien-ID und Identität im Listenabgleich. |
| `Title` | `string` | Titel im Raster. |
| `MediaType` | `string` | Normalisierter Typ für die Detailnavigation. |
| `PosterPictureId` | `long?` | Poster-ID oder `null`. |
| `HasPoster` | berechnete `bool` | Poster-ID ist positiv. |

## `SourceItemsPage`
Datei: `VideoPlayer.Mvu/SourceBrowserService.cs`

| Eigenschaft | Typ | Beschreibung / Zweck |
|---|---|---|
| `Page` | `int` | Geladene nullbasierte Seite. |
| `Items` | `IReadOnlyList<SourceMediaItem>` | Gemappte Einträge der Seite. |
| `HasMore` | `bool` | Ob weitere Seiten erwartet werden. |
