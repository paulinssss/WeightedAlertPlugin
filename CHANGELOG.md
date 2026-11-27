# Changelog

Tutte le modifiche rilevanti a **WeightedAlertPlugin** sono documentate in questo file.
Il formato segue [Keep a Changelog](https://keepachangelog.com/it/1.1.0/) e il versionamento segue [Semantic Versioning](https://semver.org/lang/it/).

## [1.1.0] - 2026-11-27
### Aggiunto
- Supporto multilingua tramite file `.resx` standard .NET (`Resources.resx` in Inglese come fallback di default, `Resources.en-US.resx` e `Resources.it-IT.resx`) con generazione automatica dei satellite assemblies (`en-US\` e `it-IT\WeightedAlert.resources.dll`).
- Lettura della cultura del terminale SyrveFront all'avvio (`GetHostTerminalSettings`) e aggiornamento dinamico su `CurrentCultureChanged`.

## [1.0.0] - 2026-11-27
### Aggiunto
- Prima versione del plugin SyrveFront POS (API V8) per l'avviso su articoli venduti a peso (`kg`).
- Sottoscrizione agli eventi `BeforeOrderBill` e `NavigatingToPaymentScreen` tramite `INotificationService`.
- Popup modale (`IViewManager.ShowOkPopup`) con riepilogo di nome articolo, quantità (3 decimali) e prezzo (2 decimali) per ogni voce attiva in `kg`.
- Versionamento assembly nel `.csproj` e log della versione all'avvio del plugin.
