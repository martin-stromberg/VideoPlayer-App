# Umsetzungsplan: Programmabsturz beim Quellen-Browsing „Filme"

## unbewiesen

- Der Originalabsturz und seine Ursache auf dem betroffenen Gerät sind nicht reproduziert. Der UIKit-Stack ist ein Hinweis auf den Listenpfad, kein Nachweis einer nativen Ursache.
- Die unten beschriebenen Codebefunde sind noch nicht durch ausgeführte rote Regressionstests bestätigt. Dieser Schritt plant ausschließlich; Implementierung und Testausführung folgen.
- Der vollständige UI-Fluss einschließlich sichtbarer Ergebnisänderung, Wiederöffnung und Scrollen sowie der Gegenstück-Test mit aktuellem Server stehen aus. Windows-Erfolg beweist keine iOS-/iPadOS-Korrektheit.

## kaputt

- Baseline: `PlaylistProgressReportTests.Playback_ProgressReport_WithoutPlaylist_HasNullPlaylistId` schlägt mit `Assert.NotNull() Failure: Value is null` in Zeile 160 fehl. Beleg: [Baseline](inventory/tests.md), Snapshot `E2E-2026-12-29`. Dieser auftragsfremde Fehler wird nicht als neue Regression umetikettiert und nicht still repariert.
- Im Code fehlen die Zuordnung verspäteter Quellenantworten zu einer konkreten Ladung und die sichtbare Fehlermeldung bei gescheitertem Paging; Einzelbefunde und geplante Reproduktionen siehe unten.

## unbekannt

- Originalsuchtext, Gerät, OS, installierter Build, Häufigkeit, minimale Schrittfolge, erwartete Originaltreffer sowie damaliger Server-/Netzzustand.
- Ob der ursprüngliche UIKit-Abbruch durch Reentranz, veraltete Modellstände oder einen weiteren plattformspezifischen Fehler ausgelöst wurde.
- Zeitpunkt einer verfügbaren aktuellen lokalen Serverinstallation mit Testkopplung und einer autorisierten Apple-Geräteprüfung.

## Übersicht

Die Quellenansicht soll ausschließlich Ergebnisse der aktuell angeforderten Suche und Genre-Auswahl übernehmen, die gebundene Liste ohne verschachtelte Änderungen synchronisieren und nach Wiederöffnung bedienbar bleiben. Ergänzt werden konkrete Regressionstests für nachweisbare Schwächen des bestehenden asynchronen Ablaufs und E2E-Abdeckung des gemeldeten Benutzerflusses. Ein nativer Apple-Fix wird erst aus einem reproduzierten zusätzlichen Befund abgeleitet, nicht aus dem Log erraten.

Planungsstand: Commit `ef451ab8cbdd543272314ce80f33f5b5d603f05c`, Basisbranch `staging`, 2026-12-29. Eingaben: [requirement.md](requirement.md), [inventory.md](inventory.md) und sämtliche vier verlinkten Inventardetails. Laut Umgebungsbeschreibung der Entwicklungsmaschine, Revision `r3`, geprüft und vollständig gelesen am 2026-12-29. Keine Inhalte der maschinenlokalen Beschreibung werden hier übernommen.

### Vorgaben und Vergleichspfade

`AGENTS.md` vor Schreiben im Repository, Vorfahren und entlang Ziel-/Vergleichspfaden gesucht: keine gefunden. Vollständig gelesen: aktuelle Lifecycle-Vorlage, Betriebsvertrag, Fix-with-test und vier Inventardetails. Strukturvergleich: `docs/features/task/issue-9-cebc7d86f7084dc687e7f5bccf5f678a-neugestaltung-der-app-schritt-2-downloads-flicker/plan.md` (plattformneutraler Adapter; historische fehlende E2E-Infrastruktur inzwischen überholt). Aufgaben-/Scrollvergleich: `docs/features/task-issue-49-8320ea2ee24347a3b7ecbb210062e168-rueckmeldungen-quellen-browsin-schritt-3-scrollposition-tasks.md`.
### Systemform, Triage und Pflichtstufe

Systemform: **Oberfläche mit asynchronen HTTP-Ladungen**, Pflichtstufe **3**.

| Kriterium | Ja/Nein | Begründung für diesen Auftrag |
|---|---|---|
| Unbeaufsichtigter Dauerbetrieb oder eigenständige Ereignisreaktion | Nein | Untersucht werden durch Öffnen, Genre, Suche und Scrollen ausgelöste UI-Ladungen; kein autonomer Hintergrunddienst wird eingeführt oder geändert. |
| Zeitliche/umgebungsbedingte Korrektheit wie Token-Ablauf, Degradation oder Stalls | Nein | Antwortreihenfolge einer begrenzten UI-Interaktion ist zu sichern. Es gibt keinen neuen Langzeit-, Token-Erneuerungs- oder Dauerbetriebsclaim. Ladefehler und verspätete Antworten werden als UI-Fälle getestet. |
| Wiederanlauf nach Prozessende, Wirt-Neustart oder Netzverlust | Nein | Seiten-Wiederöffnung ist ein UI-Lebenszyklus bei laufender App. Kein persistenter Wiederaufsetzmechanismus nach Prozess-/Wirt-Ausfall wird geändert. Retry nach einer fehlgeschlagenen UI-Ladung wird geprüft. |
| Mehrgliedrige Wirkung über System-/Verantwortungsgrenzen | Ja | Benutzeraktion → MAUI/MVU → API-Client → Serverantwort → gebundene Ergebnisliste. Deshalb bleibt die reale Serverintegration ein Abnahmegate. |

