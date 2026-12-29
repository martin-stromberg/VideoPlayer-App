# Tasks: Programmabsturz beim Quellen-Browsing „Filme"

## unbewiesen

Alle Aufgaben und Nachweise stehen aus. Originalgeräteabsturz und aktueller Server-Gegenstücktest sind unbewiesen; Details im [Plan](issue-113-2b3b5449ab4949bf9cec9ffbb1329b32-programmabsturz/plan.md).

## kaputt

Bekannter E2E-Baselinefehler `PlaylistProgressReportTests.Playback_ProgressReport_WithoutPlaylist_HasNullPlaylistId`; siehe [Baseline](issue-113-2b3b5449ab4949bf9cec9ffbb1329b32-programmabsturz/inventory/tests.md).

## unbekannt

Originalsuchtext, Gerät/OS/Appbuild, minimale Reproduktion und Verfügbarkeit aktueller Server-/Apple-Nachweise. Planungsreferenz `PLAN-2026-12-29`, Umgebungsbeschreibung r3 vom 2026-12-29.

| # | Bereich | Aufgabe | Status | Testnachweis |
|---|---|---|---|---|
| 1 | Zustand | `SourceBrowserState.SessionId` und `PendingItemsRequestId` für Sitzungs-/Ladungszuordnung ergänzen | Offen | — |
| 2 | Nachrichten | `LoadSourceGenresEffect` und `SourceGenresLoadedMessage` um Sitzung ergänzen, sämtliche Konstruktorstellen migrieren | Offen | — |
| 3 | Nachrichten | `LoadSourceItemsEffect` und `SourceItemsLoadedMessage` um Anforderungskennung ergänzen, sämtliche Konstruktorstellen migrieren | Offen | — |
| 4 | Logik | `AppUpdate.NewBrowser` und Öffnen/Quellenauswahl mit neuer Sitzung und initialer Anforderung versehen | Offen | — |
| 5 | Logik | `ReloadBrowserItems` mit neuer Kennung pro Genre-/Such-/Retry-Ladung versehen | Offen | — |
| 6 | Logik | `UpdateSourceGenresLoaded` vor Verarbeitung gegen aktive Sitzung prüfen | Offen | — |
| 7 | Logik | `UpdateSourceItemsLoaded` vor Erfolg/Fehler gegen ausstehende Kennung und erwartete Seite prüfen; abgeschlossene Kennung löschen | Offen | — |
| 8 | Logik | `UpdateSourceItemsLoaded` für Appendfehler auf sichtbaren Fehler bei erhaltenen Items/Seite korrigieren | Offen | — |
| 9 | Logik | `UpdateSourceItemsNextPageRequested`/`UpdateSourceItemsRetryRequested` mit neuer Kennung und kohärenten Lade-/Fehlerflags ergänzen | Offen | — |
| 10 | Handler | `ShellAppEffectHandler.LoadSourceGenresAsync` und `LoadSourceItemsAsync` geben Tokens bei Erfolg/Fehler unverändert zurück | Offen | — |
| 11 | Handler | `TvosAppEffectHandler.LoadSourceGenresAsync` und `LoadSourceItemsAsync` geben Tokens bei Erfolg/Fehler unverändert zurück | Offen | — |
| 12 | Listenabgleich | `SourceItemListSync` als seitengebundene nichtreentrante Instanz mit letztem Pending-Snapshot umstellen; Appendverhalten erhalten | Offen | — |
| 13 | UI | `SourceBrowserRenderCoordinator` mit Aktivierung, Invalidierung, aktuellem Modell-Leser und vereinigten Renderaufträgen anlegen | Offen | — |
| 14 | UI | `SourceOverviewPage`-Konstruktor und Lifecycle an seitenlokalen Coordinator/Sync anbinden; fremden/alten Render verhindern | Offen | — |
| 15 | UI | SourceOverview-Eingabe-/Paging-/Retry-Handler gegen verborgene/fremde Seite sichern, Suchtextspiegelung erhalten | Offen | — |
| 16 | UI | Vorhandene Lade-/Leer-/Fehler-/Retry-Controls mit AutomationIds und deaktiviertem Retry während eigener Ladung versehen | Offen | — |
| 17 | Regressionstests | `UpdateSourceItemsLoaded_GenreAndSearchChanged_LateResponseRestoresOldResults` zuerst vor Fix schreiben und rot, danach grün belegen | Offen | — |
| 18 | Regressionstests | `UpdateSourceItemsLoaded_OldAppendHasSamePage_MixesFilterResults` vor Fix rot, danach grün belegen | Offen | — |
| 19 | Regressionstests | `UpdateSourceItemsLoaded_StaleError_StopsCurrentLoading` für Replace/Append vor Fix rot, danach grün belegen | Offen | — |
| 20 | Regressionstests | `UpdateSourceItemsLoaded_AppendFails_HidesRetryError` einschließlich Retry-/Erfolgspfad vor Fix rot, danach grün belegen | Offen | — |
| 21 | Regressionstests | `UpdateSourceItemsLoaded_ReopenedSameSource_AcceptsPreviousSession` und doppelte Antwort prüfen | Offen | — |
| 22 | Regressionstests | `UpdateSourceGenresLoaded_SourceReopened_AcceptsPreviousGenres` vor Fix rot, danach grün belegen | Offen | — |
| 23 | Regressionstests | `Sync_ReenteredDuringAdd_CorruptsVisibleResults` mit einem/mehreren Observern vor Fix rot, danach grün belegen | Offen | — |
| 24 | Regressionstests | `Sync_ReenteredDuringRemove_AppliesObsoleteTail` vor Fix rot, danach grün belegen | Offen | — |
| 25 | Regressionstests | `RequestRender_DeactivateReactivate_RendersOldSnapshot` mit kontrollierter Queue und Altverhaltens-Reproduktion anlegen | Offen | — |
| 26 | Regressionstests | `RequestRender_Reentered_CreatesNestedRender` auf nicht verschachtelten, vollständigen Render prüfen | Offen | — |
| 27 | Regressionstests | `RequestRender_QueuedModels_UsesLatestMatchingSource` auf aktuellen passenden Zustand prüfen | Offen | — |
| 28 | Vertragstests | `SourceLoads_RoundTripCorrelation_OnSuccessAndFailure` für beide Handler ergänzen | Offen | — |
| 29 | Bestandstests | `AppUpdateTests_Sources`-Antworten an tatsächliche Effect-Tokens anbinden, fachliche Assertions erhalten | Offen | — |
| 30 | Bestandstests | `SourceItemListSyncTests` auf Instanzen umstellen; Präfix-, Append-, Leer- und No-Op-Nachweise erhalten | Offen | — |
| 31 | Vertragstests | `SourcesContractTests` und `SourceOverviewSearchContractTests` auf neue Verdrahtung anpassen, Eingabeschutz erhalten | Offen | — |
| 32 | Vertragstests | `PageLifecycleContractTests` für SourceOverview um Aktivierungsschutz ergänzen | Offen | — |
| 33 | Vertragstests | `TvOsBrowsingContractTests` um gemeinsame Tokenänderungen ergänzen | Offen | — |
| 34 | E2E-Infrastruktur | `MockVideoServer` um opt-in Antwortbarriere mit Request-Erkennung/Freigabe/Fehler und sicherem Abbruch ergänzen | Offen | — |
| 35 | E2E-Infrastruktur | `UiDriver` um Appfenster-Screenshot und Bounds-Prüfung für Fehlerpanel/Retry ergänzen | Offen | — |
| 36 | E2E-Infrastruktur | Deterministischen Filme-/Action-/Abenteuer-/Stern-Testbestand mit mindestens 45 Einträgen bereitstellen | Offen | — |
| 37 | E2E-Tests | `Filme_GenreSearchReopenScroll_RemainsResponsive` als vollständigen UI-Happy-Path anlegen | Offen | — |
| 38 | E2E-Tests | `Filme_LateResponses_DoNotRestorePreviousResults` mit Vor-Fix-Rotbeleg und Fix-Grünbeleg anlegen | Offen | — |
| 39 | E2E-Tests | `Filme_NoResultsAndLoadFailure_ShowStateAndRetry` inklusive sichtbarer Zustände/Panelgeometrie anlegen | Offen | — |
| 40 | E2E-Tests | `Filme_PagingFailure_RetryKeepsItemsAndPosition` inklusive Filterwechsel während Retry anlegen | Offen | — |
| 41 | E2E-Tests | `Filme_ReopenDuringPendingLoad_IgnoresPreviousPageCallbacks` anlegen | Offen | — |
| 42 | Verifikation | Vorhandene SourceBrowsing-/SourceSearch-/SourcePaging-E2E inklusive Scrollposition unverändert nachweisen | Offen | — |
| 43 | Verifikation | Beide Maui.Tests-Lanes vollständig ausführen und SourceBrowserService-Vertrag erhalten | Offen | — |
| 44 | Verifikation | Ganze Windows-E2E-Suite sequenziell ausführen, bekannten Playlistfehler getrennt bewerten | Offen | — |
| 45 | Verifikation | Windows-Release-Build ausführen, tatsächliche Warnungen/Fehler mit Baseline vergleichen | Offen | — |
| 46 | Reale Abnahme | Aktuellen autorisierten Testserverstand, Testrolle und funktionierende Testkopplung belegen; fehlende Bereitstellung klären | Offen | — |
| 47 | Reale Abnahme | A1–A6 auf Windows-Debug-App mit isoliertem Profil ausführen und sichtbare Inhalte/Screenshots prüfen | Offen | — |
| 48 | Reale Abnahme | Originalgerät/Build/Reproduktion klären, autorisierten Apple-Nachweis organisieren oder native Prüflücke sichtbar dokumentieren | Offen | — |
| 49 | Dokumentation | Rot-/Grün-/UI-/Server-Nachweise mit konkreten Snapshots, Stabilitätsbilanz und Restlücken dokumentieren | Offen | — |
| 50 | Dokumentation | Testkopplungs-/Profilbereinigung dokumentieren und deutschen `changes.log`-Eintrag im bestehenden Stil ergänzen | Offen | — |
