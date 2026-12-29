# Umsetzungsplan: Veraltete Quellenantworten verwerfen

## unbewiesen

- Fix, Grünnachweise und reale Debug-App-Abnahme stehen aus. Originalgeräteabsturz und aktueller Server-Gegenstücktest bleiben unbewiesen; Windows beweist keine UIKit-Korrektheit.

## kaputt

- Windows-Vor-Fix-Test `Filme_LateResponses_DoNotRestorePreviousResults`: ältere Action-Antwort ersetzt sichtbar neuere Abenteuer-Treffer. Beleg: [Windows-Reproduktion](windows-reproduction.md), Snapshot `WIN113-2026-12-29`.
- Kombinationsscrolltest bleibt rot bei 60/114; Ursache offen. Bekannter Playlist-Baselinefehler bleibt separat: [Inventar](inventory/tests.md), `E2E-2026-12-29`.

## unbekannt

Originalgerät/OS/Build, Originalsuchtext, minimale Crash-Schritte und Zusammenhang mit Altantworten; Ursache des Scroll-Timeouts; Verfügbarkeit aktueller Server-/Apple-Nachweise.

## Übersicht und Auftrag

Die Nutzerentscheidung vom 2026-12-29 in [requirement.md](requirement.md) autorisiert die Korrektur des belegten Altantwortfehlers. Dieser Teilplan ersetzt den bisherigen Gesamtplan für den nächsten Umsetzungsschritt. [plan.1.md](plan.1.md) und [plan-check.1.md](plan-check.1.md) bewahren den vorigen Stand; dessen Prüfung ist keine Prüfung dieses Plans. Keine erneute Freigabefrage für diesen Teilumfang.

### Systemform, Triage und Pflichtstufe

Oberfläche mit asynchronen Quellenabrufen, **Stufe 3**; laut Umgebungsbeschreibung der Entwicklungsmaschine r3, vollständig gelesen/geprüft 2026-12-29.

| Kriterium | Ja/Nein | Begründung |
|---|---|---|
| Unbeaufsichtigter Dauerbetrieb/eigenständige Ereignisreaktion | Nein | Benutzer löst begrenzte Quellenladungen aus. |
| Zeitliche/umgebungsbedingte Korrektheit | Nein | Antwortreihenfolge innerhalb einer UI-Interaktion; kein Langzeit-, Tokenablauf- oder Degradationsclaim. |
| Wiederanlauf nach Prozessende/Wirt-Neustart/Netzverlust | Nein | Seitenwiederöffnung und einzelner Retry, kein persistenter Wiederaufsetzmechanismus. |
| Mehrgliedrige Wirkung über System-/Verantwortungsgrenzen | Ja | Benutzer → MVU → Plattformhandler → API/Server → Modell → sichtbare Liste. |

Mit einem Ja nicht dienstförmig: Dienstmatrix, Kill-/Neustart-Injektionen, Kalenderzeitgatter und unbeaufsichtigte Sonde/Alarm sind nicht anwendbar; fachliche UI-/Fehlernachweise bleiben Pflicht. Stufe bei Abnahme erneut prüfen.

## Scope-Klärung

| Feld | Festlegung |
|---|---|
| Verarbeitungseinheit | Aktive Quellensitzung, Genreabruf und jeweils gültiger Eintragsabruf. |
| Auslöser | Quellenauswahl/-wiederherstellung, Genre-/Suchwechsel, Paging, Retry, erneute Auswahl derselben Quelle. |
| Wirkung | Nur aktuell erwartete Antworten ändern Items, Genres, Fehler, Ladeflags oder Paging. Aktuelle Antworten werden weiterhin verarbeitet. |
| Fehlende Objekte | Fehlenden Browser beim gültigen Öffnen erzeugen; Detailrückkehr zur gleichen Quelle verwendet Zustand weiter; explizite Menüauswahl erzeugt neue Sitzung. Fehlende Verbindung nutzt vorhandene Einrichtung. Keine Treffer zeigen bestehenden Leerzustand, Genrefehler bisherigen Alle-Fallback. Ohne ausstehenden Request Antwort verwerfen. |