Nur ein Ja: nicht dienstförmig. Dienst-Kettenmatrix, Prozess-/Wirt-Kill, Token-Ablauf-Injektion, kalenderzeitbasierte Langlaufgatter und unbeaufsichtigte Kanarie/Alarm sind für diesen interaktiven Fehlerfix nicht anwendbar; dies hebt die UI-, Fehler-/Retry-, Server- und Plattformnachweise nicht auf. Bei einer Scope-Erweiterung erneut triagieren, spätestens in der Abnahme.

## Scope-Klärung

| Feld | Festlegung |
|---|---|
| Verarbeitungseinheit | Eine aktive Browsing-Sitzung der Quelle „Filme" mit zugehöriger Genre-Ladung und jeweils einer gültigen Eintragsladung; seitenlokaler Render-Lebenszyklus. |
| Auslösende Ereignisse | Quelle öffnen, Action wählen, Suche absenden, Alle/Abenteuer wählen, Startseite öffnen, Filme erneut öffnen, scrollen, bei Ladefehler Retry. |
| Erwartete Wirkung | Zu aktiven Filtern passende sichtbare Titel oder eindeutiger Lade-/Leer-/Fehlerzustand; keine Überschreibung durch alte Antworten; kein verschachtelter Listenabgleich; Wiederöffnung und Paging bleiben bedienbar. |
| Umgang mit fehlenden Objekten | Fehlender `SourceBrowserState`: beim gültigen Öffnen erzeugen/aktivieren. Bestehende gleiche Quelle bei Rückkehr aus Details: wiederverwenden. Erneute Auswahl über Quellenmenü: wie bisher neue Sitzung und erste Seite erzeugen. Fehlende Treffer: leere Liste und Leertext. Fehlende/fehlerhafte Antwort: Fehlerzustand mit wirksamem Retry. Fehlende Genres: vorhandenen „Alle"-Fallback wiederverwenden und funktionslose Leiste ausblenden. Fehlende Verbindung/Anmeldung: vorhandenen Einrichtungs-/Anmeldeweg nutzen, keine Sitzung/Medien erfinden. Alte Antwort oder alter Renderauftrag: verwerfen. Fehlende Seiteninstanz: neue seitengebundene Sync-/Renderinstanz erzeugen. |

### Scope-Ausschlüsse

Keine zusätzlichen Einschränkungen gegenüber der Anforderung. Andere Quellen bleiben über gemeinsam genutzten Code regressionspflichtig. Fehlende Apple- oder aktuelle Servernachweise sind Prüflücken, keine bestätigten Ausschlüsse und kein Verzicht. Serverupdates und Produktionseingriffe gehören nicht zur autorisierten App-Korrektur; fehlende Bereitstellung wird dem Betreiber zur Klärung vorgelegt.

## Codebefunde und Lückenanalyse

Codeinspektion (`PLAN-2026-12-29`), noch kein Laufzeitbeweis:

- `MvuHost.DispatchAsync` gibt sein Gate vor Effekten frei; HTTP-Antworten verschiedener UI-Aktionen können überlappen.
- `AppUpdate.UpdateSourceItemsLoaded` kennt keine Anforderungsidentität: alte Replace-Antworten derselben Quelle werden übernommen, alte Appends mit gleicher Seitennummer ebenfalls. Fehler werden vor dem Seitenguard verarbeitet. `SourceItemsLoadedMessage` enthält keine Korrelation.
- `UpdateSourceGenresLoaded` prüft nur Quellen-ID: A→B→A kann alte Genres übernehmen.
- Appendfehler setzen `Error` nicht; das von `HasError` abhängige `FooterErrorPanel` bleibt unsichtbar.
- `SourceItemListSync.Sync` mutiert während synchroner Notifications ohne Reentranzschutz. Ein erneuter Sync kann einen Zwischenstand verändern; kontrollierter Observer-Test muss dies vor Fix rot belegen.
- `SourceOverviewPage.OnModelChanged` erfasst alte Modelle; `subscribed` unterscheidet keine Wiederöffnungsepochen. `UpdateUi` prüft keine Seitenquelle.

Genres/SearchBar, Lade-/Leer-/Fehlerpanels, stabile ItemsSource, UIA-Scrollen und Mock existieren. Antwortsteuerung und kombinierte Reproduktion fehlen. Keine Datenbank-, öffentliche API-, Paket- oder Konfigurationsänderung. Keine `inventory/querschnitt.md`; keine projektweite Migration. Referenzsuche aller geänderten Message-/Effect-/Sync-Verwendungen einschließlich tvOS vor Umsetzung wiederholen.
## Designentscheidungen

