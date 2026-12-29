# Windows-Reproduktion Issue 113

## unbewiesen

- Der native Originalabsturz ist auf Windows nicht belegt; UIKit steht hier nicht zur Verfügung. Kein Fix angewendet.
- Ob das kombinierte Scroll-Timeout bei 60/114 ein Produktfehler oder eine Grenze der UIA-Scrollsteuerung ist, ist unbewiesen. Das Testmodell enthält 60 Titel; der sichtbare Viewport liegt am Ende dieser 60 Titel. Requests, interner Paging-Zustand und Nutzer-Scrollalternative wurden nicht zusätzlich instrumentiert.
- Originalabsturz auf unbekanntem Apple-Gerät und aktueller realer Server bleiben ungeprüft.

## kaputt

- Die kontrolliert verspätete ältere Action-Antwort überschreibt nach neuer Abenteuer-Antwort die sichtbare Ergebnisliste: Bei ausgewähltem „Abenteuer“ zeigt das Appfenster Action-Titel. Der zugehörige Vor-Fix-Test ist rot (1/1 fehlgeschlagen).
- Auftragsfremder Playlist-Baselinefehler siehe Inventar; wird hier nicht repariert.

## unbekannt

- Originalsuchtext, Gerät, OS, installierter Build, minimale Schritte, erwartete Treffer und damaliges Netzwerk.

## Snapshot `WIN113-2026-12-29`

HEAD `ffa2eedd754fca95b1a802d07ccf2a80d1682484`, Produktivcode unverändert gegenüber `ef451ab8cbdd543272314ce80f33f5b5d603f05c`. Vorhandene Dirty-Datei: `todo.md`. Neue Harness-/Test- und Berichtsänderungen werden unten vollständig aufgeführt. Windows Desktop, SDK 11.0.101, Testhost .NET 10.0.16, App Windows/WinUI Debug unverpackt; E2E-Projekt Release. Eigene zufällige `VIDEOPLAYER_PROFILE=e2e-…`, Mock bindet Loopback-Port 0, keine Produktion. Synthetische Testrolle ohne Adminrechte; keine realen Konten/Medien. Laut vollständig gelesener Umgebungsbeschreibung der Entwicklungsmaschine r3, geprüft 2026-12-29. Paritätsdelta: Debug/Developer-API, Mock, frische Profile, Windows statt unbekannter UIKit-Plattform; kein aktueller Servernachweis.

| Snapshot | Anwendung / Version oder Commit | Betriebs-/Laufzeitumgebung | relevante Konfiguration | externe Dienste | Test-/Seed-Daten | Rechte / Kontenrollen | Zielabweichungen | lokale Beschreibungsrevision / Zeitpunkt |
|---|---|---|---|---|---|---|---|---|
| `WIN113-2026-12-29` für alle folgenden Läufe | HEAD `ffa2eedd`, Produktivcode `ef451ab` unverändert; Test-/Harness-Diff wie unten | Windows Desktop, SDK 11.0.101, Testhost .NET 10.0.16, App Windows/WinUI Debug unverpackt | E2E Release; isoliertes `VIDEOPLAYER_PROFILE`, Developer-API; sequenziell | Lokaler synthetischer HTTP-Mock, zufälliger Loopback-Port; kein realer Server | 114 Filme: 48 Action, 48 Abenteuer, 18 Neutral; disjunkte Genre-IDs, je 9 Stern-Treffer in Action/Abenteuer | Synthetische Testrolle, keine realen Medien oder Konten | Windows statt unbekannter UIKit-Plattform; Mock statt aktuellem Server; Debug/Developer-API | Laut Umgebungsbeschreibung der Entwicklungsmaschine r3, geprüft 2026-12-29; Ersatzlauf 12:46–12:50 UTC |

## Struktur und Isolation

