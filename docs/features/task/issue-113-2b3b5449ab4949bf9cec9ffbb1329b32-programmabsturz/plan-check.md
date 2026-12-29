# Plan-Gegenprüfung

## unbewiesen

- Originalabsturz, Ursache und minimale Schrittfolge sind nicht reproduziert. Geplante Rot-/Grün- und UI-Nachweise sind noch keine ausgeführten Belege.
- Aktueller Server-Gegenstücktest und Apple-Gerätenachweis fehlen. Der erste Windows-Versuch mit synthetischen Daten kann diese Lücken nicht schließen.
- Diese Prüfung bewertet ausschließlich die Planvollständigkeit (Snapshot `CHECK-2026-12-29`); sie umfasst weder Implementierung noch Testausführung.

## kaputt

- Übernommener Baseline-Befund: `PlaylistProgressReportTests.Playback_ProgressReport_WithoutPlaylist_HasNullPlaylistId` schlägt laut [Inventar](inventory/tests.md) fehl (`Assert.NotNull()`, Zeile 160; Snapshot `E2E-2026-12-29`). Kein neuer Lauf und keine neue Fehlerklassifizierung in dieser Prüfung.
- Keine Vollständigkeitslücke im geprüften Plan festgestellt. Seine Codebefunde sind Hypothesen mit eingeplanten Rotbelegen, keine hier bestätigten Ursachen.

## unbekannt

- Originalsuchtext, erwartete Originaltreffer, Geräte-/OS-/Buildstand, Häufigkeit und damaliger Server-/Netzzustand.
- Ob der Windows-Versuch das gemeldete Verhalten zeigt und wann aktuelle Server- bzw. autorisierte Apple-Nachweise verfügbar sind.

## Ergebnis

**Status:** Plan vollständig

