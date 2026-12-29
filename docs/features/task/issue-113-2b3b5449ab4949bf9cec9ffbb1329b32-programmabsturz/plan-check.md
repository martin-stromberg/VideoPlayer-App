# Plan-Gegenprüfung

## unbewiesen

- Implementierung, Grünnachweise und reale Debug-App-Abnahme stehen aus. Dieser Bericht bewertet nur die Vollständigkeit des bestätigten Request-Teilplans.
- Originalgeräteabsturz, Ursache des 60/114-Scrollfalls, aktueller Server und native Apple-Ausführung bleiben offene Nachweise. Die Laufbefunde aus `windows-reproduction.md` und `inventory/tests.md` wurden hier nicht erneut ausgeführt.

## kaputt

- Laut `windows-reproduction.md`, Snapshot `WIN113-2026-12-29`, überschreibt eine verspätete Action-Antwort sichtbar neuere Abenteuer-Treffer. Der Fix ist noch nicht nachgewiesen; Scroll-Diagnosefall und Playlist-Baselinefehler bleiben getrennt.

## unbekannt

- Originalgerät/OS/Build, minimale Crash-Schritte und Zusammenhang mit Altantworten; Verfügbarkeit aktueller Server-/Apple-Nachweise. Diese Unbekannten erweitern den bereits autorisierten Umsetzungsschritt nicht.

## Ergebnis

**Status:** Plan vollständig

Geprüft ist der aktive Teilplan gemäß `requirement.md`, Abschnitt „Nutzersteuerung nach Windows-Reproduktion“. Die Nachplanungsbefunde T1, T2 und P1 aus `plan-check.2.md` sind geschlossen. Autorisation und Scope-Ausschlüsse sind bestätigt; keine erneute Freigabefrage erforderlich. Sämtliche folgenden Planbewertungen beziehen sich auf Snapshot `CHECK-CORR-3-2026-12-29`. Dies ist keine Implementierungs- oder Gesamtabnahme des ursprünglichen Crashauftrags.

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|---|---|---|---|
| Alte Eintragsantwort ersetzt keine neueren Genre-/Suchergebnisse | Design 1–4: frische Kennung pro Versuch; Prüfung vor jeder Mutation; akzeptierte Kennung verbrauchen | Benannter Reducerfall zuerst rot; `Filme_LateResponses_DoNotRestorePreviousResults` Rot → Grün | Abgedeckt |
| Alte Fehler verändern weder Items noch Fehler, Spinner oder Paging | Design 3–4; unverändertes Modell ohne Effekte bei fremder/fehlender/verbrauchter Kennung | Altfehler-Reducerfälle bei Replace/Append plus `LateFailure_DuringCurrentLoad_KeepsCurrentState` | Abgedeckt |
| Append, Retry, Filter A→B→A und erneute gleiche Quellenauswahl akzeptieren nur den aktuellen Versuch | Design 1–4; Sitzung/Versuch und erwartete Seite/Append-Modus; vier Erzeugungswege ausdrücklich migrieren | Reducerfälle, `AppendRetry_KeepsItemsAndAppendsOnce`, `InitialLoadRetry_ShowsCurrentResults`, `FilterChanged_IgnoresOldAppend`, Wiederöffnungs-E2E | Abgedeckt |
| Genre-Erfolg/Fallback alter Sitzungen bleibt wirkungslos | Design 3/5: verbrauchbare Genrekennung, Übernahme nur für aktuellen Abruf | Reducer-/Handlerfälle; `ReopenSameSource_IgnoresOldItemsAndGenres` mit getrennten Erfolg-/HTTP-500-Fallback-Datenfällen und sichtbarer Genreleiste | Abgedeckt |
| Aktuelle Antworten, Fehler, Leerzustand, Detailrückkehr und Paging funktionieren weiter | Bestehende Behandlung erhalten; fehlenden Browser erzeugen, Detailrückkehr wiederverwenden, explizite Auswahl neu beginnen | Positive Logikkontrollen; Happy Path, bestehende Quellen-E2E, konkrete Fehler-/Retryvarianten und reale Debug-App | Abgedeckt |
| MAUI und tvOS geben Kennungen unverändert in Erfolg/Exception/Fallback weiter; Duplikate bleiben wirkungslos | Beide Handler und beide Antwort-Reducer in Design/Klassenliste enthalten | Deterministische Handler-/Reducerfälle; gesamte Konstruktorreferenzsuche | Abgedeckt |
| Rot vor Fix, Regressionsschutz und vollständige reale Sichtprüfung | Vier ausführbare Umsetzungsschritte mit Voraussetzungen, Stabilitätsbilanz und Nachweissnapshots | Bestehenden E2E-Rotbeleg bewahren; Reducer vor Produktivänderung rot; beide Maui-Lanes, Windows-Build, gesamte E2E-Suite; T2 für jedes Abnahmebild | Abgedeckt |
| Bestätigten Teilumfang einhalten; Originalcrash nicht als behoben darstellen | Scope-Ausschlüsse mit Status, Datum, Begründung und Nutzerauftragsbezug | 60/114-Diagnosefall unverändert separat rot; Server-/Apple-/Originalnachweise ausdrücklich offen | Abgedeckt |

