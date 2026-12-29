# Plan-Gegenprüfung

## unbewiesen

- Fix, Grünnachweise und reale Debug-Abnahme stehen aus. Dieser Bericht prüft ausschließlich die Planvollständigkeit des freigegebenen Request-Teilumfangs.
- Originalabsturz, Ursache des 60/114-Scrollfalls, aktueller Server und native Apple-Ausführung bleiben offen. Die vorhandenen Laufwerte aus `windows-reproduction.md` und `inventory/tests.md` wurden hier nicht erneut ausgeführt und dienen nur der Abgrenzung.

## kaputt

- Laut `windows-reproduction.md`, Snapshot `WIN113-2026-12-29`, überschreibt eine verspätete Action-Antwort sichtbar die neueren Abenteuer-Ergebnisse. Der Fixnachweis fehlt; Scroll-Diagnosefall und Playlist-Baselinefehler bleiben getrennt.
- Die unten bezeichneten E2E- und Abnahmeanforderungen sind im geprüften Plan noch nicht konkret genug.

## unbekannt

- Originalgerät/OS/Build, minimale Crash-Schritte und Zusammenhang mit Altantworten; Verfügbarkeit aktueller Server-/Apple-Nachweise. Daraus wird keine zusätzliche Voraussetzung für die bereits beauftragte Request-Korrektur abgeleitet.

## Ergebnis

**Status:** Plan lückenhaft

Geprüft ist der aktive Teilplan gemäß `requirement.md`, Abschnitt „Nutzersteuerung nach Windows-Reproduktion“. Request-/Sitzungskorrelation, beide Plattformhandler, Verbrauch der Kennungen und Rot-vor-Fix sind konkret beschrieben. Die Lücken betreffen ausführbare E2E-Abnahmen sowie zwei Dokumentationspflichten; sie verlangen weder neue Produktfunktionen noch eine erneute Nutzerfreigabe. Alle folgenden Bewertungen beziehen sich auf Snapshot `CHECK-CORR-2026-12-29`.

**Autorisation: bestätigt**, durch den Nutzerauftrag vom 2026-12-29; keine neue Nutzerfrage erforderlich.

## Abgleich Akzeptanzkriterien

| Akzeptanzkriterium | Umsetzung im Plan | Testnachweis im Plan | Status |
|---|---|---|---|
| Alte Eintragsantwort ersetzt keine neueren Genre-/Suchergebnisse | Design 1–4; frische Kennung pro Versuch, Prüfung vor Mutation | Reducer zuerst rot; benannter Altantwort-E2E mit Vorher-/Nachherbildern | Abgedeckt |
| Alte Fehler verändern weder Items noch Fehler, Spinner oder Paging | Design 3–4 und Testtabelle „Altfehler“ | Reducerfälle konkret; E2E-Zeile „Alte Fehler/Antwort nach Wiederöffnung oder Retry“ bleibt Sammelfall | Lücke: T1 |
| Append, Retry und erneute gleiche Quellenauswahl akzeptieren ausschließlich den aktuellen Versuch | Design 1–4; Filter A→B→A, Sitzungswechsel, frische Retry-Kennung | Logiktests geplant; sichtbare Varianten und Wiederholungsaktionen nicht einzeln festgelegt | Lücke: T1 |
| Genre-Erfolg/Fallback alter Sitzungen bleibt wirkungslos | Design 3/5; verbrauchbare Genrekennung | Reducer-/Handlerfälle vorhanden; kein konkreter E2E zur unveränderten sichtbaren Genreleiste nach alter Genreantwort | Lücke: T1 |
| Aktuelle Antworten, Fehler, Leerzustand, Detailrückkehr und Paging funktionieren weiter | Design und positive Kontrollen | Happy Path, bestehende Quellen-E2E, reale Debug-App; negativer sichtbarer Fehler-/Retryablauf nicht konkret | Lücke: T1 |
| Kennungen durch MAUI und tvOS unverändert in Erfolg/Exception/Fallback weitergeben; Duplikate verwerfen | Klassenliste und Design 3–5 | Deterministische Handler-/Reducerfälle; native tvOS-Lücke ausdrücklich erhalten | Abgedeckt |
| Regressionsschutz, reale UI-Abnahme und Rot-vor-Fix | Vier Umsetzungsschritte; beide Maui-Lanes, Windows-Build, gesamte E2E-Suite, Stabilitätsbilanz | Rotbeleg und Debug-Abnahme geplant; Bildprüfung nur für Altantwortpaar explizit | Lücke: T2 |
| Kein Sync-/Render-/Paging-UI-Fix; Originalcrash nicht als behoben darstellen | Scope-Abgrenzung und offene Nachweise | Getrennter unveränderter Scroll-Diagnosefall; keine Gesamtbehauptung | Abgedeckt; Statuskennzeichnung P1 ergänzen |