| Bereich | Ansatz und Begründung |
|---|---|
| Korrelation | Interne `Guid`-Sitzungskennung und optionale ausstehende Requestkennung; pro Versuch neu, durch beide Handler unverändert zurück. Verhindert Wiederöffnungs-/Retry-Kollisionen ohne Serveränderung; keine Sicherheitsfunktion. |
| Listenabgleich | Seitengebundene `SourceItemListSync`-Instanz; nichtreentrant, Ziel-Snapshot und jüngster wartender Auftrag. Granulares Append erhält Scrollposition. |
| Renderaufträge | Plattformneutraler `SourceBrowserRenderCoordinator` mit injiziertem Dispatcher, aktuellem Modell-Leser und Renderer; Aktivierungskennung verwirft alte Callbacks. Ausführbar testbar ohne MAUI-Instanz. |
| UI | Bestehende Chips, explizite SearchBar-Suche, Lade-/Leer-/Fehler-/Retry-Controls wiederverwenden. Vorbilder: `SourceOverviewPage.xaml`, `SourceSearchTests`, `SourcePagingTests`. Keine internen IDs als Nutzereingabe. |
| Fehlernachweis | Je Defekt rot vor Fix; Antwortbarrieren statt zufälliger Sleeps. Native UIKit-Ursache bleibt gesondert unbewiesen. |
## Programmabläufe

### Öffnen und Wiederöffnung

1. `SourceSelectedMessage` erzeugt neue Sitzung/Requestkennung, lädt Genres und Seite 0 und navigiert wie bisher.
2. `OnAppearing` aktiviert den Coordinator für die Seitenquelle, abonniert einmal und rendert passenden aktuellen Zustand; fehlender Browser löst `SourceBrowserOpenedMessage` aus.
3. Beide Handler geben Kennungen unverändert zurück; `AppUpdate` prüft sie vor jeder Zustandsänderung.
4. Detailrückkehr erhält Zustand/Filter; explizite Menü-Neuauswahl beginnt wie bisher neu. Alte Antworten bleiben ungültig.

### Genre/Suche und verspätete Antwort

1. Bestehende Handler dispatchen; Suche bleibt getrimmt und explizit abgesendet.
2. `ReloadBrowserItems` leert Items, setzt Paging/Laden und neue Requestkennung. Weitere Änderungen dürfen die Ladung überholen.
3. Nur aktuelle Antwort beendet Laden und zeigt Treffer, Leertext oder Fehler; alte Fehler ändern keinen aktuellen Spinner. Identische Suche lädt weiterhin nicht neu; bei Fehler steht Retry bereit.

### Rendern und Reentranz

1. Coordinator vereinigt Renderbedarf; gültiger UI-Callback liest erst bei Ausführung aktuelles Modell und prüft Seitenquelle/Aktivierung.
2. `Sync` verarbeitet stabilen Snapshot. Synchroner Wiederaufruf während Notification merkt nur jüngstes Ziel; nach laufendem Abgleich wird es nachgezogen. Busy-Status auch bei Ausnahme freigeben.
3. Unveränderte Liste ohne Strukturereignis, Append nur `Add` am Ende, Filterwechsel ersetzt Tail. Keine pauschale Unterdrückung nativer Ausnahmen.
4. `OnDisappearing` meldet ab/invalidiert; Wiederöffnung aktiviert neu. Verborgene/fremde Seite dispatcht keine späten UI-Ereignisse. Konstruktor rendert keine fremden Daten vor Query-Properties.

### Pagingfehler und Retry

1. Scrollen fordert nur bei `HasMore` und ohne laufende Ladung nach.
2. Passender Append erweitert einmalig und erhöht `NextPage` ohne Scrollreset.
3. Fehler erhält Items/Seite, beendet Spinner und setzt sichtbaren Footerfehler.
4. Retry lädt dieselbe Seite mit neuer Kennung/Spinner; Erfolg entfernt Fehler. Zwischenzeitlicher Filterwechsel invalidiert Retryantwort.

Beteiligt: `SourceOverviewPage`, Coordinator/Sync, `MvuHost`, `AppUpdate`, `SourceBrowserService`, beide Plattform-EffectHandler.
## Neue Klassen

| Klasse | Typ | Zweck |
|---|---|---|
| `SourceBrowserRenderCoordinator` in `VideoPlayer.Mvu` | Klasse | Testbarer Seiten-Aktivierungs-/Renderauftrag; `Activate`, `Deactivate`, `RequestRender` mit injiziertem Dispatcher, Modell-Leser und Renderer; Methoden ohne Rückgabewert. |
| `SourceBrowserRenderCoordinatorTests` in `VideoPlayer.Maui.Tests` | Testklasse | Kontrollierbare Queue, Sichtbarkeitsepochen, jüngstes Modell, Reentranz, Quellenzuordnung. |
| `SourceBrowsingRegressionTests` in `VideoPlayer.E2E.Tests/Tests` | Testklasse | Kombinierter Nutzerfluss einschließlich Antwortreihenfolge, Wiederöffnung und sichtbarem Fehler/Retry. |