## Fehlende oder unvollständige Testanforderungen

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|---|---|---|
| Frisches Profil → Einrichtung/Anmeldung → Filme → Genre/Suche → Detail/zurück | Happy Path, `SourceBrowsingTests`, `SourceSearchTests`, reale Debug-App | Abgedeckt |
| Abenteuer sichtbar → alte Action freigeben | `Filme_LateResponses_DoNotRestorePreviousResults`, individuell geprüfte Bilder | Abgedeckt |
| Alter Fehler während aktueller Ladung | `LateFailure_DuringCurrentLoad_KeepsCurrentState`: aktueller Spinner bleibt, kein alter Fehler, danach passende Titel | Abgedeckt |
| Startseite → gleiche Quelle erneut → alte Items/Genres freigeben | `ReopenSameSource_IgnoresOldItemsAndGenres`: aktuelle Titel/Genreleiste bleiben bei altem Erfolg und Fallback | Abgedeckt |
| Sichtbarer Erstladefehler → bestehender Retry → Erfolg | `InitialLoadRetry_ShowsCurrentResults`: ErrorPanel/Retry, Spinner, aktuelle Titel | Abgedeckt |
| Appendfehler → erneut zur Nachladeschwelle scrollen → aktuelle Seite | `AppendRetry_KeepsItemsAndAppendsOnce`: vorhandene Titel/Position erhalten, fünf neue Titel genau einmal, Footer beendet | Abgedeckt |
| Alter Append wartet → Genre wechseln → alte Folgeseite freigeben | `FilterChanged_IgnoresOldAppend`: kein Beimischen, Auswahl/Liste/Paging bleiben aktuell | Abgedeckt |
| Aktuelle Folgeseite anhängen | `SourcePagingTests.NextPageLoad_KeepsScrollPosition` | Abgedeckt |
| Interne Duplikate und Handlerweitergabe | Ergänzende Reducer-/Handlerfälle | Eigener E2E nicht erforderlich: kein zusätzlicher Benutzerfluss |
| Neue Dialoge/Overlays/Panels | Keine geplant; bestehende Fehleransicht weiterverwenden | Neue geometrische Dialogtests nicht erforderlich; vollständige Bildprüfung bleibt verbindlich |

## Fehlende oder unvollständige Planbestandteile

## Hinweise

