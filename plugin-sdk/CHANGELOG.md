# Änderungen

## 3.2
Plugins für 3.0 und 3.1 laufen unverändert weiter.

- Einheitliche Aktionsleiste für alle Listen: Neu, Öffnen, Löschen, Aktualisieren und Drucken stehen in der Leiste, Importieren und Exportieren unter „Weitere Aktionen“. Listen von Plugins bekommen das ohne Änderung.
- Eigene Dateiformate für Listen: `AddListExporter` mit `IListExporter` und `AddListImporter` mit `IListImporter`.
- Bilder und Dokumente an Anlagen und Geräten: `IAttachmentService` mit `Attachment`.
- Fertige Berichte aus anderen Programmen übernehmen: `IServiceReportService.ImportAsync`. Solche Berichte haben `ServiceReport.IsImported`.
- Stammdaten in großer Zahl anlegen und ändern: `ImportAsync` für Kunden, Standorte, Hersteller, Lieferanten und Personen (`IImportableRecordService`).
- Weitere Dienste für Plugins: `IServiceReportService`, `IDeviceTypeService`, `IComponentGroupService` und `IServiceKindService`.
- Fenster, die sich selbst schließen können: `ISelfClosingPart`.
- Plugins einer Art schließen sich gegenseitig aus: `exclusiveKind` in `plugin.json`.
- Daten vom Abgleich mit dem Firmenserver ausschließen: `LocalDataAttribute` für einzelne Tabellen, `PluginDbContext.IsLocal` für alle.
- Korrektur: Ansichten von Plugins erscheinen nicht mehr in leeren Auswahlfeldern.
- Einstellungsseiten können die ganze Breite nutzen: `SettingsPage.IsWide`. Neues Symbol `Icon.More`.

## 3.1
Plugins für 3.0 laufen unverändert weiter.

- Neue Stammdaten „Standorte“: `Site`, Rechtebereich `Sites`, auch in eigenen Abfragen. `Installation` enthält zusätzlich die kopierten Angaben des Standorts.
- Felder von Baugruppen können Bedingungen haben (`FieldActivation`) und ihre Werte aus einer zentralen Auswahlliste beziehen (`ChoiceSource.SharedList`).
- Fenster mit eigenem Text zum Schließen: `EditRequest.CancelText`.
- „Weitere Aktionen“ in der Aktionsleiste: `TabViewModel.GetMoreActions`.
- `IconButton` und `CopyButton` für Schaltflächen neben Eingabefeldern, neue Symbole `Icon.Add`, `Icon.Check`, `Icon.Edit`, `Icon.Sign` und weitere.
- `FormPage.MissingCount` zeigt in der Navigation, wie viele Pflichtangaben fehlen, `FormField.IsComplete` kennzeichnet sie farblich.

## 3.0
Erste öffentliche Version.
