# Plugins für SHK Pro entwickeln

Mit diesem Paket entwickeln Sie eigene Plugins für [SHK Pro](https://github.com/LilHerb86/ShkPro-Downloads/releases).

| Ordner oder Datei | Inhalt |
| --- | --- |
| `Plugin-Anleitung.pdf` | Schritt für Schritt zum eigenen Plugin, mit allen Möglichkeiten und Grenzen |
| `packages` | das NuGet-Paket `ShkPro.PluginSdk` |
| `samples/Firma.Lager` | Beispiel mit Liste, Formular, eigener Tabelle und Menü |
| `CHANGELOG.md` | Änderungen je Version |
| `LICENSE.md` | Nutzungsbedingungen |

## Loslegen
Sie brauchen Visual Studio 2026 oder das .NET 11 SDK und Windows mit installiertem SHK Pro.

1. Dieses Repository klonen oder als ZIP herunterladen.
2. `plugin-sdk/PluginSamples.slnx` öffnen und erstellen. Das Paket wird von selbst gefunden.
3. Den Entwicklermodus einschalten und das Plugin ausprobieren: `Plugin-Anleitung.pdf`, Kapitel 3. Dafür brauchen Sie eine Lizenz mit Entwicklermodus.

Für ein eigenes Projekt kopieren Sie `nuget.config` und den Ordner `packages` daneben.

## Versionen
Die ersten beiden Stellen der Paketversion sind die Version der Schnittstelle, `apiVersion` in `plugin.json`. Die erste Stelle muss mit der von SHK Pro übereinstimmen, die zweite darf nicht höher sein. Hier liegt immer die neueste Version.

## Weitergeben
SHK Pro lädt außerhalb des Entwicklermodus nur signierte Plugins. Ein Release-Build legt unter `bin` eine Datei `.shkplugin` ab, die der Hersteller von SHK Pro prüft und signiert.