- **T1 geschlossen:** Alle fünf Varianten enthalten eigenes isoliertes Profil/Mock, konkrete Seeds und Antwortbarrieren, UI-Aktion, Freigabereihenfolge und sichtbare Assertions. Ein erfolgloser Scroll-Wiederholungsweg bleibt rot/unbewiesen; weder neuer Paging-Button noch Abschwächung des Diagnosefalls sind vorgesehen.
- **T2 geschlossen:** Jedes Debug-Abnahmebild ist einzeln zu öffnen; Inhalt, Layout, Breiten und Lesbarkeit werden je Bild mit Snapshot, Prüfzeitpunkt und Ergebnis in `test-results.md` unter „Sichtprüfung der Abnahme-Screenshots“ dokumentiert. Modellwerte ersetzen den Sichtnachweis nicht.
- **P1 geschlossen:** Scope-Ausschlüsse sind ausdrücklich als bestätigt am 2026-12-29 mit Bezug auf den autorisierten Teilauftrag und Begründung gekennzeichnet. Sync-/Render-Refactoring, neue Pagingfehlerdarstellung und 60/114-Behebung gehören nicht zu diesem Schritt.
- Stufe 3 ist anhand aller vier Kriterien begründet. Externe Domain-Verträge, Berechtigungen und Persistenz bleiben unverändert; zusätzliche Dienst-/Protokollpflichten entstehen für diesen Teilplan nicht. `inventory/querschnitt.md` ist im selbst gelisteten Aufgabenordner nicht vorhanden.

### Snapshot und Prüfgrundlage

| Snapshot | Anwendung / Version oder Commit | Betriebs-/Laufzeitumgebung | relevante Konfiguration | externe Dienste | Test-/Seed-Daten | Rechte / Kontenrollen | Zielabweichungen | lokale Beschreibungsrevision / Zeitpunkt |
|---|---|---|---|---|---|---|---|---|
| `CHECK-CORR-3-2026-12-29` | HEAD `ffa2eedd754fca95b1a802d07ccf2a80d1682484`; Basis `staging` = `ef451ab8cbdd543272314ce80f33f5b5d603f05c`; vorhandene Reproduktions-Test-/Harness- und Dokumentänderungen | Windows/PowerShell; reine Dokumentprüfung, keine App-/Testausführung | Aktiver Teilplan; Plan-SHA256 `964B1F7707D351B53C6CCB71B4FF25BD9E177F2F33D248159D5596CFC5D3C813` | Keine angesprochen | Requirement, Plan, Inventar samt vier Details, Windows-Reproduktionsbericht und Vorprüfung vollständig gelesen | Repository-Leser und Berichtautor | Keine Aussage über Fixwirkung, realen Server oder native Apple-Ausführung | Laut Umgebungsbeschreibung der Entwicklungsmaschine r3, selbst vollständig gelesen/geprüft 2026-12-29; Snapshot 15:37 +01:00 |

Selbst ausgeführt: `git status --short`, `git branch --show-current`, `git rev-parse HEAD`, `git rev-parse staging`; Dokumentlesung mit `Get-Content -LiteralPath … -Raw`, Planhash mit `Get-FileHash -Algorithm SHA256`. Laufzahlen und Bildbeobachtungen werden nur als Befunde der referenzierten Berichte übernommen; für die Prüfung geplanter Abdeckung war keine erneute Ausführung erforderlich. Nur dieser Bericht wurde angelegt; kein Code, Test oder Plan geändert.

Struktur vor Schreiben selbst geprüft: `rg --files --hidden -g AGENTS.md -g '!**/.git/**'` im Repository sowie `Test-Path` für Repositoryvorfahren und Zielpfad fanden keine anwendbare `AGENTS.md`. `README.md` vollständig gelesen; „Projektstruktur“ ist beschreibend. Nachgeahmtes Ablagemuster: bestehender Aufgabenordner sowie vollständig gelesener Bericht `docs/features/task/issue-9-cebc7d86f7084dc687e7f5bccf5f678a-neugestaltung-der-app-schritt-8-quellen-details/plan-check.md`; dessen historische E2E-Substitution wurde nicht übernommen.
