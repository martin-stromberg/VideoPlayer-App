# Tasks: Programmabsturz beim Quellen-Browsing „Filme"

## unbewiesen

Die Korrektur und ihre Grünnachweise stehen aus; Windows-Reproduktion und Teile des Testharness sind bereits vorhanden. Originalgeräteabsturz und aktueller Server-Gegenstücktest sind unbewiesen; Details im [Plan](issue-113-2b3b5449ab4949bf9cec9ffbb1329b32-programmabsturz/plan.md).

## kaputt

Windows-Altantworttest ist vor Fix rot; Kombinationsscrolltest separat rot bei 60/114 mit offener Ursache. Belege: [Windows-Reproduktion](issue-113-2b3b5449ab4949bf9cec9ffbb1329b32-programmabsturz/windows-reproduction.md), Snapshot `WIN113-2026-12-29`.

Bekannter E2E-Baselinefehler `PlaylistProgressReportTests.Playback_ProgressReport_WithoutPlaylist_HasNullPlaylistId`; siehe [Baseline](issue-113-2b3b5449ab4949bf9cec9ffbb1329b32-programmabsturz/inventory/tests.md).

## unbekannt

Originalsuchtext, Gerät/OS/Appbuild, minimale Reproduktion und Verfügbarkeit aktueller Server-/Apple-Nachweise. Aktive Planungsreferenz `PLAN-CORR-2026-12-29`, Umgebungsbeschreibung r3 vom 2026-12-29.

Aktiver Teilumfang: Request-/Sitzungskorrelation gemäß Nutzerauftrag vom 2026-12-29 und aktuellem Plan. Alte IDs bleiben zur Nachverfolgung erhalten. Zurückgestellte Aufgaben sind kein Verzicht auf den ursprünglichen Crashauftrag. Der frühere Gesamtplan und seine Prüfung stehen in `issue-113-2b3b5449ab4949bf9cec9ffbb1329b32-programmabsturz/plan.1.md` und `plan-check.1.md`.

