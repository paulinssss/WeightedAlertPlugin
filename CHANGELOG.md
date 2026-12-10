# Changelog

All notable changes to **WeightedAlertPlugin** are documented in this file.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and versioning follows [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.1.0] - 2026-11-27
### Added
- Multilingual support via standard .NET `.resx` files (`Resources.resx` in English as default fallback, `Resources.en-US.resx`, and `Resources.it-IT.resx`) with automatic generation of satellite assemblies (`en-US\` and `it-IT\WeightedAlert.resources.dll`).
- Reading of the SyrveFront terminal culture on startup (`GetHostTerminalSettings`) and dynamic updates on `CurrentCultureChanged`.

## [1.0.0] - 2026-11-27
### Added
- Initial release of the SyrveFront POS (API V8) plugin for alerting on items sold by weight (`kg`).
- Subscription to `BeforeOrderBill` and `NavigatingToPaymentScreen` events via `INotificationService`.
- Modal popup (`IViewManager.ShowOkPopup`) summarizing item name, quantity (3 decimals), and price (2 decimals) for every active `kg` item.
- Assembly versioning in `.csproj` and version logging on plugin startup.