**Abgrenzung:** Freigegeben ist Request-/Sitzungskorrelation einschließlich Erfolg, Fehler, Paging, Retry und Wiederöffnung. Sync-/Render-Refactoring, neuer Pagingfehler-UI-Ablauf und Behebung des ungeklärten 60/114-Stalls sind zurückgestellt. Der ursprüngliche Crashauftrag bleibt offen; diese Begrenzung ist kein Verzicht auf Originalgeräte-/Servernachweise. API, Datenbank, Pakete und Produktkonfiguration bleiben unverändert.

**Scope-Ausschlüsse: bestätigt am 2026-12-29** durch den bereits autorisierten Teilauftrag in `requirement.md`, Abschnitt „Nutzersteuerung nach Windows-Reproduktion“. Die Zurückstellung von Sync-/Render-Refactoring, neuem Pagingfehler-UI-Ablauf und 60/114-Stallbehebung fokussiert diesen Schritt auf den belegten Altantwortfehler. Keine erneute Nutzerfrage erforderlich; Originalcrash, aktueller Server und native Apple-Ausführung bleiben offene spätere Nachweise.

## Design und Programmabläufe

Interne frische `Guid`-Kennungen identifizieren Versuche; keine Kryptographie oder Sicherheitsbehauptung. Quelle/Filter/Seitennummer allein unterscheiden wiederholte gleiche Abrufe nicht. Korrelation ist verpflichtend, ohne Default für unkorrelierte Altaufrufe; Cancellation ist kein Ersatz.

1. `NewBrowser` erzeugt eine neue Sitzung sowie ausstehende Genre-/Eintragskennungen. `UpdateSourceSelected` und Wiederherstellung geben genau diese Kennungen in Effects weiter. `UpdateSourceBrowserOpened` erhält bei Detailrückkehr den bestehenden Zustand.
2. `ReloadBrowserItems` und NextPage/Retry erzeugen **für jeden tatsächlichen Versuch** eine neue Eintragskennung. Filter A→B→A, erneute gleiche Quellenauswahl und Retry derselben Seite dürfen keine alte Kennung wiederverwenden. Bestehende No-op-Regeln für unveränderte Suche/Genre bleiben erhalten.
3. Beide Plattformhandler übertragen Kennungen aus dem eingegangenen Effect unverändert in Erfolg, Exception-/Fehlerantwort und Genre-Fallback; niemals aus inzwischen geändertem Modell lesen.
4. `UpdateSourceItemsLoaded` prüft aktive Quelle, ausstehende Kennung und erwartete Seite/Append-Modus **vor jeder** Änderung, auch vor Fehlerflags. Veraltete Antworten liefern unverändertes Modell ohne Effekte. Akzeptierte Antwort verbraucht die Kennung, damit Duplikate wirkungslos sind; aktuelle Erfolgs-/Fehlerbehandlung bleibt erhalten.
5. `UpdateSourceGenresLoaded` prüft Quelle und ausstehenden Genreabruf bzw. Sitzung mit verbrauchbarem Pending-Zustand. Wiederöffnung A→B→A sowie doppelte Antworten/Fallbacks ändern keine neue Sitzung.

Aktuelle Ladung zeigt bestehende Spinner; nur ihre Antwort beendet sie. Aktueller Erstladefehler erlaubt bestehenden Retry, aktueller Appendfehler erhält Daten/Seite und bestehenden Wiederholungsweg. Jede Wiederholung erhält eine neue Kennung. Keine neue Fehlerdarstellung oder Änderung des Scrollmechanismus.

## Klassen und Fundstellen

Keine neue Produktklasse nötig. Bestehende Records/Reducer werden erweitert; keine neuen Events. Repositoryweite Referenzsuche vor Abschluss wiederholen; kein `inventory/querschnitt.md` vorhanden.