## Änderungen an bestehenden Klassen

### `SourceBrowserState`

Neue Eigenschaften: `SessionId` (`Guid`, leer nur inaktiv), `PendingItemsRequestId` (`Guid?`, null ohne ausstehende Ladung). Vorhandene Fehler-/Lade-/Pagingfelder bleiben Zustandsquelle; keine Persistenz.

### `AppEffect`, `AppMessage`

Genre-Effects/-Antworten erhalten Sitzung, Eintrags-Effects/-Antworten Requestkennung. Keine optionalen Defaults für unkorrelierte Altaufrufe; alle Konstruktorstellen einschließlich Tests/tvOS migrieren. HTTP-Parameter unverändert.

### `AppUpdate`

`NewBrowser`, Auswahl/Öffnen erzeugen Sitzung/initiale Kennung. `ReloadBrowserItems`, NextPage/Retry erzeugen neue Kennung und kohärente Flags. Genreantwort prüft Sitzung; Eintragsantwort prüft Quelle/Kennung/Appendseite **vor** Erfolg/Fehler und löscht abgeschlossene Kennung. Appendfehler sichtbar setzen. Keine Host-/Fremddomänenänderung.

### `ShellAppEffectHandler`, `TvosAppEffectHandler`

`LoadSourceGenresAsync`, `LoadSourceItemsAsync` geben Eingangstokens bei Erfolg/Ausnahme unverändert zurück. `SourceBrowserService`/API-Vertrag unverändert.

### `SourceItemListSync`

Instanz statt statischer Klasse, an genau eine Seiten-Collection gebunden. `Sync(ObservableCollection<SourceMediaItem>, IReadOnlyList<SourceMediaItem>)` bleibt `void`; Busy-/Pending-Snapshot-Zustand und nichtreentrante Verarbeitung ergänzen, granulare Append-Strategie erhalten. Keine neuen Events.

### `SourceOverviewPage`

Je eine Coordinator-/Sync-Instanz; stabile Collection und `mirroredSearchText` behalten. Konstruktor/Lifecycle/`OnModelChanged`/`UpdateUi` verwenden gültige Aktivierung und aktuelle passende Quelle. Handler ignorieren verborgene/fremde Seite. XAML ergänzt AutomationIds für Zustände/Retry, deaktiviert Retry während eigener Ladung; keine neuen Panels.

### `MockVideoServer`, `UiDriver`, Tests

Opt-in Antwortbarriere in `HandleClientAsync` vor Schreiben mit Request-Erkennung/Freigabe/Fehler und sicherem Dispose-Abbruch; Standardpfad unverändert. Screenshot-/Panelgeometriehilfe über vorhandene FlaUI-Abhängigkeit ergänzen. Testkonstruktoren/Verträge an Tokens und Instanz-Sync anpassen, fachliche Assertions erhalten.
## Datenbankmigrationen

Keine.

## Validierungsregeln

| Feld / Objekt | Regel | Fehlerfall |
|---|---|---|
| Interne Antwortkennung | Muss aus ausstehendem Effect stammen und zum aktiven Zustand passen; vor Fehlerverarbeitung prüfen. | Antwort ohne sichtbare Zustandsänderung verwerfen. |
| Seitenquelle / Renderaktivierung | Aktuelle Aktivierung und Quellen-ID müssen passen. | Callback bzw. verspätetes UI-Ereignis verwerfen, fremde Quelle nie anzeigen. |
| `Page` / `Append` | Nullbasierte Seite, bei Append erwartete `NextPage`; bestehende Domain-Regeln erhalten. | Ungültige/veraltete Antwort nicht anhängen. |
| `SearchText`, `GenreId` | Bestehender Domain-Vertrag: getrimmte leere Suche bzw. `null` bedeutet keine Suche; Genre `0`/`null` kein Filter. | Keine neue Wertebereichsverengung an der HTTP-Schnittstelle. |

Keine neue externe Schnittstelle. Quellen sind `SourceBrowserState`, `SourceBrowserService.LoadItemsAsync` und bestehende Effect-Dokumentation, nicht Annahmen des Implementierers.

## Konfigurationsänderungen

Keine. `VIDEOPLAYER_PROFILE` ist bestehende Testisolation, keine neue Produktkonfiguration.

## Seiteneffekte und Risiken

