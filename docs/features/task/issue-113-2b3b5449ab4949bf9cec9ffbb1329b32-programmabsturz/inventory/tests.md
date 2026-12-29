# Test-Ausgangszustand vor der Umsetzung

## unbewiesen

- Die Windows-E2E-Suite ist vollständig gelaufen; 73 bestanden, ein fehlgeschlagen, 0 übersprungen (74 gesamt). Der Fehler ist im Fehlerbericht unter „kaputt" aufgeführt.
- Betroffene iOS-/iPadOS-Version und der Fehlerablauf aus dem Issue sind nicht im Windows-Baseline-Lauf abgebildet.
- Ein Gegenstück-Lauf gegen den aktuellen Server wurde nicht ausgeführt: die lokale Testinstallation meldet Version 1.16.1, während Version 1.22.0 als heruntergeladenes Update auf Installation wartet. Die E2E-Suite nutzt ihren synthetischen lokalen Mock. Es wurde kein Produktionssystem angesprochen.

## kaputt

- Lauf 4: `VideoPlayer.E2E.Tests.Tests.PlaylistProgressReportTests.Playback_ProgressReport_WithoutPlaylist_HasNullPlaylistId` — `Assert.NotNull() Failure: Value is null`; `VideoPlayer.E2E.Tests/Tests/PlaylistProgressReportTests.cs:160`. Der genaue Stacktrace steht im [TRX-Nachweis](test-results/e2e-full-trx/e2e-full.trx), der Konsolennachweis im [Laufprotokoll](test-results/e2e-full.log).

## unbekannt

- Das konkrete Originalgerät und dessen OS-/Appstand bleiben unbekannt; iOS-/tvOS-Builds wurden auf diesem Windows-Host nicht ausgeführt.

## Baseline-Snapshot

| Snapshot | Anwendung / Version oder Commit | Betriebs-/Laufzeitumgebung | relevante Konfiguration | externe Dienste | Test-/Seed-Daten | Rechte / Kontenrollen | Zielabweichungen | lokale Beschreibungsrevision / Zeitpunkt |
|---|---|---|---|---|---|---|---|---|
| `BASE-2026-12-29` — Läufe 1–3 | Workspace-Commit `ef451ab8cbdd543272314ce80f33f5b5d603f05c`; vorhandener untracked Anforderungsordner (Requirement und Todo) | Windows; SDK 11.0.101; Test-Runtime .NET 10.0.16; Tests `net10.0` | Release; Maui.Tests Filter je Lauf; keine Produktivcode-/Testkonfigurationsänderung | Keine; Tests sind lokal | vorhandene Unit-Test-Fixtures, synthetische Daten | lokale Testausführung | iOS-Geräteplattform und realer Server nicht abgebildet | r3, 2026-12-29 |
| `E2E-2026-12-29` — Lauf 4 | gleicher Commit/Workspace-Stand | Windows Desktop, Testhost `net10.0`; Test-Runtime .NET 10.0.16; E2E-Fixture baute und startete die Windows-App im Debug-Modus | pro App-Prozess isoliertes `VIDEOPLAYER_PROFILE`; App-Instanzen über die Suite gestartet | lokaler Mock-Server pro Szenario; kein externer Server | synthetische Mock-Quellen, Genres und Medieneinträge | E2E-Testidentitäten aus Fixture; keine echten Nutzerkonten | keine iOS-/iPadOS-UIKit-Ausführung; lokale Testinstallation meldet 1.16.1, Update auf 1.22.0 wartet; kein Gegenstücktest | r3, 2026-12-29 |

Die Läufe 1–3 beziehen sich auf `BASE-2026-12-29`; Lauf 4 bezieht sich auf `E2E-2026-12-29`.