| Fundstelle | Änderung / Entscheidung |
|---|---|
| `VideoPlayer.Mvu/SourceBrowserState.cs` | `SessionId`, `PendingItemsRequestId`, verbrauchbare Genrekennung (jeweils `Guid`/`Guid?`); bei Bedarf erwartete Seite/Append-Metadaten. Inaktiv/abgeschlossen: keine Pending-Kennung. |
| `VideoPlayer.Mvu/AppEffect.cs`, `AppMessage.cs` | `LoadSourceItemsEffect`/`SourceItemsLoadedMessage` sowie Genre-Paar um erforderliche Korrelation erweitern. |
| `VideoPlayer.Mvu/AppUpdate.cs` | Alle vier Effect-Erzeugungswege: Auswahl, Wiederherstellung, Reload, NextPage; Retry nutzt diese Wege. Beide Antwort-Reducer prüfen/verbrauchen Kennung. |
| `VideoPlayer.Maui/Services/ShellAppEffectHandler.cs` | `LoadSourceGenresAsync`, `LoadSourceItemsAsync`: Erfolg/Fehler/Fallback migrieren. |
| `VideoPlayer.TvOS/Services/TvosAppEffectHandler.cs` | Dieselben beiden Methoden vollständig migrieren. |
| `VideoPlayer.Maui.Tests/AppUpdateTests_Sources.cs` | Alle Antwortkonstruktoren und Effect-Erwartungen migrieren; Kennungen aus tatsächlichen Effects übernehmen. |
| `SourcesContractTests.cs`, `TvOsBrowsingContractTests.cs` im Maui-Testprojekt | Handlerweitergabe für alle Routen absichern; weitere Referenztreffer ebenfalls migrieren. |
| `SourceBrowserService`, API/Storage, `SourceItemListSync`, `SourceOverviewPage`, tvOS-Rendering | Unverändert: externe Verträge, Listenabgleich und Darstellung sind nicht Gegenstand dieses Fixes. |

Validierung: fremde/fehlende/verbrauchte Kennung verwirft ausschließlich die Antwort. Domain-Konventionen (`Page` nullbasiert, Genre 0/`null`, leere Suche) bleiben unverändert. Keine Migration und keine Konfigurationsänderung.

## Umsetzungsreihenfolge und Tests

1. **Rot vor Fix:** vorhandenen E2E-Rotbeleg bewahren; deterministische Reducerregressionen auf unverändertem Produktivcode ergänzen und rot belegen. Voraussetzung: bestehende Source-Tests und Windows-Harness.
2. **Korrelation:** Zustand, Records, Reducer und beide Handler zusammen migrieren. Voraussetzung: Rotbelege; keine neuen Pakete. Fokussierte Tests grün, alle Konstruktorstellen prüfen.
3. **Windows-Nachweis:** gezielten Altantworttest und bestehende Quellen-E2E ausführen, anschließend reale Debug-App prüfen. Voraussetzung: isoliertes Profil, sequenzieller Desktop, vorhandener Mock/`UiDriver`. Antwortbarrieren wiederverwenden; nur bei notwendigem Szenario gezielt ergänzen.
4. **Regression/Abnahme:** beide Maui-Lanes, Windows-Release-Build und gesamte E2E-Suite; bekannte Fehler separat berichten. Snapshot/Stabilitätsbilanz und deutschen `changes.log`-Eintrag erstellen. Aktueller Server und Originalplattform bleiben eigene offene Nachweise.

| Test / Szenario | Nachweis |
|---|---|
| `UpdateSourceItemsLoaded_GenreAndSearchChanged_LateResponseRestoresOldResults` zuerst rot | Neue Antwort anwenden, alte ersetzen lassen; Erwartung: ausschließlich aktuelle Treffer. |
| Altfehler bei laufendem Replace/Append | Fehler/Items/Spinner/Seite unverändert, auch bei gleicher Quelle/Seite. |
| Filter A→B→A; alter Append mit erneut gleicher Seite | Kein Mischen oder Rücksprung; frische Kennung pro Versuch. |
| Gleiche Quelle erneut; Quelle A→B→A; Genre-Erfolg/Fallback | Alte Sitzung wirkungslos, gültige Genres weiterhin übernommen. |
| Duplikate von Erfolg/Fehler/Genreantwort | Einmalige Verarbeitung; konsumierte Kennung bleibt ungültig. |
| Retry nach Erstlade-/Appendfehler | Neue Kennung; altes Ergebnis ignoriert; aktuelle Antwort verarbeitet, Items/Paging korrekt. |
| Positive Kontrollen | Aktueller Replace/Append, Leerantwort, Fehler, Genre-Fallback und Detailrückkehr funktionieren weiterhin. |
| Handler-Korrelation Erfolg/Exception/Fallback, MAUI und tvOS | Deterministische Weitergabenachweise; Windows-Quelltextverträge belegen keinen nativen tvOS-Lauf. |

## Akzeptanzszenarien und E2E