Gemeinsamer MVU-Kern betrifft MAUI und tvOS; beide Handler migrieren, tvOS-`ReloadData` ohne Befund unverändert lassen. Scrollposition, unbestätigte Suche und Detailrückkehr erhalten. Observer-Test beweist keine UIKit-Ursache; weiterer nativer Befund erfordert Reproduktion/Planergänzung. Aktueller Server-Gegenstücktest bleibt Pflicht, kein eigenmächtiges Update. UI-Läufe angekündigt/sequenziell, eigene Profile/Mock-Antworten, keine parallele Desktoparbeit/Builds oder fremden Prozesseingriffe. Keine Paketänderung; abschließende Lizenzprüfung bleibt Lifecycle-Pflicht.

### Stabilitätsbilanz je Schritt

| Schritt | Berührter Bestand / geplanter Regressionsweg | Ausgeführt / Restlücke |
|---|---|---|
| 1 Reproduktion | Quellen-MVU/Sync: neue rote Tests neben Bestand | Ausstehend; Originalgerät unbekannt |
| 2 Korrelation | Genre/Suche/Paging beider Plattformen: Source-/Handler-/Service-Tests | Ausstehend; reale Server-/Appleprüfung fehlt |
| 3 Sync/Render | Scrollposition, Eingabe, Abos, andere Quellen: Sync-/Coordinator-/Vertragstests | Ausstehend; UIKit unbewiesen |
| 4 E2E | Mock-Standardpfad, SourceBrowsing/Search/Paging unverändert | Ausstehend; Interferenz vorher ausschließen |
| 5 Gesamtprüfung | Beide Maui-Lanes, ganze E2E-Suite, Release-Build | Nur Baseline vorhanden, kein Fixbeweis |
| 6 Reale Abnahme | Vollständiger UI-Fluss, aktueller Server, Screenshots | Ausstehend; Serverbereitstellung/Apple offen |
## Umsetzungsreihenfolge

1. **Rotbelege.** Voraussetzung: vorhandene xUnit-Source-/Sync-Tests und Baseline. Erst untenstehende Regressionen auf unverändertem Code schreiben/rot ausführen, dann jeweils fixen. Grüne Vor-Fix-Tests korrigieren; Originaldetails parallel erfragen.
2. **Korrelation/Fehler.** Voraussetzung: rote MVU-Tests. Zustand/Records/beide Handler gemeinsam migrieren; Referenzsuche vervollständigen; neue und bestehende Source-Tests grün.
3. **Sync/Render.** Voraussetzung: roter Observer-Fall und Mvu-Testreferenz. Kontrollierten Alt-Callback-Test vor Extraktion belegen; Coordinator/Tests anlegen, danach Seite/Sync umstellen; Such-/Lifecycle-Verträge erhalten.
4. **E2E.** Voraussetzung: vorhandene Mock/AppFixture/AppInstance/UiDriver und Debug-App. Zuerst Antwortbarrieren/Screenshot-/Geometriehilfen, danach Szenarien; verzögerten Antwortfall auf Vor-Fix-Stand rot und Fixstand grün protokollieren.
5. **Gesamtprüfung.** Voraussetzung: fokussierte Tests grün, Desktopinterferenz ausgeschlossen. Beide Maui-Lanes, ganze E2E-Suite und Windows-Release-Build gemäß Inventar; neue Regressionen blockieren, bekannter Fehler separat.
6. **Reale Abnahme.** Voraussetzung: isolierter Windows-Debug-Prozess, aktueller autorisierter Testserver, Testrolle/Kopplung und erwartete Treffer. A1–A6 sichtbar ausführen/Screenshots prüfen, Kopplung bereinigen; fehlende Voraussetzungen bleiben unbewiesen. Apple nur autorisiert ergänzen. Deutschen `changes.log`-Eintrag und bereinigte Nachweise erstellen.
## Tests

### Neue Tests

Die Namen benennen gemäß `/fix-with-test` das unerwünschte Fehlerverhalten; Assertions fordern das erwartete korrekte Verhalten. **Erster Test wird vor dem Fix geschrieben und muss rot sein.**