Vor Änderungen `AGENTS.md` in Repository, Vorfahren und entlang Zielpfaden gesucht: keine vorhanden. Bestehende Ablagemuster: `VideoPlayer.E2E.Tests/Tests/SourceBrowsingTests.cs`, `SourceSearchTests.cs`, `SourcePagingTests.cs`; Helpers `Support/MockVideoServer.cs`, `Support/UiDriver.cs`; Bericht neben `inventory.md`/`plan-check.md`. Keine neue Ablagestruktur für Code. Rohlogs/TRX/Screenshots lokal unter ignoriertem `.work/issue113`; veröffentlichbare Screenshots erst nach individueller Sichtung übernehmen.

Alle Test-/App-Läufe sequenziell. Vor Start kein `VideoPlayer.Maui`/Testhost; vorhandene dotnet-Prozesse gehören anderen Anwendungen und wurden nicht beendet. Mock/DevAPI verwenden systemvergebene Ports; AppFixture isoliert Profile und entfernt sie bei Dispose. Keine Serverupdates/Produktionseingriffe.

## Ersatzlauf: ausgeführte Nachweise

Snapshot `WIN113-2026-12-29`, Testcode zusätzlich `SourceBrowsingRegressionTests.cs`, Änderungen an `MockVideoServer.cs` und `UiDriver.cs`; Produktivcode-Diff gegen `ef451ab` für `VideoPlayer.Maui`, `VideoPlayer.Mvu`, `VideoPlayer.ApiClient`, `VideoPlayer.Storage` und `VideoPlayer.TvOS` erneut geprüft: leer. Der vorherige Agent beendete den Bestandsfilter für `SourceBrowsingTests`, `SourceSearchTests` und `SourcePagingTests`: Exit 0, 7/7 bestanden, 0 übersprungen; selbst aus `.work/issue113/source-baseline.log` und TRX geprüft. Die ursprüngliche Befehlszeile liegt im Rohlog nicht vor und wird nicht als exakter Aufruf behauptet. Rohbelege enthalten lokale Pfade und bleiben ignoriert.

Der Ersatzlauf führte `dotnet test VideoPlayer.E2E.Tests/VideoPlayer.E2E.Tests.csproj -c Release --no-restore --filter "FullyQualifiedName~SourceBrowsingRegressionTests.Filme_GenreSearchReopenScroll_RemainsResponsive" --logger "trx;LogFileName=issue113-flow.trx" --results-directory .work/issue113/flow` aus: Exit 1, 0/1 bestanden, 0 übersprungen, nach acht Scrollaufrufen Timeout bei 60/114 statt geforderten 114; App-Crash nicht beobachtet. Darauf wurde ausschließlich das Test-Scrollbudget von 8 auf 30 erhöht und ein Timeout-Screenshot ergänzt. Zweiter Aufruf mit gleichem Filter, `LogFileName=issue113-flow2.trx`, `--results-directory .work/issue113/flow2`: Exit 1, 0/1 bestanden, 0 übersprungen; nach 30 Scrollaufrufen und 30 Sekunden Abschlusswartezeit weiter 60/114. Rohbelege: `.work/issue113/flow.log`, `.work/issue113/flow2.log`, jeweilige TRX und Screenshots/Modell-JSON unter `.work/issue113/screenshots/`. Der erste nicht eskalierte Aufruf kam wegen verweigerten SDK-Lesezugriffs nicht bis zum Testlauf; der Wiederholungsaufruf mit SDK-Zugriff lief durch.

Erwartung nach Startseite → Filme erneut: „Alle“, leere Suche und sichtbare ungefilterte Titel, beim Scrollen alle 114; App bleibt bedienbar. `flow-07-reopened.png` zeigt am Listenanfang Action-Titel, passend zu den ersten Titeln im zugehörigen Modell. `flow-scroll-timeout.png` zeigt nach Scrollen am unteren sichtbaren Ende Abenteuer-Titel, passend zum Ende der 60 Titel im Modell. Diese Bilder belegen **keine** UI/Modell-Divergenz. `flow-05-abenteuer.png` zeigt vorher korrekt „Abenteuer“/„Stern“ mit Abenteuer-Titeln. Der Grund für das Stocken bei 60/114 ist nicht belegt. Die App hat sich in beiden Läufen nicht beobachtbar beendet; die Tests endeten am Timeout und räumten die App auf.