E2E bleibt primärer Nachweis des sichtbaren Nutzerflusses; Reducertests ergänzen ihn. Vorhandene Controls in `SourceOverviewPage.xaml`, `SourceBrowsingTests`, `SourceSearchTests`, `SourcePagingTests` wiederverwenden.

| Szenario / Ausgangszustand | Ablauf, Wiederaufnahme und sichtbare Wirkung | Nachweis |
|---|---|---|
| Happy Path, frisches isoliertes Profil ohne Sitzung | Einrichtung/Anmeldung → Filme → Action → Suche/Return → Abenteuer; Spinner endet mit passenden Titeln/Leerzustand; Detail/zurück erhält Filter | Bestehende Quellen-E2E und reale Debug-App |
| Ältere Action-Antwort wartet | Abenteuer liefern, alte Action freigeben; Abenteuer bleibt gewählt und sichtbar | `Filme_LateResponses_DoNotRestorePreviousResults`: vorhandenes Rot → Grün plus individuell geprüfte Vorher-/Nachherbilder |
| Paging mit vorhandenen Items | Aktuelle Seite genau einmal anhängen; sichtbare Titel und Scrollposition erhalten | `SourcePagingTests.NextPageLoad_KeepsScrollPosition`; Fehler-/Altappendvarianten separat unten |

### Verbindliche E2E-Varianten (T1)

Alle fünf Pflichtvarianten gehören nach `VideoPlayer.E2E.Tests/Tests/SourceBrowsingRegressionTests.cs`. Jede startet eine eigene Debug-App mit isoliertem Profil und eigenem `MockVideoServer`, führt Einrichtung/Anmeldung aus und öffnet „Filme“ über den Menüeintrag. Der vorhandene synthetische Seed (Action/Abenteuer/Stern) wird wiederverwendet; unterscheidbare Antwortinhalte und Fehler werden pro Versuch eingefroren. Antwortbarrieren melden den Eingang und werden explizit in der genannten Reihenfolge freigegeben; keine feste Verzögerung als Ersatz. Nur benötigte Mock-Steuerung für Items, Genres und HTTP-500-Antworten ergänzen, bei Testende alle Barrieren sicher lösen. UI-Aktionen erfolgen über vorhandene Controls/`UiDriver`; Modell und Request-Protokoll dienen nur zusätzlich zur Synchronisation. Sichtbare Assertions sind über UI-Baum und einzeln geöffnete Appfensterbilder zu belegen.