- Zeitpunkt (mit Zeitzone): 2026-12-29, erste Laufaufnahme 09:06:22 +01:00; erfolgreiche Baseline-Läufe 09:06:38–09:08:00 +01:00; Windows-E2E 09:08:46–09:17:45 +01:00 (8:57).
- Branch und Commit-ID: `task/issue-113-2b3b5449ab4949bf9cec9ffbb1329b32-programmabsturz`, `ef451ab8cbdd543272314ce80f33f5b5d603f05c`.
- Uncommittete Änderungen im getesteten Stand: Der bereits vorhandene Feature-Ordner `docs/features/task/issue-113-…/` war untracked und enthielt `requirement.md` sowie `todo.md`. Keine Änderungen an Produktivcode, Tests oder Testkonfiguration vor den Baseline-Läufen. Testnachweise in diesem Ordner wurden danach erzeugt.
- Testumgebung: Windows, Build 26300, .NET SDK 11.0.101, MSBuild 18.12.4, .NET Runtime 10.0.16 und 11.0.1. .NET 10 SDK ist nicht installiert; Tests für `net10.0` wurden mit SDK 11.0.101 wiederhergestellt/gebaut und gegen Runtime 10.0.16 ausgeführt. MAUI-, Windows-, Android- und iOS-Workloads sind laut `dotnet --info` vorhanden; E2E erfordert sichtbaren Desktop und baut die App im Debug-Modus. Kein `global.json` im Workspace.
- Umgebungsbeschreibung: laut Beschreibung der Entwicklungsmaschine, Revision `r3`, geprüft 2026-12-29. Der Desktop wurde sequenziell für E2E verwendet; dessen App-Prozesse verwenden laut Testcode isolierte `VIDEOPLAYER_PROFILE`-Profile und einen lokalen Mock-Server.
- Ermittelte Testsuiten und Quellen der Testbefehle: `README.md` nennt Restore und `VideoPlayer.Maui.Tests`; `.github/workflows/pr-checks.yml` teilt Maui.Tests in `Category!=OsInterface` (blockierende Lane) und `Category=OsInterface` (Best-Effort-Lane, mit CI-Re-Run). `docs/help/e2e-tests.md` nennt `VideoPlayer.E2E.Tests` und den Windows-Debug-Build. E2E ist sequenziell und mockt den Server. CI enthält zusätzlich Windows-MAUI-Build und macOS-tvOS-Build; iOS-Build ist in Release/Staging-Workflows auf macOS. Nicht alle Nicht-Windows-Builds sind auf dieser Windows-Maschine ausführbar.

### Testläufe

| Lauf | Befehl inkl. Filter | Arbeitsverzeichnis | Exit-Code | Erfolgreich | Fehlgeschlagen | Übersprungen | Nachweis |
|---|---|---|---:|---:|---:|---:|---|
| 1 (Setupversuch, vor Testhost) | `dotnet test VideoPlayer.Maui.Tests/VideoPlayer.Maui.Tests.csproj --configuration Release --filter 'Category!=OsInterface' --logger trx --results-directory docs/features/task/issue-113-2b3b5449ab4949bf9cec9ffbb1329b32-programmabsturz/inventory/test-results/maui-non-osinterface-trx` | Repositorywurzel | 1 | unbekannt | unbekannt | unbekannt | [Setupfehler](test-results/maui-non-osinterface.log) |
| 2 | `dotnet test VideoPlayer.Maui.Tests/VideoPlayer.Maui.Tests.csproj --configuration Release --filter 'Category!=OsInterface' --logger trx --results-directory docs/features/task/issue-113-2b3b5449ab4949bf9cec9ffbb1329b32-programmabsturz/inventory/test-results/maui-non-osinterface-trx` | Repositorywurzel | 0 | 1223 | 0 | 0 | [Log](test-results/maui-non-osinterface-authorized.log), [TRX](test-results/maui-non-osinterface-trx/maui-non-osinterface.trx) |
| 3 | `dotnet test VideoPlayer.Maui.Tests/VideoPlayer.Maui.Tests.csproj --no-build --no-restore --configuration Release --filter 'Category=OsInterface' --logger trx --results-directory docs/features/task/issue-113-2b3b5449ab4949bf9cec9ffbb1329b32-programmabsturz/inventory/test-results/maui-osinterface-trx` | Repositorywurzel | 0 | 263 | 0 | 0 | [Log](test-results/maui-osinterface.log), [TRX](test-results/maui-osinterface-trx/maui-osinterface.trx) |
| 4 | `dotnet test VideoPlayer.E2E.Tests/VideoPlayer.E2E.Tests.csproj --configuration Release --logger trx --results-directory docs/features/task/issue-113-2b3b5449ab4949bf9cec9ffbb1329b32-programmabsturz/inventory/test-results/e2e-full-trx` | Repositorywurzel | 1 | 73 | 1 | 0 | [Log](test-results/e2e-full.log), [TRX](test-results/e2e-full-trx/e2e-full.trx) |

Die ersten drei Befehle liefen nacheinander. Lauf 1 wurde von NuGet vor dem Start des Testhosts wegen verweigertem Lesezugriff auf die benutzerspezifische `NuGet.Config` abgebrochen. Nach explizit genehmigtem Zugriff lief Lauf 2 mit derselben Testauswahl erfolgreich. Keine Tests aus Lauf 1 wurden ausgeführt; das ist ein Setup-/Zugriffsfehler, kein Testfehler.

### Nachgewiesene bestehende Testfehler

Lauf 4 ist mit Exit 1 abgeschlossen; genau ein Test schlug fehl, 73 bestanden und keiner wurde übersprungen. Der Fehler ist oben vollständig bezeichnet.

### Testlücken und Ausführungsprobleme