| # | Bereich | Aufgabe | Status | Testnachweis |
|---|---|---|---|---|
| 1 | Zustand | `SourceBrowserState.SessionId`, `PendingItemsRequestId` und verbrauchbare Genrekennung für Sitzungs-/Ladungszuordnung ergänzen | Offen | — |
| 2 | Nachrichten | `LoadSourceGenresEffect` und `SourceGenresLoadedMessage` um Sitzung/Genreabrufkennung ergänzen, sämtliche Konstruktorstellen migrieren | Offen | — |
| 3 | Nachrichten | `LoadSourceItemsEffect` und `SourceItemsLoadedMessage` um Anforderungskennung ergänzen, sämtliche Konstruktorstellen migrieren | Offen | — |
| 4 | Logik | `AppUpdate.NewBrowser` und Öffnen/Quellenauswahl mit neuer Sitzung und initialer Anforderung versehen | Offen | — |
| 5 | Logik | `ReloadBrowserItems` mit neuer Kennung pro Genre-/Such-/Retry-Ladung versehen | Offen | — |
| 6 | Logik | `UpdateSourceGenresLoaded` vor Verarbeitung gegen aktive Sitzung/ausstehenden Genreabruf prüfen; akzeptierte Kennung verbrauchen | Offen | — |
| 7 | Logik | `UpdateSourceItemsLoaded` vor Erfolg/Fehler gegen ausstehende Kennung und erwartete Seite prüfen; abgeschlossene Kennung löschen | Offen | — |
| 8 | Logik | `UpdateSourceItemsLoaded` für Appendfehler auf sichtbaren Fehler bei erhaltenen Items/Seite korrigieren | Zurückgestellt – außerhalb Korrelation | — |
| 9 | Logik | `UpdateSourceItemsNextPageRequested`/`UpdateSourceItemsRetryRequested` mit neuer Kennung und kohärenten Lade-/Fehlerflags ergänzen | Offen | — |
| 10 | Handler | `ShellAppEffectHandler.LoadSourceGenresAsync` und `LoadSourceItemsAsync` geben Tokens bei Erfolg/Fehler unverändert zurück | Offen | — |
| 11 | Handler | `TvosAppEffectHandler.LoadSourceGenresAsync` und `LoadSourceItemsAsync` geben Tokens bei Erfolg/Fehler unverändert zurück | Offen | — |
| 12 | Listenabgleich | `SourceItemListSync` als seitengebundene nichtreentrante Instanz mit letztem Pending-Snapshot umstellen; Appendverhalten erhalten | Zurückgestellt – außerhalb Korrelation | — |
| 13 | UI | `SourceBrowserRenderCoordinator` mit Aktivierung, Invalidierung, aktuellem Modell-Leser und vereinigten Renderaufträgen anlegen | Zurückgestellt – außerhalb Korrelation | — |
| 14 | UI | `SourceOverviewPage`-Konstruktor und Lifecycle an seitenlokalen Coordinator/Sync anbinden; fremden/alten Render verhindern | Zurückgestellt – außerhalb Korrelation | — |
| 15 | UI | SourceOverview-Eingabe-/Paging-/Retry-Handler gegen verborgene/fremde Seite sichern, Suchtextspiegelung erhalten | Zurückgestellt – außerhalb Korrelation | — |
| 16 | UI | Vorhandene Lade-/Leer-/Fehler-/Retry-Controls mit AutomationIds und deaktiviertem Retry während eigener Ladung versehen | Zurückgestellt – außerhalb Korrelation | — |
| 17 | Regressionstests | `UpdateSourceItemsLoaded_GenreAndSearchChanged_LateResponseRestoresOldResults` zuerst vor Fix schreiben und rot, danach grün belegen | Offen | — |
| 18 | Regressionstests | `UpdateSourceItemsLoaded_OldAppendHasSamePage_MixesFilterResults` vor Fix rot, danach grün belegen | Offen | — |
| 19 | Regressionstests | `UpdateSourceItemsLoaded_StaleError_StopsCurrentLoading` für Replace/Append vor Fix rot, danach grün belegen | Offen | — |
| 20 | Regressionstests | `UpdateSourceItemsLoaded_AppendFails_HidesRetryError` einschließlich Retry-/Erfolgspfad vor Fix rot, danach grün belegen | Zurückgestellt – außerhalb Korrelation | — |
| 21 | Regressionstests | `UpdateSourceItemsLoaded_ReopenedSameSource_AcceptsPreviousSession` und doppelte Antwort prüfen | Offen | — |
| 22 | Regressionstests | `UpdateSourceGenresLoaded_SourceReopened_AcceptsPreviousGenres` vor Fix rot, danach grün belegen | Offen | — |
| 23 | Regressionstests | `Sync_ReenteredDuringAdd_CorruptsVisibleResults` mit einem/mehreren Observern vor Fix rot, danach grün belegen | Zurückgestellt – außerhalb Korrelation | — |
| 24 | Regressionstests | `Sync_ReenteredDuringRemove_AppliesObsoleteTail` vor Fix rot, danach grün belegen | Zurückgestellt – außerhalb Korrelation | — |
| 25 | Regressionstests | `RequestRender_DeactivateReactivate_RendersOldSnapshot` mit kontrollierter Queue und Altverhaltens-Reproduktion anlegen | Zurückgestellt – außerhalb Korrelation | — |
| 26 | Regressionstests | `RequestRender_Reentered_CreatesNestedRender` auf nicht verschachtelten, vollständigen Render prüfen | Zurückgestellt – außerhalb Korrelation | — |
| 27 | Regressionstests | `RequestRender_QueuedModels_UsesLatestMatchingSource` auf aktuellen passenden Zustand prüfen | Zurückgestellt – außerhalb Korrelation | — |
| 28 | Vertragstests | `SourceLoads_RoundTripCorrelation_OnSuccessAndFailure` für beide Handler ergänzen | Offen | — |
| 29 | Bestandstests | `AppUpdateTests_Sources`-Antworten an tatsächliche Effect-Tokens anbinden, fachliche Assertions erhalten | Offen | — |
| 30 | Bestandstests | `SourceItemListSyncTests` auf Instanzen umstellen; Präfix-, Append-, Leer- und No-Op-Nachweise erhalten | Zurückgestellt – außerhalb Korrelation | — |
| 31 | Vertragstests | `SourcesContractTests` und `SourceOverviewSearchContractTests` auf neue Verdrahtung anpassen, Eingabeschutz erhalten | Zurückgestellt – außerhalb Korrelation | — |
| 32 | Vertragstests | `PageLifecycleContractTests` für SourceOverview um Aktivierungsschutz ergänzen | Zurückgestellt – außerhalb Korrelation | — |
| 33 | Vertragstests | `TvOsBrowsingContractTests` um gemeinsame Tokenänderungen ergänzen | Offen | — |
| 34 | E2E-Infrastruktur | `MockVideoServer` um opt-in Antwortbarriere mit Request-Erkennung/Freigabe/Fehler und sicherem Abbruch ergänzen | Teilweise vorhanden; nur benötigte Korrelationsfälle ergänzen | WIN113-2026-12-29: Antwortbarriere |
| 35 | E2E-Infrastruktur | `UiDriver` um Appfenster-Screenshot und Bounds-Prüfung für Fehlerpanel/Retry ergänzen | Screenshot vorhanden; Bounds-Erweiterung zurückgestellt | WIN113-2026-12-29: Bilder einzeln geprüft |
| 36 | E2E-Infrastruktur | Deterministischen Filme-/Action-/Abenteuer-/Stern-Testbestand mit mindestens 45 Einträgen bereitstellen | Vorhanden | WIN113-2026-12-29: 114 synthetische Filme |
| 37 | E2E-Tests | `Filme_GenreSearchReopenScroll_RemainsResponsive` als vollständigen UI-Happy-Path anlegen | Separat rot; Ursachenklärung zurückgestellt | WIN113-2026-12-29: 60/114; Test unverändert erhalten |
| 38 | E2E-Tests | `Filme_LateResponses_DoNotRestorePreviousResults` mit Vor-Fix-Rotbeleg und Fix-Grünbeleg anlegen | Vor-Fix rot belegt; Grün offen | WIN113-2026-12-29: sichtbare Altantwort |
| 39 | E2E-Tests | `Filme_NoResultsAndLoadFailure_ShowStateAndRetry` inklusive sichtbarer Zustände/Panelgeometrie anlegen | Zurückgestellt – außerhalb Korrelation | — |
| 40 | E2E-Tests | `Filme_PagingFailure_RetryKeepsItemsAndPosition` inklusive Filterwechsel während Retry anlegen | Zurückgestellt – außerhalb Korrelation | — |
| 41 | E2E-Tests | `ReopenSameSource_IgnoresOldItemsAndGenres` mit alten Items sowie spätem Genre-Erfolg/Fehler-Fallback und unveränderter aktueller Genreleiste gemäß Plan prüfen | Offen | — |
| 42 | Verifikation | Vorhandene SourceBrowsing-/SourceSearch-/SourcePaging-E2E inklusive Scrollposition unverändert nachweisen | Offen | — |
| 43 | Verifikation | Beide Maui.Tests-Lanes vollständig ausführen und SourceBrowserService-Vertrag erhalten | Offen | — |
| 44 | Verifikation | Ganze Windows-E2E-Suite sequenziell ausführen, bekannten Playlistfehler getrennt bewerten | Offen | — |
| 45 | Verifikation | Windows-Release-Build ausführen, tatsächliche Warnungen/Fehler mit Baseline vergleichen | Offen | — |
| 46 | Reale Abnahme | Aktuellen autorisierten Testserverstand, Testrolle und funktionierende Testkopplung belegen; fehlende Bereitstellung klären | Abnahmelücke; kein Implementierungsblocker | Unbewiesen; kein Verzicht |
| 47 | Reale Abnahme | Aktive Akzeptanzszenarien auf Windows-Debug-App mit isoliertem Profil ausführen; sämtliche Abnahmebilder einzeln öffnen und Inhalt, Abschneiden/Überstand, Breiten und Lesbarkeit prüfen; je Bild Ergebnis im Abschnitt „Sichtprüfung der Abnahme-Screenshots“ von `test-results.md` dokumentieren | Offen | — |
| 48 | Reale Abnahme | Originalgerät/Build/Reproduktion klären, autorisierten Apple-Nachweis organisieren oder native Prüflücke sichtbar dokumentieren | Abnahmelücke; kein Implementierungsblocker | Unbewiesen; kein Verzicht |
| 49 | Dokumentation | Rot-/Grün-/UI-/Server-Nachweise mit konkreten Snapshots, Stabilitätsbilanz und Restlücken dokumentieren | Offen | — |
| 50 | Dokumentation | Testkopplungs-/Profilbereinigung dokumentieren und deutschen `changes.log`-Eintrag im bestehenden Stil ergänzen | Offen | — |
| 51 | Regressionstests | Filter A→B→A und wiederholte gleiche Quelle mit alten Erfolgs-/Fehlerantworten deterministisch prüfen | Offen | — |
| 52 | Regressionstests | Duplikate von Eintrags-/Genreantwort und Genre-Fallback nach verbrauchter Kennung wirkungslos nachweisen | Offen | — |
| 53 | Regressionstests | Retry derselben Seite erhält frische Kennung; alte Antwort verworfen, aktuelle Antwort verarbeitet | Offen | — |
| 54 | Regressionstests | Positive Kontrollen für aktuelle Replace-/Append-/Leer-/Fehler-/Genreantwort und Detailrückkehr erhalten | Offen | — |
| 55 | Verifikation | Repositoryweit alle geänderten Message-/Effect-Konstruktoren einschließlich tvOS und Tests erfassen und migrieren | Offen | — |
| 56 | E2E-Tests | Altantworttest gezielt grün belegen und Vorher-/Nachherbilder einzeln auf aktuelle sichtbare Titel prüfen | Offen | — |
| 57 | Dokumentation | 60/114-Kombinationsscrolltest unverändert separat rot führen; keine Crash- oder Stallbehebung behaupten | Offen | — |
| 58 | E2E-Tests | `LateFailure_DuringCurrentLoad_KeepsCurrentState` mit gehaltenem aktuellen Abruf und spät freigegebenem Altfehler gemäß Plan prüfen | Offen | — |
| 59 | E2E-Tests | `InitialLoadRetry_ShowsCurrentResults` über sichtbaren bestehenden Erstlade-Retry und kontrollierten aktuellen Erfolg gemäß Plan prüfen | Offen | — |
| 60 | E2E-Tests | `AppendRetry_KeepsItemsAndAppendsOnce` über erneutes Scrollen an die Nachladeschwelle nach Appendfehler gemäß Plan prüfen | Offen | — |
| 61 | E2E-Tests | `FilterChanged_IgnoresOldAppend` mit alter gehaltener Action-Folgeseite und sichtbaren aktuellen Abenteuer-Titeln gemäß Plan prüfen | Offen | — |
