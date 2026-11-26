# WeightedZeroPriceAlert

Plugin per **SyrveFront POS** (`.NET Framework 4.7.2`, **API V8**) che avvisa l'operatore prima della stampa del preconto o del passaggio alla schermata pagamenti quando nell'ordine sono presenti articoli venduti a peso (`kg`).

## Funzionalità

- **Eventi intercettati** (`INotificationService`):
  - `BeforeOrderBill` — prima della stampa del preconto (guest-bill).
  - `NavigatingToPaymentScreen` — al passaggio dalla schermata ordine alla schermata pagamenti/totale.
- **Filtro articoli**:
  - Ispeziona tutte le voci `IOrderProductItem` attive (`!item.Deleted`) dell'ordine corrente.
  - Seleziona gli articoli la cui unità di misura (`IProduct.MeasuringUnitName`) è `"kg"` (confronto case-insensitive, con trim).
- **Popup operatore** (`IViewManager.ShowOkPopup`):
  - Se viene trovato almeno un articolo in `kg`, mostra un popup modale bloccante con pulsante singolo **OK** elencando per ogni voce:
    - **Nome articolo** (`ProductCustomName` se valorizzato, altrimenti `Product.Name`)
    - **Quantità** (`IOrderCookingItem.Amount` con 3 decimali + unità)
    - **Prezzo** (`IOrderProductItem.Price` con 2 decimali)
  - Alla pressione di **OK** il controllo torna a SyrveFront e l'operazione originale (stampa preconto o apertura pagamenti) prosegue regolarmente.
  - Se nell'ordine non ci sono articoli in `kg`, non viene mostrato nulla.

## Requisiti Tecnici

- `.NET Framework 4.7.2` (`net472`)
- `Resto.Front.Api.V8` (`8.7.6032`)
- `System.Reactive` (`4.2.0`, fornito dall'host SyrveFront)
- `LicenseModuleId`: `21150218` (configurato in `[PluginLicenseModuleId]` e `Manifest.xml`)

## Compilazione

```powershell
dotnet build WeightedZeroPriceAlert.csproj --configuration Release
```

I file compilati vengono generati direttamente nella cartella pronta per l'installazione:

```text
bin\Release\Resto.Front.Api.WeightedZeroPriceAlert.V8\
```

*(oppure `bin\Debug\Resto.Front.Api.WeightedZeroPriceAlert.V8\` in configurazione Debug).*

## Installazione su SyrveFront

1. Compilare il progetto.
2. Copiare l'intera cartella `Resto.Front.Api.WeightedZeroPriceAlert.V8` nella directory `Plugins\` di SyrveFront.
3. Verificare che all'interno siano presenti `WeightedZeroPriceAlert.dll` e `Manifest.xml`.
4. Riavviare SyrveFront e controllare i log per i messaggi di avvio di `WeightedZeroPriceAlertPlugin`.