Die fachlichen Anforderungen, Voraussetzungen, Fehlerszenarien und betroffenen Bestandstests sind im Gesamtplan berücksichtigt. Das ist keine Abnahme und keine Freigabe sämtlicher Umsetzungsschritte: Die jüngste Nutzerentscheidung in [plan.md](plan.md#nutzerentscheidung-zur-fortsetzung-2026-12-29) bestimmt den nächsten Schritt verbindlich — zunächst Windows-Reproduktion auf unverändertem Produktivcode, noch keinen Fix anwenden, anschließend Ergebnis berichten. Die allgemeine Umsetzungsreihenfolge ist entsprechend nachrangig.

## Abgleich Akzeptanzkriterien

Die Anforderung enthält keine nummerierte Akzeptanzliste; die folgenden Kriterien sind aus erwartetem Verhalten und fachlichem Scope abgeleitet. Sämtliche Bewertungen beziehen sich auf `CHECK-2026-12-29`.

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|--------------------|-------------------|----------------------|--------|
| Genre- und Suchwechsel zeigen passende Ergebnisse oder eindeutigen Zustand | Scope-Klärung; Korrelation; aktuelle Antwort vor jeder Zustandsänderung prüfen; Schritte 1/2/4 | A1/A3, verspätete Erfolgs-/Fehlerantworten als Unit-Regression; E2E `Filme_GenreSearchReopenScroll_RemainsResponsive` und `Filme_LateResponses_DoNotRestorePreviousResults` | Abgedeckt |
| Fehlende Treffer sowie Erstlade- und Pagingfehler bleiben verständlich und bedienbar | Leer-/Fehlerzustände, Daten beim Pagingfehler erhalten, sichtbarer Retry mit neuer Kennung; Schritte 2/4 | A4/A5; `Filme_NoResultsAndLoadFailure_ShowStateAndRetry`, `Filme_PagingFailure_RetryKeepsItemsAndPosition`, Panel-Bounds | Abgedeckt |
| Startseite → Filme erneut öffnen → scrollen ohne App-Ende | Sitzungs-/Renderaktivierung, nichtreentranter Listenabgleich, Paging; Schritte 1/3/4/6 | A2/A6; kombinierter E2E-Fluss, Wiederöffnung bei wartender Antwort, Sync-/Coordinator-Tests; Apple-Lücke ausdrücklich offen | Abgedeckt |
| Gemeldeten Ablauf zunächst untersuchen; Ursache nicht allein aus UIKit-Log ableiten | Nutzerentscheidung: Windows-Versuch vor Fix; Rotbelege, Originaldetails und nativen Zusatzbefund getrennt behandeln | Vor-Fix-Reproduktionen, deterministische Antwortbarrieren und dokumentierter Vergleich; fehlende Originaldaten als Nachweislücke | Abgedeckt |
| Fehlender Browserzustand, Sitzung, Genres oder Treffer werden berücksichtigt | Scope-Klärung und Öffnungsablauf definieren Initialisierung, bestehenden Einrichtungsweg, Genre-Fallback und Leerzustand | A1 mit frischem Profil, A4; bestehende Öffnungs-/Genre-/Service-Tests ausdrücklich weiterführen | Abgedeckt |
| Bestehende Suche, Detailrückkehr, Scrollposition und gemeinsam genutzte Plattformpfade erhalten | Beide Handler migrieren; stabile Collection, unbestätigte Eingabe und Detailrückkehr erhalten; Stabilitätsbilanz je Schritt | Alle Inventar-Testklassen genannt; SourceSearch-/SourcePaging-/tvOS-Verträge, beide Maui-Lanes, gesamte E2E-Suite und Windows-Build | Abgedeckt |
| Keine bestimmte native Ursache, neue Konfiguration oder fachliche Ausweitung vorwegnehmen | Keine Migration/API-/Paket-/Konfigurationsänderung; tvOS-Rendering ohne Befund unverändert; Server-/Apple-Belege keine stillen Ausschlüsse | Bestehende Service-/Handler-Verträge; reale Abnahme A1–A6 und sichtbare Paritätslücken | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

Keine festgestellt.

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|------------------------------------|--------------------|--------|
| Einrichtung/Anmeldung → Filme → Action → Suche/Return → Alle/Abenteuer | `Filme_GenreSearchReopenScroll_RemainsResponsive`; deterministische, disjunkte Titelmengen und sichtbare Filter | Abgedeckt |
| Startseite → Filme erneut → Folgeseiten → Detail/zurück | Derselbe kombinierte Test plus bestehende Search-/Paging-Tests; mindestens 45 Einträge, Position und Titel prüfen | Abgedeckt |
| Neue Filter überholen alte Antworten; Wiederöffnung bei laufender Ladung | `Filme_LateResponses_DoNotRestorePreviousResults`, `Filme_ReopenDuringPendingLoad_IgnoresPreviousPageCallbacks` | Abgedeckt |
| Leerantwort, Erstladefehler und wirksamer Retry | `Filme_NoResultsAndLoadFailure_ShowStateAndRetry` | Abgedeckt |
| Pagingfehler, Footer-Retry, anschließender Filterwechsel | `Filme_PagingFailure_RetryKeepsItemsAndPosition`; sichtbare Meldung/Schaltfläche mit geometrischen Assertions | Abgedeckt |
| Reale Serverintegration und plattformspezifischer Originalfehler | Schritt 6/A1–A6 mit aktuellem Testserver, Screenshots und Snapshot; Apple nur über autorisierten Prüfweg, bis dahin Plattformlücke | Abgedeckt als geplanter Nachweis; Ausführung unbewiesen |

## Fehlende oder unvollständige Planbestandteile

Keine festgestellt. Scope-Klärung, vollständiger Happy Path, Ausgangszustände, Lade-/Fehlerübergänge und Wiederaufnahme sind beschrieben. Die Scope-Ausschlüsse führen keine zusätzliche fachliche Einschränkung ein; fehlende Geräte-/Serverbelege sind ausdrücklich keine Ausschlüsse. Ein Querschnittsinventar existiert nicht; eine projektweite Konventionsänderung ist nicht vorgesehen.

## Hinweise

- Pflichtstufe 3 ist für den begrenzten, interaktiven Fehlerfix nachvollziehbar anhand aller vier Kriterien begründet. Dienstmatrix, Langzeitgatter, Kill-Injektionen und unbeaufsichtigte Sonde sind damit nicht erforderlich; UI-, Retry-, Server- und Plattformnachweise bleiben erforderlich.
- Die Antwortbarrieren, Queue-/Observer-Hilfen, isolierten Profile, Testdaten, Screenshot-/Geometriehilfen und Bestandstests sind konkret eingeplant. Es gibt keine neue Berechtigungs-/Filterregel oder externe Protokollschnittstelle, für die zusätzliche Domain-/Autorisierungstests fehlen würden.
- Ein grüner synthetischer Test ohne Reproduktion belegt keinen Fehlerfix. Der Plan fordert Vor-Fix-Rotbelege und lässt fehlende Originalreproduktion sowie native Ursachen offen. Der jetzt autorisierte erste Versuch endet mit dem Ergebnisbericht.

### Prüfsnapshot und Strukturbelege

| Snapshot | Anwendung / Version oder Commit | Betriebs-/Laufzeitumgebung | relevante Konfiguration | externe Dienste | Test-/Seed-Daten | Rechte / Kontenrollen | Zielabweichungen | lokale Beschreibungsrevision / Zeitpunkt |
|---|---|---|---|---|---|---|---|---|
| `CHECK-2026-12-29` | HEAD und `staging`: `ef451ab8cbdd543272314ce80f33f5b5d603f05c`; Aufgabenbranch; Aufgabenunterlagen untracked | Windows, PowerShell 7.6.11; Dokumentenprüfung, keine App-/Testausführung | Vollständiger aktueller Plan inkl. Nutzerentscheidung; keine Produktivcodeänderung durch die Prüfung | Keine angesprochen | Requirement, Inventar und vier Details; geplante synthetische Fixtures nur gelesen | Repository-Leser, Schreibrecht nur für diesen Bericht verwendet | Keine Aussage zur Laufzeit, zum Originalgerät oder zum realen Server | Laut Umgebungsbeschreibung der Entwicklungsmaschine r3, vollständig gelesen/geprüft 2026-12-29; Snapshot 10:06 +01:00 |

Geprüfter `plan.md`-Inhalt: SHA-256 `88C5E845146C94E7C3AFA4B82C54983D69F7C96BA81A523C5C1230A9A796081F`. Eingaben vollständig gelesen: [requirement.md](requirement.md), [inventory.md](inventory.md), [models.md](inventory/models.md), [logic.md](inventory/logic.md), [interfaces.md](inventory/interfaces.md), [tests.md](inventory/tests.md) und [plan.md](plan.md). Laufprotokolle wurden nicht erneut als Laufzeitbeleg ausgewertet; die Baseline ist als Inventarbefund gekennzeichnet.

Vor Schreiben eigenständig `AGENTS.md` in Repository, Vorfahren und entlang Zielpfad gesucht: keine gefunden. Keine zusätzliche Strukturvorgabe entlang `docs/features/task` gefunden. Projektstruktur aus `README.md` berücksichtigt; vorhandene Vergleichsmuster `issue-9-cebc7d86f7084dc687e7f5bccf5f678a-neugestaltung-der-app-schritt-8-quellen-details/plan-check.md` und `issue-9-cebc7d86f7084dc687e7f5bccf5f678a-neugestaltung-der-app-schritt-4-player-absturz/plan-check.md` gelesen. Deren historische E2E-Ersatzbegründungen wurden nicht übernommen: Der aktuelle Plan nutzt die inzwischen vorhandene Windows-E2E-Infrastruktur. Bericht folgt `lifecycle/plan-check.md` samt verpflichtenden Betriebsvertragsabschnitten.
