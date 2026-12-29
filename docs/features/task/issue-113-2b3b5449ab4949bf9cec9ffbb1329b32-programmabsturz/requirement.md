# Übersetzte Anforderung: Programmabsturz beim Quellen-Browsing „Filme"

Quelle: `issue.md` (Issue #113), Aufgaben-ID `2b3b5449-ab49-49bf-9cec-9ffbb1329b32`.

## Anforderungstyp

`Fehlerbericht`

**Beobachtetes Fehlverhalten:** Während eines noch nicht minimal bestätigten Ablaufs mit Genrewechseln und Suche in der Quelle „Filme" bleibt die sichtbare Ergebnisliste nach dem Absenden der Suche sowie nach weiteren Genrewechseln unverändert. Nach dem Verlassen und erneuten Öffnen der Quelle beendet sich die App beim Scrollen der Filmliste. Welche Schritte für den Absturz erforderlich sind, ist offen.

**Erwartetes Verhalten:** Genre- und Suchwechsel aktualisieren die Ergebnisliste sichtbar oder zeigen einen eindeutigen Lade-, Leer- oder Fehlerzustand. Die Quelle „Filme" lässt sich erneut öffnen und scrollen, ohne dass die App abstürzt.

## Fachliche Zusammenfassung

Das Quellen-Browsing der Quelle „Filme" soll Genre- und Suchänderungen als sichtbare Aktualisierung oder eindeutigen Zustand darstellen. Wiederholtes Verlassen und erneutes Öffnen der Quelle mit anschließendem Scrollen darf die App nicht beenden. Der beobachtete Ablauf und die dafür erforderlichen Schritte sind noch nicht zuverlässig reproduziert.

## Fachlicher Scope

- **Verarbeitungseinheit:** Eine Browsing-Sitzung der Quelle „Filme" einschließlich der darin ausgelösten Genre- und Suchänderungen sowie des erneuten Öffnens und Nachladens beim Scrollen.
- **Auslösende Ereignisse:** Quelle „Filme" öffnen; Genre „Action" und später „Alle" bzw. „Abenteuer" auswählen; Suchbegriff eingeben und Suche absenden; zur Startseite navigieren, „Filme" erneut öffnen und in der Liste scrollen. Die Notwendigkeit und Reihenfolge einzelner Ereignisse sind noch nicht bestätigt.
- **Erwartete Wirkung:** Nach Genre- oder Suchwechsel ist entweder die passende Ergebnisliste sichtbar oder ein eindeutiger Lade-, Leer- oder Fehlerzustand. Beim erneuten Öffnen und Scrollen bleibt die App bedienbar und stürzt nicht ab.
- **Umgang mit fehlenden Objekten:** Im Issue ist kein zusätzlich anzulegendes fachliches Objekt genannt. Ob die Suche keine Treffer oder einen Server-/Netzwerkfehler liefert, ist offen; der resultierende Zustand muss für Anwender eindeutig erkennbar sein.
- **Scope-Ausschlüsse:** Keine Aussagen zu anderen Quellen, zu nicht beschriebenen Browsing-Funktionen oder zu einer bestimmten technischen Fehlerursache. Die gemeldete UIKit-Batch-Update-Inkonsistenz ist ein Loghinweis, keine bestätigte Ursachenfeststellung.

## Betroffene Klassen und Komponenten

- `SourceOverviewPage` — Quellenübersicht mit Genre-Auswahl, Suche, Liste und UI-Zuständen; im Issue als `UpdateUi` im Stack genannt.
- `SourceItemListSync` — im protokollierten Stack genannter Synchronisationsschritt zwischen Ergebnisliste und UI.
- `ObservableCollection<SourceMediaItem>` — im Stack genannte Listenänderung.
- `UICollectionView` — UIKit-Komponente, deren inkonsistente Batch-Updates das Log meldet.
- `SourceBrowser`-Ablauf für Genre- und Suchänderungen sowie Ergebnisse/Fehlerzustände.
- Regressionstests für die noch zu bestätigende Reproduktion und für sichtbare Zustandswechsel; konkrete Testfälle hängen von der Klärung der offenen Reproduktionsdetails ab.

Die genannten Komponenten übernehmen die Bezeichnungen aus dem Issue und dessen Log. Eine konkrete Fehlerursache oder notwendige Änderung an einer dieser Komponenten ist damit nicht festgelegt.

## Implementierungsansatz

Die spätere Untersuchung muss den gemeldeten Ablauf zunächst reproduzierbar machen und die sichtbaren Zustände bei Suche und Genrewechseln nachvollziehbar prüfen. Für den Absturz ist der im Log genannte Pfad `SourceOverviewPage.UpdateUi` → `SourceItemListSync.Sync` → `ObservableCollection<SourceMediaItem>.Add` → `UICollectionView.InsertItems` zu untersuchen. Das Log allein bestimmt noch keine Korrektur; insbesondere ist offen, ob die Abweichung bereits bei Filter-/Suchwechseln, beim erneuten Öffnen oder erst beim Scrollen entsteht.

## Konfiguration

Keine Konfiguration gefordert.

## Offene Fragen

- Welcher Suchbegriff wurde verwendet?
- Welches Gerätemodell, welche OS-Version und welche installierte App-Version bzw. welcher Build waren betroffen?
- Wie häufig tritt der Absturz auf und lässt er sich zuverlässig reproduzieren?
- Waren Netzwerk-/Serverfehler oder leere Suchergebnisse beteiligt?
- Entsteht bereits durch Genre- oder Suchwechsel ohne Verlassen und erneutes Öffnen eine Inkonsistenz?
- Welche der beschriebenen Schritte sind für den Absturz tatsächlich erforderlich, insbesondere Suchbegriff, Scrollposition, vorherige Genrewechsel, erneutes Öffnen und Nachladen?
- Welche sichtbare Reaktion war für den verwendeten Suchbegriff und die gewählten Genres fachlich zu erwarten?
- Welche genaue Plattform und App-Version sind dem Log zuzuordnen? Der UIKit-Stack deutet auf iOS/iPadOS hin, bestätigt dies aber nicht.

## Umgebungsreferenz

Laut Umgebungsbeschreibung der Entwicklungsmaschine, geprüft am 2026-12-29. Diese Referenz beschreibt die Entwicklungsumgebung und ist kein Nachweis zur betroffenen Geräteplattform oder zum Absturz.

## Nutzersteuerung nach Windows-Reproduktion (2026-12-29)

Nach dem Auftrag „ja, schau erst mal, ob du hier in windows das problem nachvollziehen kannst“ wurde auf unverändertem Produktivcode ein falscher sichtbarer Listenstand durch eine kontrolliert verspätete Antwort belegt. Der native Crash wurde nicht reproduziert; der kombinierte Scrolltest bleibt bei 60/114 rot mit ungeklärter Ursache. Beleg: [windows-reproduction.md](windows-reproduction.md), Snapshot `WIN113-2026-12-29`.

Darauf folgte der Nutzerauftrag:

> Okay. Also dieser Abruf könnte schonmal gehärtet werden, so dass Antworten alter Requests verworfen werden und nicht mehr in die Ausgabe gelangen. Ich könnte mir vorstellen, dass das aktuelle Durcheinander zu Instabilitäten führt.

Damit ist die Korrektur des belegten Altantwortfehlers freigegeben: Quellenabrufe einschließlich Erfolg, Fehler, Paging, Retry, erneuter gleicher Quellenauswahl und Genreabrufen erhalten eine wirksame Request-/Sitzungszuordnung. Nur die aktuell erwartete Antwort darf sichtbare Ergebnisse und zugehörige Zustände verändern; aktuelle Antworten funktionieren weiterhin. Hierfür ist keine erneute Freigabefrage offen.

Der aktive [Teilplan](plan.md) umfasst die gemeinsame MVU-Logik und notwendige MAUI-/tvOS-Handleranpassungen. Sync-/Render-Refactoring, neue Pagingfehlerdarstellung und Behebung des ungeklärten Scroll-Timeouts sind zurückgestellt. Die ursprüngliche Anforderung oben bleibt erhalten: Der Nutzer vermutet einen Zusammenhang mit Instabilitäten; das ist kein belegter Ursachenzusammenhang und keine Freigabe, den Originalcrash als behoben auszugeben. Originalgeräte-/aktuelle Servernachweise bleiben unbewiesen, ohne Verzicht oder vollständige Abnahme.
