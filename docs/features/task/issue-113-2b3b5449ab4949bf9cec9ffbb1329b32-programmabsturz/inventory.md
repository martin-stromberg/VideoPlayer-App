# Bestandsaufnahme: Programmabsturz beim Quellen-Browsing „Filme"

## unbewiesen

- Der gemeldete Absturz ist nicht auf der betroffenen iOS-/iPadOS-Installation reproduziert; der Loghinweis zur UIKit-Batch-Update-Inkonsistenz belegt keine Ursache.
- Die E2E-Suite bestand nicht vollständig: 73 von 74 bestanden; ein Fehler in einer anderen Testklasse ist im Baseline-Bericht aufgeführt. Die betroffene Geräteplattform ist unbekannt.

## kaputt

- Die zwei Maui.Tests-Lanes sind ohne Fehler abgeschlossen. Ein Fehler ist in der vollständigen E2E-Suite nachgewiesen; Details und Nachweis stehen in [tests.md](inventory/tests.md).

## unbekannt

- Der konkrete Ablauf, Suchbegriff, Geräte-/OS-/Buildstand sowie Server- und Netzwerkzustand aus dem Fehlerbericht sind offen.
- Der Gegenstück-Test gegen den aktuellen Server und die betroffene iOS-/iPadOS-Installation sind nicht geprüft. Die vorhandene lokale Server-Testinstallation ist älter als der verfügbare neueste Serverstand; iOS-/tvOS-Builds und reale Geräte sind in diesem Windows-Nachweis nicht abgedeckt.

Analysiert wurde das Quellen-Browsing der MAUI-App zu [Anforderung](requirement.md), insbesondere Genre- und Suchwechsel, Wiederöffnung und Paging der Ergebnisliste.

## Zusammenfassung

- Vorhanden sind ein MVU-Zustand für Quelle, Genre, Suche, Paging und Lade-/Fehler-/Leerzustände sowie der Service zum Laden und Mappen der Quellenresultate.
- `SourceOverviewPage` aktualisiert die gebundene `ObservableCollection<SourceMediaItem>` über `SourceItemListSync`; Folgeseiten werden angehängt, Filter-/Suchwechsel setzen die Modellliste ab Seite 0 zurück. Das tvOS-Gegenstück `SourceBrowserViewController` aktualisiert bei geänderten Items per `UICollectionView.ReloadData`.
- Der Baseline-Lauf `Category!=OsInterface` bestand mit **1223/1223** Tests; der `Category=OsInterface`-Lauf bestand mit **263/263**. Die E2E-Suite bestand mit **73/74** Tests; ein bestehender Fehler ist nachgewiesen. Der Windows-Release-Build lief mit Exit 0 und drei Warnungen. Die Maui.Tests-Lanes liefen auf .NET 10 Runtime 10.0.16 mit SDK 11.0.101.
- [Test-Ausgangszustand und Nachweise](inventory/tests.md) dokumentieren alle Läufe, Build-Warnungen, den einen E2E-Fehler, den anfänglichen NuGet-Zugriffsfehler und die verbleibenden Umgebungs-/Gegenstück-Lücken.

## Details

- [Datenmodelle](inventory/models.md)
- [Logik und UI](inventory/logic.md)
- [Interfaces](inventory/interfaces.md)
- [Tests](inventory/tests.md)