- Lauf 1: Setupfehler beim Zugriff auf NuGet-Konfiguration; Testanzahlen nicht ermittelt, weil kein Testhost startete. Der wiederholte Lauf 2 wurde separat dokumentiert.
- Lauf 4: Windows-E2E-Suite abgeschlossen. Die Tests starteten die Windows-App als Debug-Build mit je eigenem `VIDEOPLAYER_PROFILE` und lokalem Mock-Server. Ergebnis: 73/74 bestanden, 1 Fehler, 0 übersprungen. Ein `VideoPlayer.Maui`-Prozess wurde während des Laufs beobachtet; Details im E2E-TRX.
- Der Windows-MAUI-Build aus `.github/workflows/pr-checks.yml` und README ist ein eigener Projekt-Gate; der Debug-App-Build wird auch von E2E-Fixture ausgeführt. tvOS-/iOS-Builds sind macOS-Jobs, kein lokaler Windows-Nachweis.

## Zusätzliche Windows-Build-Prüfung

Der dokumentierte CI-Befehl `dotnet build VideoPlayer.Maui/VideoPlayer.Maui.csproj --configuration Release --framework net10.0-windows10.0.19041.0 -p:IncludeAndroidTarget=false -p:IncludeIosTarget=false -p:IncludeMacCatalystTarget=false` lief am 2026-12-29 09:18 +01:00 aus der Repositorywurzel mit Exit 0. Build: 0 Fehler, 3 Warnungen (CS0618 in `ServerSetupPage.xaml.cs:170`, CsWinRT1032 in `ShellAppEffectHandler.cs:845`; CS0618 erscheint doppelt im Log). [Build-Log](test-results/windows-release-build.log).

## Testklassen

### `AppUpdateTests_Sources`
Datei: `VideoPlayer.Maui.Tests/AppUpdateTests_Sources.cs`
- `SourceSelected_NavigatesAndStartsInitialLoad` — Navigation sowie Genre- und erste Seitenladung.
- `SourceBrowserOpened_SameSource_KeepsState`, `SourceBrowserOpened_Restore_LoadsGenresAndFirstPage` — Rückkehr und Wiederöffnung.
- `GenreSelected_ReloadsFromFirstPage_WithGenreFilter`, `SearchSubmitted_ReloadsFromFirstPage_WithSearchText`, `SearchSubmitted_SameText_NoReload` — Filter-/Suchwechsel.
- `NextPageRequested_LoadsAppendedPage`, `NextPageRequested_NoMoreOrBusy_IsIgnored`, `ItemsLoaded_Append_ConcatenatesAndAdvancesPage`, `ItemsLoaded_StaleAppend_IsDiscarded`, `ItemsLoaded_AppendError_KeepsExistingItems`, `Retry_OnEmptyError_ReloadsFromScratch`, `Retry_WithItems_RetriesPendingNextPage` — Paging, veraltete Antworten und Fehlerwiederholung.
- `SourceGenresLoaded_WrongSource_IsDiscarded`, `SourceGenresLoaded_OnlyAllEntry_HidesGenreFilter`, `SourceGenresLoaded_ServerGenres_ShowsGenreFilter` — Genreantworten und Sichtbarkeit.
- `MediaItemSelected_NavigatesToDetails` — Navigation nach Auswahl.

### `SourceItemListSyncTests`
Datei: `VideoPlayer.Maui.Tests/SourceItemListSyncTests.cs`
- Tests prüfen Erstbefüllung, reines Anhängen, Ersetzen ab divergierender ID, Kürzen und unveränderte Liste anhand der Collection-Änderungen.

### `SourceBrowserServiceTests`
Datei: `VideoPlayer.Maui.Tests/SourceBrowserServiceTests.cs`
- Tests decken Quellen-/Genrelisten, Paging-Parameter, Filter, ungültige Einträge und Typ-Mapping ab.

### UI-Vertrags- und E2E-Tests

- `SourcesContractTests`, `SourceOverviewSearchContractTests`, `PageLifecycleContractTests` und `TvOsBrowsingContractTests` prüfen UI-/Codeverträge im Maui.Tests-Projekt.
- `SourceBrowsingTests`, `SourcePagingTests` und `SourceSearchTests` in `VideoPlayer.E2E.Tests` prüfen echte UI-Interaktion mit lokalem Mock-Server. Diese sind Teil des laufenden Windows-E2E-Laufs.

## Hilfsmethoden

- `AppUpdateTests_Sources.Connected`, `Source` und `Item` — MVU-Testzustände und Testeinträge.
- `VideoPlayer.E2E.Tests.Support.AppInstance` setzt pro Test ein eigenes `VIDEOPLAYER_PROFILE`; `MockVideoServer` stellt das Test-Backend bereit. Testhilfen für Login, UI-Automation und Developer-API liegen unter `VideoPlayer.E2E.Tests/Support`.










