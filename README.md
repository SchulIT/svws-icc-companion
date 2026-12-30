# SVWS ICC Companion

Tool für den Im- und Export aus dem SVWS Server ins ICC (und umgekehrt).

## Aktueller Funktionsumfang

* Hochladen der Stammdaten vom SVWS Server ins ICC
* Herunterladen von Noten, Fehlstunden und Zeugnisbemerkungen aus dem ICC (erspart die Nutzung externer Notenmodule)

## Installation

### Windows

Die Installation ist über die via GitHub bereitgestellten Pakete (ZIP-Ordner zum entpacken, MSIX, eigenständige EXE-Datei) möglich. 

### Linux

Die Installation ist über die bereitgestellten Pakete (ZIP, AppImage, DEB, RPM) möglich.

### macOS

Leider müssen Pakete für macOS aktuell noch selbstständig gebaut werden.

## Einrichtung

**Wichtig für Linux-Benutzer:** Die Konfigurationsdatei wird unter `/usr/share/SchulIT/SvwsIccCompanion` abgelegt. Vor dem ersten Start muss dieses Verzeichnis händisch angelegt werden und die Besitzrechte so geändert werden, dass der ausführende Benutzer (des SVWS ICC Companions) darauf Zugriff hat (mindestens lesend, schreibend kann dann auch Einstellungen verändern).

Nach der Installation müssen einige Einstellungen vorgenommen werden. Diese werden einem automatisch in der Anwendung präsentiert.

**Wichtig:** Bevor man speichern kann, muss man die Einstellungen überprüfen lassen (Button ganz oben). Erst danach ist der Button zum Speichern der Einstellungen freigegeben.

## Token für ICC-Zugriff generieren

Für das ICC wird ein Token benötigt, mit dem das Tool Daten im- bzw. exportieren kann. Dazu mittels SSH auf den Server des ICCs und in das entsprechede Verzeichnis navigieren.

```bash
$ php bin/console app:import_export:create_app <Name der Anwendung> <kann Exportieren> <kann Importieren?> <optional:Beschreibung>
```

Beispiele:

```
$ php bin/console app:import_export:createa_app svws-companion true false # kann nur exportieren; keine Beschreibung
$ php bin/console app:import_export:createa_app svws-companion true true "SVWS ICC Companion in der Verwaltung" # kann sowohl importieren als auch exportieren; inkl. Beschreibung
```

Das erzeugte Token dann entsprechend im Client eintragen.

## Migration von SchILD 2 zum SVWS-Server

Migriert man im laufenden Schuljahr von SchILD zum SVWS-Server müssen folgende Dinge beachtet werden.

1. Externe ID für Lehrkräfte: anstatt dem Kürzel wird fortan die ID in der SVWS-Datenbank verwendet. In der ICC-Datenbank muss daher für alle Lehrkräfte die "Externe ID" auf die ID in der SVWS-Datenbank gesetzt werden. Dieser Prozess lässt sich durchaus automatisieren.

2. Externe ID für Lernplattformen: falls man bereits Lernplattformen online angelegt hat, müssen diese auch in SchILD angelegt werden und die Spalte "Externe ID" muss der ID in der SVWS-Datenbank entsprechen.