| Test / Hilfsmethode | Testklasse | Was wird geprüft / bereitgestellt? |
|---|---|---|
| `UpdateSourceItemsLoaded_GenreAndSearchChanged_LateResponseRestoresOldResults` | `AppUpdateTests_Sources` | Reproduziert unverändert/falsch wirkende Ergebnisliste: alte Ladung Action auslösen, neue Suche/Genre laden, neue Antwort anwenden, alte Antwort zustellen. Erwartet ausschließlich neue Treffer und aktive Filter. Vor Fix rot. |
| `UpdateSourceItemsLoaded_OldAppendHasSamePage_MixesFilterResults` | `AppUpdateTests_Sources` | Alte Folgeseite nach Filterwechsel bei erneut gleicher `NextPage` darf nicht angehängt werden. Vor Fix rot. |
| `UpdateSourceItemsLoaded_StaleError_StopsCurrentLoading` | `AppUpdateTests_Sources` | Alter Replace-/Append-Fehler verändert weder aktuellen Spinner noch Fehler/Items. Vor Fix rot. |
| `UpdateSourceItemsLoaded_AppendFails_HidesRetryError` | `AppUpdateTests_Sources` | Aktueller Pagingfehler erhält Daten/Seite und setzt sichtbaren Fehler; Retry neue Kennung, Erfolg entfernt Fehler. Vor Fix rot. |
| `UpdateSourceItemsLoaded_ReopenedSameSource_AcceptsPreviousSession` | `AppUpdateTests_Sources` | Neue Auswahl derselben Quelle verwirft vorherige Erfolgs-/Fehlerantwort; doppelte Antwort eines abgeschlossenen Requests bleibt wirkungslos. |
| `UpdateSourceGenresLoaded_SourceReopened_AcceptsPreviousGenres` | `AppUpdateTests_Sources` | A→B→A bzw. A erneut: nur aktuelle Sitzung darf Genres ersetzen. |
| `Sync_ReenteredDuringAdd_CorruptsVisibleResults` | `SourceItemListSyncTests` | Observer ruft während erstem Add erneut Sync mit anderem Ziel auf; Endliste entspricht exakt letztem Ziel, keine Duplikate/Ausnahme. Mit einem und mehreren Observern; vor Fix rot. |
| `Sync_ReenteredDuringRemove_AppliesObsoleteTail` | `SourceItemListSyncTests` | Reentranz bei Entfernen/Leeren und mehrere Ziele; jüngster Stand gewinnt, Event-Indizes bleiben gültig. Vor Fix rot. |
| `RequestRender_DeactivateReactivate_RendersOldSnapshot` | `SourceBrowserRenderCoordinatorTests` | Kontrollierte Queue hält Auftrag über Deaktivierung/Reaktivierung; alter Auftrag wird ignoriert, neuer rendert aktuellen passenden Zustand. Reproduktion der bisherigen Callback-Sequenz vor Umstellung festhalten. |
| `RequestRender_Reentered_CreatesNestedRender` | `SourceBrowserRenderCoordinatorTests` | Während Render neuer Bedarf; keine verschachtelte Renderausführung, kein verlorener letzter Zustand. |
| `RequestRender_QueuedModels_UsesLatestMatchingSource` | `SourceBrowserRenderCoordinatorTests` | Mehrere Modellstände und Quellenwechsel, kein fremder Browser; inaktive Seite ohne Render. |
| `SourceLoads_RoundTripCorrelation_OnSuccessAndFailure` | vorhandene Handler-Vertragstests bzw. entsprechende neue Tests | Beide Handler geben unverändert Eingangskennungen zurück; Fehlerrouten eingeschlossen. |
| Antwortbarrieren mit Request-Erkennung/Freigabe/Fehler und Cancellation | `MockVideoServer` | Deterministisch alte Antwort hinter neue verschieben; keine Hänge bei Testende. |
| App-Fenster-Screenshot und Panel-Bounds-Prüfung | `UiDriver` | Bereinigte UI-Belege und vollständig im Container liegende Meldung/Retry statt Desktopaufnahme. |

### Betroffene bestehende Tests

| Test / Testklasse | Grund der Anpassung |
|---|---|
| `AppUpdateTests_Sources` und alle Konstruktorstellen der geänderten Records | Explizite Sitzung/Request-Kennung aus erzeugten Effects in Testantworten zurückführen; keine hart codierte unkorrelierte Antwort. |
| `SourceItemListSyncTests` | Instanz pro Collection; bisherige Append-/Präfix-/No-Op-/Leer-Assertions erhalten. |
| `SourcesContractTests`, `SourceOverviewSearchContractTests` | Geänderte Sync-/Render-Verdrahtung, vorhandenen Suchtextschutz weiter prüfen. |
| `PageLifecycleContractTests` | SourceOverview-spezifische Aktivierungsprüfung ergänzen; andere Seiten nicht migrieren. |
| `TvOsBrowsingContractTests` und Handler-Verträge | Tokenweitergabe ergänzen; bestehende tvOS-Navigation/Renderingverträge erhalten. |
| `SourceBrowserServiceTests` | Keine fachliche Änderung erwartet; unverändert als Vertragsschutz ausführen. |

### E2E-Tests (primärer Funktionsnachweis)

Testdaten: synthetische Quelle „Filme", Genres „Action" und „Abenteuer" plus „Alle"; mindestens 45 deterministisch benannte Einträge, disjunkte Genre-/Suchtreffer und Suchwort „Stern". Zu Beginn Zustand und erwartete Titelmengen im Test festlegen. Vollständige Aktionsfolge über echte Seiten/Controls, Return und UIA-Scrollen; Developer-API nur vorhandene Controlinteraktion/Beobachtung, niemals direkter Model-Dispatch als Ersatz für den Nutzerfluss. Modell-/Requestprüfungen müssen durch sichtbare UI-Zustände ergänzt werden.