Der Ersatzlauf führte danach sequenziell `dotnet test VideoPlayer.E2E.Tests/VideoPlayer.E2E.Tests.csproj -c Release --no-restore --filter "FullyQualifiedName~SourceBrowsingRegressionTests.Filme_LateResponses_DoNotRestorePreviousResults" --logger "trx;LogFileName=issue113-late.trx" --results-directory .work/issue113/late` aus: Exit 1, 0/1 bestanden, 0 übersprungen, Dauer 19 Sekunden. Der Mock hielt die ältere Action-Seite-0-Antwort zurück, lieferte neuere Abenteuer-Treffer und gab dann Action frei. Vor Freigabe zeigen Modell und individuell geöffnetes Appfenster `late-01-new-abenteuer.png` den ausgewählten Abenteuer-Chip und Abenteuer-Titel. Nach Freigabe bleibt im Modell Genre-ID 8 gewählt, aber alle 20 Ergebnis-Titel beginnen mit „Action“. Das individuell geöffnete Appfenster `late-02-old-action-under-abenteuer.png` zeigt ebenfalls den ausgewählten Abenteuer-Chip zusammen mit sichtbaren „Action Stern 01–09“. Dies ist ein reproduzierter falscher **sichtbarer** Listenstand auf Windows; die App blieb bis zum Testende aktiv. Rohbeleg `.work/issue113/late.log`, TRX unter `.work/issue113/late/`, Bild- und Modellpaare im ignorierten Screenshotordner. Die lokalen Rohdateien werden wegen Randbereichen und Pfadangaben nicht ins Repo kopiert.

## Bildprüfung und Ergebnisgrenze

Alle zehn Bilder aus dem zweiten Fluss und dem Altantwort-Test einzeln geöffnet: `flow-01-filme` zeigt „Alle“/Action-Anfang, `flow-02-action-scrolled` Action 37–48, `flow-03-alle` Action-Anfang, `flow-04-suche` Suchtext „Stern“/Action-Anfang, `flow-05-abenteuer` Abenteuer/Stern 01–09, `flow-06-alle-suche` Alle/Stern mit Action-Anfang, `flow-07-reopened` Alle/leere Suche mit Action-Anfang, `flow-scroll-timeout` Alle/leere Suche mit Abenteuer am Ende der 60 geladenen Einträge. Nur `late-01-new-abenteuer` → `late-02-old-action-under-abenteuer` beweist den sichtbar falschen Wechsel. Alle PNG-/JSON-Paare sind unter dem ignorierten lokalen Pfad `.work/issue113/screenshots/`; die Bilder zeigen schmale Desktop-Randbereiche und sind deshalb keine freigegebenen Repo-Anhänge. Der Bericht hält die bereinigten Beobachtungen fest.

**Ergebnis:** Windows-Crash reproduziert: **nein** (in diesen Läufen nicht beobachtet). Falscher sichtbarer Listenstand reproduziert: **ja**, bei kontrollierter Altantwort; der berichtete spontane Originalablauf ohne Antwortbarriere erzeugte diesen sichtbaren Zustand hier nicht. Kombinierter Scroll-Endzustand: **unbewiesen** wegen 60/114 und begrenzter UIA-Scrollsteuerung. UIKit-/Originalgerät, aktuelle Serverkopplung und Ursache bleiben offen. Keine vollständige Abnahme, kein Fix, kein Reproduktions- oder Abschlusscommit; HEAD ist der bestehende Planungscommit.