## Fehlende oder unvollständige Testanforderungen

- [ ] **T1 — konkrete sichtbare Varianten:** `plan.md:99–100` in die folgenden ausführbaren E2E-Varianten auflösen (Namen als Vorschlag). Jeweils isoliertes Setup/Seed, Antwortbarriere/Mock-Fehlersteuerung, genaue UI-Aktion und Freigabereihenfolge zuordnen. Bestehende Paging-Normaltests und Reducerfälle allein belegen diese sichtbaren Fehler-/Wiederaufnahmeflüsse nicht. Kein neuer Paging-UI-Ablauf gefordert.
- [ ] **T2 — vollständige Bildprüfung:** Zur realen Debug-App-Abnahme verbindlich festlegen, dass jedes erzeugte Abnahmebild einzeln geöffnet und auf abgeschnittenen/überstehenden Inhalt, Breiten und Lesbarkeit geprüft wird; Dokumentation im Abschnitt „Sichtprüfung der Abnahme-Screenshots“ von `test-results.md`. `plan.md:98` fordert dies bislang nur für das Altantwort-Bildpaar; `plan.md:119` regelt Bereinigung, aber nicht die vollständige Layoutprüfung.

| Fehlende T1-Variante | Konkreter Ablauf und sichtbare Assertions |
|---|---|
| `LateFailure_DuringCurrentLoad_KeepsCurrentState` | Alten Abruf halten → Genre/Suche wechseln → alten Fehler freigeben, während aktueller Abruf wartet → kein alter Fehler, aktueller Spinner bleibt → aktuelle Antwort beendet ihn mit passenden Titeln. |
| `ReopenSameSource_IgnoresOldItemsAndGenres` | Alte Items-/Genreantwort halten → Startseite → gleiche Quelle per Menü erneut öffnen → aktuelle Antworten zeigen → alte Antworten freigeben → aktuelle Titel und Genreleiste bleiben. Unterscheidbare synthetische Antworten vorsehen. |
| `InitialLoadRetry_ShowsCurrentResults` | Aktuellen Erstladefehler liefern → sichtbaren bestehenden Retry bedienen → aktuelle Antwort liefern → Fehler verschwindet, erwartete Titel sichtbar. Überholte Versuchsrückmeldungen bleiben in den geplanten Reducerfällen abgesichert. |
| `AppendRetry_KeepsItemsAndAppendsOnce` | Items anzeigen → Scrollen löst Appendfehler aus → konkret benannten bestehenden Wiederholungsweg bedienen → erfolgreiche aktuelle Seite genau einmal anhängen, vorhandene Titel/Position erhalten. |
| `FilterChanged_IgnoresOldAppend` | Folgeseite zurückhalten → Genre/Suche wechseln → aktuelle Treffer zeigen → alte Folgeseite freigeben → keine alten Titel beigemischt, aktuelle Auswahl bleibt. |

## E2E-Abdeckung

| Benutzerfluss / Akzeptanzkriterium | Geplanter E2E-Test | Status |
|---|---|---|
| Frisches Profil → Einrichtung → Filme → Genre/Suche → Detail/zurück | Happy Path, bestehende Quellen-E2E und reale Debug-App (`plan.md:97`) | Abgedeckt |
| Action wartet → Abenteuer sichtbar → alte Action freigeben | `Filme_LateResponses_DoNotRestorePreviousResults` (`plan.md:98`) | Abgedeckt |
| Altfehler, gleiche Quelle erneut, Erstlade-/Append-Retry | Nur Sammelzeile und allgemeine „gezielte E2E-Varianten“ (`plan.md:99`) | Lücke T1 |
| Aktuelle Seite anhängen und Position erhalten | `SourcePagingTests.NextPageLoad_KeepsScrollPosition` (`plan.md:100`) | Abgedeckt |
| Altappend nach Filterwechsel; alte Genreantwort nach Wiederöffnung | Korrelationsfälle ohne konkret zugeordneten sichtbaren Ablauf | Lücke T1 |
| Doppelte interne Rückmeldung/Handlerweitergabe | Reducer-/Handlerfälle | Kein eigener Nutzerfluss; ergänzende Logiknachweise ausreichend |
| Neuer Dialog/Overlay/Panel | Nicht geplant | Geometrische Dialogassertions nicht erforderlich; allgemeine Bildprüfung T2 bleibt Pflicht |