| Testname | Isoliertes Setup / Antwortsteuerung | UI-Ablauf und Freigabereihenfolge | Sichtbare Assertions |
|---|---|---|---|
| `LateFailure_DuringCurrentLoad_KeepsCurrentState` | Initiale Liste/Genres laden; folgenden Action-Abruf als alten HTTP-500-Fehler halten; Abenteuer-Abruf separat mit passenden Titeln halten. | Action wählen → Eingang abwarten → Abenteuer wählen → Eingang abwarten → alten Fehler freigeben, während Abenteuer weiter wartet → aktuellen Abenteuer-Erfolg freigeben. | Nach Altfehler bleibt Abenteuer ausgewählt, kein Fehlerpanel/alter Fehler erscheint, aktueller initialer Spinner bleibt sichtbar; erst aktueller Erfolg beendet ihn und zeigt ausschließlich Abenteuer-Titel. |
| `ReopenSameSource_IgnoresOldItemsAndGenres` | Erste Items-/Genreantwort halten (Titel „Alt Sitzung 01“, Genre „Altgenre“); zweites Öffnen liefert unterscheidbare aktuelle Titel „Neu Sitzung 01“ und Genre „Neugenre“. Alte Genreantwort einmal als Erfolg, einmal als HTTP-500 mit bestehendem Alle-Fallback prüfen (separate isolierte Datenfälle). | Während erster Abrufe zur Startseite → „Filme“ erneut ausdrücklich im Menü wählen → aktuelle Items und Genres freigeben und sichtbar abwarten → alte Items freigeben → alte Genres bzw. Fehler/Fallback freigeben. | Nach jeder alten Freigabe bleiben aktuelle Titel und Genreleiste mit „Neugenre“ unverändert; „Alt Sitzung 01“/„Altgenre“ erscheinen nicht, Genreleiste verschwindet auch beim alten Fallback nicht; kein Fehler und kein erneutes Laden. |
| `InitialLoadRetry_ShowsCurrentResults` | Ersten Eintragsabruf mit kontrolliertem HTTP 500 beantworten; Genres normal liefern; nächsten Versuch derselben Seite als Erfolg mit benannten Action-/Abenteuer-Titeln halten. | Sichtbaren Erstladefehler abwarten → bestehenden Button „Erneut versuchen“ im `ErrorPanel` betätigen → Eingang des neuen Abrufs abwarten → aktuellen Erfolg freigeben. | Fehlertext und bedienbarer Retry sind zunächst sichtbar; während Retry erscheint aktueller Spinner; nach Erfolg verschwinden Fehler/Spinner und erwartete Titel sind sichtbar. Überholte Versuchsrückmeldungen bleiben zusätzlich durch die geplanten Reducerfälle abgesichert. |
| `AppendRetry_KeepsItemsAndAppendsOnce` | 25 nummerierte synthetische Filme: Seite 0 enthält 20, Seite 1 fünf, danach `HasMore=false`; ersten Seite-1-Versuch mit HTTP 500 beantworten, nächsten Seite-1-Versuch als Erfolg halten. | Erste Seite anzeigen → in `ItemsCollection` ans Ende scrollen → Appendfehler freigeben → Ende des Footer-Ladens abwarten → etwas aufwärts und erneut bis zur Nachladeschwelle scrollen (`RemainingItemsThresholdReached`, bestehender Wiederholungsweg) → neuen Seite-1-Abruf abwarten → Erfolg freigeben. | Vorhandene Titel bleiben beim Fehler stehen, Footer-Spinner endet; erneutes Scrollen zeigt ihn wieder, aktueller Erfolg beendet ihn und hängt fünf Titel genau einmal an. Vorhandener sichtbarer Ankertitel bleibt erhalten, kein Sprung zum Listenanfang (Scrollwert > 1 wie Bestandstest); abschließend Anfang/Ende sichtbar prüfen, ergänzend exakt 25 eindeutige Items. Kein neuer Pagingfehler-/Retry-Button wird vorausgesetzt. |
| `FilterChanged_IgnoresOldAppend` | Action-Seite 0 mit 20 Titeln anzeigen, Action-Seite 1 halten; Abenteuer-Seite 0 enthält eigene unterscheidbare Titel und `HasMore=true` (damit dieselbe nächste Seitennummer wie beim alten Append erwartet wird). | Scrollen löst Action-Folgeseite aus → Eingang abwarten → Abenteuer wählen → aktuelle Abenteuer-Seite 0 freigeben und anzeigen → alte Action-Folgeseite freigeben. | Abenteuer bleibt ausgewählt; sichtbare aktuelle Titel und Liste bleiben unverändert, keine Action-Titel werden beigemischt, kein Fehler-/Ladesprung. Ergänzend vollständige Titelliste und unveränderten Pagingstand prüfen. |

Fehlt bei Ausführung eine nötige sichtbare Wirkung oder löst der bestehende Scroll-Wiederholungsweg keinen Request aus, bleibt der betreffende Nachweis rot/unbewiesen und wird separat berichtet; keine Scope-Erweiterung oder Ersatz durch ausschließlich Reducerassertions.

### Sichtprüfung sämtlicher Debug-Abnahmebilder (T2)

Jedes bei der realen Debug-App-Abnahme erzeugte Bild ist einzeln zu öffnen und zu prüfen, einschließlich Happy Path, Wartezuständen, Fehler/Retry, Wiederöffnung, Genreleiste, Paging und Vorher-/Nachherbildern. Für jedes Bild sind erwarteter und tatsächlich sichtbarer Inhalt sowie abgeschnittener/überstehender Inhalt, Container-/Elementbreiten und Lesbarkeit zu beurteilen. Keine Stichprobe, keine alleinige Dateiexistenzprüfung und keine reine Modellprüfung.

In `test-results.md` ist der Abschnitt **„Sichtprüfung der Abnahme-Screenshots“** verbindlich: je Bild eine Zeile mit Dateiverweis, Szenario/Zustand, Snapshot, Öffnungs-/Prüfzeitpunkt, erwartetem Inhalt, tatsächlicher Beobachtung zu Inhalt/Layout/Breiten/Lesbarkeit und Ergebnis (`bestanden`, `kaputt` oder `unbewiesen` mit konkreter Lücke). Ungeöffnete oder nicht beurteilbare Bilder bleiben unbewiesen; sichtbare Mängel werden konkret dokumentiert. Die Bildprüfung begründet keine Erweiterung des bestätigten Implementierungsumfangs.