| Priorität | Szenario | Testdatei / Testklasse | Abgedecktes Akzeptanzkriterium | Warum E2E nötig ist |
|---|---|---|---|---|
| Pflicht | `Filme_GenreSearchReopenScroll_RemainsResponsive`: koppeln/anmelden → Filme → Action → Stern tippen/Return → Alle → Abenteuer → Startseite → Filme erneut → bis Folgeseiten scrollen → Eintrag öffnen/zurück | `SourceBrowsingRegressionTests.cs` | A1/A2; passende Titel/Filterzustände, neue Menüauswahl initialisiert wie Bestand, Paging ohne Absturz/Sprung | Bindings, MainThread, echte CollectionView und Seitenlebenszyklus fehlen im Reducertest. |
| Pflicht | `Filme_LateResponses_DoNotRestorePreviousResults`: Barriere hält alte Action-/Suchantwort, jüngere Suche/Genre zuerst liefern, danach Altantwort freigeben; auch beim Wiederöffnen | gleiche Klasse | A3; sichtbare Titel bleiben aktuell, alter Fehler beendet Spinner nicht | Vollständiger Request→UI-Weg und Callbackreihenfolge. |
| Pflicht | `Filme_NoResultsAndLoadFailure_ShowStateAndRetry`: leeres Ergebnis, Erstladefehler, Retry-Erfolg | gleiche Klasse | A4; sichtbare, bedienbare Zustände | Nutzer muss verstehen, warum keine Treffer sichtbar sind und wie es weitergeht. |
| Pflicht | `Filme_PagingFailure_RetryKeepsItemsAndPosition`: Seite 1 fehlschlägt, sichtbaren Footer-Retry auslösen, Erfolg nachladen; während Retry Filter ändern | gleiche Klasse | A5; kein stilles Stehenbleiben, keine falschen Anhänge | Footer/Retry/Scrollposition gemeinsam nur in UI nachweisbar. |
| Pflicht | `Filme_ReopenDuringPendingLoad_IgnoresPreviousPageCallbacks`: Navigation bei wartender Antwort, Wiederöffnung, dann alte Antwort freigeben | gleiche Klasse | A6; kein versteckter/fremder Render und App weiter bedienbar | Queue, Seiteninstanzen und Sichtbarkeit sind Laufzeitverhalten. |

Für `ErrorPanel` und `FooterErrorPanel`: BoundingBox-Assertions, dass Text und Retry vollständig innerhalb ihres sichtbaren Containers und Appfensters liegen. Vorhandene Panels werden genutzt, kein neuer Dialog. Unter Windows können virtualisierte Poster im UIA-Baum fehlen: dann vorhandenen Developer-UI-Baum plus manuell geprüften Appfenster-Screenshot für sichtbare Titel verwenden und die UIA-Lücke benennen; reine `SourceBrowserItemTitles`-Assertions reichen nicht als Sichtnachweis.

| Bestehender E2E-Test | Anpassung / Regression |
|---|---|
| `SourceBrowsingTests` | Happy Path/Genreanzeige weiter ausführen; gegebenenfalls neue AutomationIds nutzen, fachliche Erwartungen unverändert. |
| `SourceSearchTests` | Unbestätigte Eingabe und Detailrückkehr unverändert nachweisen. |
| `SourcePagingTests.NextPageLoad_KeepsScrollPosition` | Unverändert Pflicht; Position > 0 und korrekte Titel/Seiten weiterhin prüfen. |
| Gesamte E2E-Suite | Mock-Standardpfad darf nicht durch opt-in Antwortbarrieren verändert werden; bekannten Playlistfehler separat ausweisen. |

## Akzeptanzszenarien

| # | Auslöser / Ausgangszustand | Vollständiger Ablauf, Warten und Wiederaufnahme | Sichtbare Wirkung / Nachweis |
|---|---|---|---|
| A1 | Filme öffnen; frisches Profil ohne Kopplung/Sitzung | Einrichtung→Kopplung→Anmeldung→Filme→Action→„Stern“/Return→Alle→Abenteuer; Spinner bis passender Antwort | Erwartete Titel/Filter oder Leertext; E2E+reale Screenshots |
| A2 | Startseite/Filme erneut; A1 abgeschlossen | Startseite→Menü Filme→erste Seite abwarten→45 Einträge erscrollen→Detail/zurück | Bedienbar, korrekte Sitzung/Folgeseiten, Scrollposition; E2E+reale Sichtprüfung |
| A3 | Genre/Suche während alter Ladung | Neue Antwort liefern, alte Erfolg-/Fehlerantwort freigeben; Variante aktuelle Ladung noch wartend | Kein Rücksprung/alter Fehler; aktueller Spinner bleibt; Rot/Grün+E2E |
| A4 | Suche ohne Treffer bzw. Erstladefehler | Leerantwort→Leertext; Fehler→Meldung/Retry→Klick→Spinner→Erfolg | Eindeutiger Zustand, wirksamer Retry; E2E/Screenshots |
| A5 | Scrollen; 20 Treffer, Seite1 fehlt | Fehler→Footer-Retry→Spinner→Erfolg; Variante Filterwechsel während Retry | Items/Position bleiben, genau einmal anhängen, keine Fremdtreffer; E2E/Geometrie |
| A6 | Verlassen bei wartender Antwort/Callback | Startseite→Filme, neue Aktivierung, alte Antwort freigeben, neue Antwort beendet Laden | Kein fremder/alter Render, weiterhin bedienbar; Coordinator/Sync+E2E, native Lücke offen |
### Nachweisumgebung und reale Abnahme