## Fehlende oder unvollständige Planbestandteile

- [ ] **P1 — Scope-Status dokumentieren:** Die in `plan.md:42` zurückgestellten Sync-/Render-, Pagingfehler-UI- und 60/114-Arbeiten ausdrücklich mit Status `bestätigt` und Bezug auf den bereits autorisierten Teilauftrag vom 2026-12-29 kennzeichnen. Der Grund ist der fokussierte belegte Altantwortfehler; Originalcrash/Server/Apple bleiben offene spätere Nachweise. Dies ist ein Dokumentationsnachtrag, keine neue Freigabefrage.

## Hinweise

Stufe 3 ist für den begrenzten, nutzergesteuerten Request-Fix nachvollziehbar: alle vier Kriterien und die Nichtanwendbarkeit der Dienstpflichten sind begründet. Externe Domain-Verträge bleiben unverändert; neue Berechtigungsregeln, Protokollschnittstellen oder Persistenz werden nicht eingeführt. Für diese Planprüfung sind daher keine zusätzlichen Dienst-, Autorisierungs- oder Protokolltests gefordert. `inventory/querschnitt.md` ist im selbst gelisteten Aufgabenordner nicht vorhanden.

### Snapshot und selbst geprüfte Belege

| Snapshot | Anwendung / Version oder Commit | Betriebs-/Laufzeitumgebung | relevante Konfiguration | externe Dienste | Test-/Seed-Daten | Rechte / Kontenrollen | Zielabweichungen | lokale Beschreibungsrevision / Zeitpunkt |
|---|---|---|---|---|---|---|---|---|
| `CHECK-CORR-2026-12-29` | HEAD `ffa2eedd754fca95b1a802d07ccf2a80d1682484`; Basis `staging` = `ef451ab8cbdd543272314ce80f33f5b5d603f05c`; vorhandene Reproduktions-Test-/Harness- und Dokumentänderungen | Windows/PowerShell; Dokumentprüfung, keine App-/Testausführung | Aktiver Teilplan; Plan-SHA256 `F42A9A00590FBCFCDF93C8F9D65FAFB24222FD5F03D4713C5FED0DF86E0C87DB` | Keine angesprochen | Requirement, Inventar samt vier Details, Plan und Windows-Reproduktionsbericht vollständig gelesen | Repository-Leser und Berichtautor | Keine Aussage über Fixwirkung, realen Server oder native Apple-Ausführung | Laut Umgebungsbeschreibung der Entwicklungsmaschine r3, selbst vollständig gelesen/geprüft 2026-12-29 |

Selbst ausgeführt: `git status --short`, `git branch --show-current`, `git rev-parse HEAD`, `git rev-parse staging`; vollständige Dokumentlesung via `Get-Content -LiteralPath … -Raw`, Plan zusätzlich mit Zeilennummern, SHA256 via `Get-FileHash`. Keine Tests gestartet, kein Code oder Plan geändert. `plan-check.1.md` wurde nicht als Prüfergebnis übernommen.

Struktur vor Anlage selbst geprüft: `rg --files --hidden -g AGENTS.md` im Repository (Build-/Dependency-/Git-Verzeichnisse ausgeschlossen) sowie explizite `Test-Path`-Prüfung aller Vorfahren und des Zielpfads ergaben keine anwendbare `AGENTS.md`. `README.md` vollständig gelesen; „Projektstruktur“ ist beschreibend. Nachgeahmtes Ablagemuster: `docs/features/task/issue-9-cebc7d86f7084dc687e7f5bccf5f678a-neugestaltung-der-app-schritt-8-quellen-details/plan-check.md`, vollständig gelesen, und bestehender Aufgabenordner. Die historische E2E-Substitution dieses Vergleichsberichts wurde nicht übernommen.