`Filme_GenreSearchReopenScroll_RemainsResponsive` bleibt unverändert als separat roter Diagnosefall bei 60/114. Kein Abschwächen der Erwartung oder Erhöhen von Budgets, um ohne Ursachenbeleg Grün zu erreichen. Fehlende Virtualisierungstitel im UIA-Baum durch geprüfte Appfensterbilder ergänzen; reine Modellassertions sind kein Sichtnachweis.

## Stabilität, Nachweisumgebung und offene Punkte

| Schritt | Berührter Bestand / Regressionsweg | Ausgeführt / Restlücke |
|---|---|---|
| Rot | Quellenablauf, bestehender Mock/Profilisolation | Nur Altantwort-Windows-Rot vorhanden; neue Reducernachweise ausstehend |
| Korrelation | Genre/Suche/Paging/Retry beider Plattformen; Source-/Handler-/Service-Tests | Ausstehend; tvOS-Lauf fehlt |
| UI | Suchtexte, Detailrückkehr, Scrollposition, andere Quellen | Vorher 7/7 Quellen-E2E; Fixnachweis ausstehend; 60/114 offen |
| Gesamt/real | Beide Maui-Lanes, E2E, Windows-Build, Server-/Geräteabnahme | Nur Baseline vorhanden; keine vollständige Abnahme |

Desktop, Profile, Prozesse und Ports vor Läufen prüfen; unbekannte Interferenz bedeutet sequenziell. Nur eigene Testprofile/Mockprozesse, angekündigte UI-Läufe, keine Produktionszugriffe, fremden Prozessbeendigungen oder Serverupdates.

| Snapshot | Anwendung / Version oder Commit | Betriebs-/Laufzeitumgebung | relevante Konfiguration | externe Dienste | Test-/Seed-Daten | Rechte / Kontenrollen | Zielabweichungen | lokale Beschreibungsrevision / Zeitpunkt |
|---|---|---|---|---|---|---|---|---|
| `PLAN-CORR-2026-12-29` | `ffa2eedd754fca95b1a802d07ccf2a80d1682484`, vorhandene Reproduktions-Test-/Harness-/Dokumentänderungen; Produktivcode unverändert | Windows/PowerShell; reine Dokument-/Codeinspektion, kein neuer Lauf | Basis `staging`, Teilumfang Korrelation | Keine angesprochen | Repo-Code und vorhandene Berichte gelesen | Repository-Leser/Dokumentautor | Kein Fix-/Server-/Apple-Beweis | Laut Umgebungsbeschreibung der Entwicklungsmaschine r3, 2026-12-29 |

Jeder tatsächliche Rot-/Grün-/UI-Nachweis erhält einen eigenen vollständigen Snapshot mit exaktem Stand/Dirty-Diff, OS/SDK/Runtime, App-/Servermodus/-version, Profilkonfiguration, Seed, Rolle, Zeitpunkt/Zeitzone und Paritätsdelta. Vorhandene Belege behalten ihre Kennungen `WIN113-2026-12-29` und `E2E-2026-12-29`. Rohbilder mit Desktoprändern/Geheimnissen bleiben lokal; veröffentlichte Nachweise bereinigen und inhaltlich prüfen.

Kein Implementierungsblocker festgestellt. Fehlende Originaldaten, aktuelle Serverbereitstellung und autorisierter Apple-Prüfweg bleiben Abnahmelücken mit späterer Klärung; weder stiller Verzicht noch Behauptung, den Originalcrash behoben zu haben.

Strukturprüfung vor Schreiben: `AGENTS.md` in Repository/Vorfahren/Zielpfad gesucht, keine gefunden. Quellen: `README.md` (Projektstruktur), bestehender Aufgabenordner und `docs/features/task/issue-9-cebc7d86f7084dc687e7f5bccf5f678a-neugestaltung-der-app-schritt-2-downloads-flicker/plan.md`; dessen historische E2E-Ausnahme nicht übernommen. Eingaben einschließlich aller vier Inventardetails vollständig gelesen.