Jeder Nachweis erhält im Abnahmedokument Snapshot-ID, exakten Commit/Dirty-Status, Appversion, OS/SDK/Runtime, wirksame Konfiguration, Serverversion/-modus, Testdaten, Kontenrolle, Zielabweichungen, Zeitpunkt mit Zeitzone und geprüfte lokale Umgebungsrevision. Keine Geheimnisse/Infrastrukturdetails. Pflichtfelder des Betriebsvertrags vollständig ausfüllen.

| Snapshot | Festlegung / Status |
|---|---|
| `PLAN-2026-12-29` | Codeinspektion auf `ef451ab8cbdd543272314ce80f33f5b5d603f05c`, Dokumente zusätzlich; Windows, SDK11.0.101/Runtime10.0.16 laut Baseline; keine Dienste, Code/Testdaten, Repo-Leser; keine Laufzeitreproduktion; r3, 2026-12-29. |
| `REG-RED` / `REG-GREEN` | Vor-Fix-/Fixstand und tatsächliche Testumgebung beim Lauf eintragen; noch unbewiesen. |
| `UI-MOCK` | Windows-Debug, isoliertes Profil, sequenziell, synthetischer Filme-Bestand/Antwortbarrieren; kein realer Server/UIKit; noch unbewiesen. |
| `UI-SERVER` | Fixstand, aktuelle autorisierte Serverversion, Testrolle/-kopplung, bestätigte Treffer; noch unbewiesen. |
| `APPLE-UI` | Erst bei autorisierter Ausführung konkretes Gerät/OS/Build/Datenstand eintragen; derzeit unbewiesen. |

Screenshots: geladene Filme, Action, Suche, Abenteuer, Wiederöffnung, Paging, Leerzustand, Fehler/Retry. Nur Test-App-Fenster ohne Codes/Anmeldedaten; Bilder wirklich ansehen und erwartete/tatsächliche Titel protokollieren. Serverversion/Kopplung vorher prüfen, Bereinigung danach dokumentieren. Ohne aktuellen Server bleibt vollständige Abnahme offen; fehlende Apple-Reproduktion bleibt ausdrückliche Plattformlücke.
## Zurückgestellte Informations- und Abnahmenachweise

Die folgenden Informations-/Zugangsfragen ändern den fachlichen Scope nicht. Synthetische Korrektur und Windows-E2E können unabhängig beginnen; fehlende Belege bleiben bis zur jeweiligen Abnahme offen.

| # | Offener Punkt | Empfohlener Vorschlag |
|---|---|---|
| 1 | Originalsuchtext, erwartete Treffer, minimale Schritte, Häufigkeit und damaliger Server-/Netzzustand | Nutzerangaben erfragen; bis dahin deterministischer „Stern“-Testbestand. Keine Gleichsetzung mit Originalreproduktion. |
| 2 | Originalgerät/OS/Appbuild und autorisierter Apple-Prüfweg | Metadaten erfragen und Geräteprüfung vereinbaren; ohne Freigabe ausschließlich Windows prüfen, native Lücke ausweisen. |
| 3 | Verfügbarkeit aktuellen lokalen Servers mit Testrolle/Kopplung | Betreiber stellt aktuellen Teststand bereit/freigibt. Kein eigenmächtiges Update oder Produktionsausweichweg; Gegenstück-Abnahme bis dahin blockiert. |

Technisch festgelegt, keine Nutzerentscheidung: Reentranz vor Fix durch Observer-Test belegen; alte Callback-Sequenz vor Coordinator-Umstellung mit kontrollierter Queue reproduzieren; virtualisierte Titel zusätzlich sichtbar per geprüftem Screenshot nachweisen. Bekannten Playlist-Baselinefehler separat führen und jede neue Regression beheben. Geklärt: Basisbranch `staging`, Windows-Debug-Testweg, SDK/Runtime, Profilisolation, sequenzieller Desktop, kein Produktionszugriff und keine eigenmächtigen Serverupdates.



## Nutzerentscheidung zur Fortsetzung (2026-12-29)

Nutzerantwort: "ja, schau erst mal, ob du hier in windows das problem nachvollziehen kannst". Zunächst auf unverändertem Produktivcode die Windows-Reproduktion mit isoliertem Profil und synthetischen Testdaten untersuchen. Noch keinen Fix anwenden. Originalgeräte- und aktuelle Servernachweise bleiben unbewiesen; kein Verzicht und keine vollständige Abnahme. Nach dem Reproduktionsversuch Ergebnis berichten.

## Offene Punkte

Keine ungeklärten Entscheidungen für den freigegebenen ersten Windows-Reproduktionsschritt. Die oben aufgeführten fehlenden Informationen bleiben als Nachweislücken bestehen.
