# WeightedAlertPlugin

Plugin for **SyrveFront POS** (`.NET Framework 4.7.2`, **API V8**) that alerts the operator before printing a guest bill or navigating to the payment screen whenever the order contains items sold by weight (`kg`).

## Features

- **Intercepted events** (`INotificationService`):
  - `BeforeOrderBill` — before printing the guest bill.
  - `NavigatingToPaymentScreen` — when navigating from the order screen to the payment/total screen.
- **Item filter**:
  - Inspects all active `IOrderProductItem` entries (`!item.Deleted`) in the current order.
  - Selects items whose measuring unit (`IProduct.MeasuringUnitName`) is `"kg"` (case-insensitive, trimmed comparison).
- **Operator popup** (`IViewManager.ShowOkPopup`):
  - If at least one `kg` item is found, displays a blocking modal popup with a single **OK** button listing for each item:
    - **Item name** (`ProductCustomName` if set, otherwise `Product.Name`)
    - **Quantity** (`IOrderCookingItem.Amount` with 3 decimals + unit)
    - **Price** (`IOrderProductItem.Price` with 2 decimals)
  - Pressing **OK** returns control to SyrveFront and the original operation (guest bill printing or opening the payment screen) proceeds normally.
  - If there are no `kg` items in the order, nothing is shown.

## Technical Requirements

- `.NET Framework 4.7.2` (`net472`)
- `Resto.Front.Api.V8` (`8.7.6032`)
- `System.Reactive` (`4.2.0`, provided by the SyrveFront host)
- `LicenseModuleId`: `21150218` (configured in `[PluginLicenseModuleId]` and `Manifest.xml`)
- **Localization**: standard .NET `.resx` files with satellite assemblies (`en-US\WeightedAlert.resources.dll`, `it-IT\WeightedAlert.resources.dll`, English default fallback) and automatic updates on `CurrentCultureChanged`.

## Building

```powershell
dotnet build WeightedAlert.csproj --configuration Release
```

Compiled files are output directly into the deployment-ready folder:

```text
bin\Release\Resto.Front.Api.WeightedAlert.V8\
```

*(or `bin\Debug\Resto.Front.Api.WeightedAlert.V8\` in Debug configuration).*

## Installation in SyrveFront

1. Build the project.
2. Copy the entire `Resto.Front.Api.WeightedAlert.V8` folder into the SyrveFront `Plugins\` directory.
3. Verify that `WeightedAlert.dll` and `Manifest.xml` are present inside the folder.
4. Restart SyrveFront and check the logs for `WeightedAlertPlugin` startup messages.
