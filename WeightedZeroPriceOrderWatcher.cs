using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reactive.Disposables;
using System.Runtime.Remoting;
using Resto.Front.Api;
using Resto.Front.Api.Attributes.JetBrains;
using Resto.Front.Api.Data.Orders;
using Resto.Front.Api.UI;

namespace WeightedZeroPriceAlert
{
    internal sealed class WeightedZeroPriceOrderWatcher : IDisposable
    {
        private const string WeightMeasuringUnit = "kg";
        private const string PopupTitle = "Attenzione: verifica articoli a peso";
        private const string PopupOkButtonText = "OK";

        private readonly CompositeDisposable subscriptions;

        public WeightedZeroPriceOrderWatcher()
        {
            subscriptions = new CompositeDisposable
            {
                PluginContext.Notifications.BeforeOrderBill.Subscribe(
                    x => CheckOrderAndNotify(x.order, x.vm, nameof(INotificationService.BeforeOrderBill))),
                PluginContext.Notifications.NavigatingToPaymentScreen.Subscribe(
                    x => CheckOrderAndNotify(x.order, x.vm, nameof(INotificationService.NavigatingToPaymentScreen)))
            };
        }

        private static void CheckOrderAndNotify([CanBeNull] IOrder order, [CanBeNull] IViewManager vm, string triggerName)
        {
            if (order == null || vm == null)
                return;

            var weightedItems = FindWeightedOrderItems(order);
            if (weightedItems.Count == 0)
                return;

            var formattedEntries = weightedItems
                .Select(FormatItemEntry)
                .ToList();

            PluginContext.Log.Info(
                $"[{triggerName}] Order #{order.Number}: found {weightedItems.Count} weighted (kg) item(s): {string.Join(", ", formattedEntries)}");

            var itemsList = string.Join(Environment.NewLine, formattedEntries.Select(entry => "- " + entry));
            var message = "Attenzione: all'interno dell'ordine sono presenti i seguenti articoli a peso:" +
                          Environment.NewLine + Environment.NewLine +
                          itemsList +
                          Environment.NewLine + Environment.NewLine +
                          "Controllare che quantità e prezzi siano corretti.";

            // Modal popup with single OK button; returning normally lets SyrveFront proceed.
            vm.ShowOkPopup(PopupTitle, message, PopupOkButtonText);
        }

        private static IReadOnlyList<IOrderProductItem> FindWeightedOrderItems([NotNull] IOrder order)
        {
            if (order.Items == null || order.Items.Count == 0)
                return Array.Empty<IOrderProductItem>();

            return order.Items
                .OfType<IOrderProductItem>()
                .Where(IsActiveWeightedItem)
                .ToList();
        }

        private static bool IsActiveWeightedItem([NotNull] IOrderProductItem item)
        {
            if (item.Deleted)
                return false;

            var product = item.Product;
            if (product == null)
                return false;

            var unit = product.MeasuringUnitName != null ? product.MeasuringUnitName.Trim() : null;
            return string.Equals(unit, WeightMeasuringUnit, StringComparison.OrdinalIgnoreCase);
        }

        private static string FormatItemEntry([NotNull] IOrderProductItem item)
        {
            var name = GetDisplayName(item);
            var unit = item.Product != null && !string.IsNullOrWhiteSpace(item.Product.MeasuringUnitName)
                ? item.Product.MeasuringUnitName.Trim()
                : WeightMeasuringUnit;
            var formattedAmount = item.Amount.ToString("0.000", CultureInfo.CurrentCulture);
            var formattedPrice = item.Price.ToString("0.00", CultureInfo.CurrentCulture);
            return $"{name} — Quantità: {formattedAmount} {unit} — Prezzo: {formattedPrice}";
        }

        private static string GetDisplayName([NotNull] IOrderProductItem item)
        {
            if (!string.IsNullOrWhiteSpace(item.ProductCustomName))
                return item.ProductCustomName.Trim();

            return item.Product != null ? item.Product.Name : string.Empty;
        }

        public void Dispose()
        {
            try
            {
                subscriptions.Dispose();
            }
            catch (RemotingException)
            {
                // nothing to do with the lost connection
            }
        }
    }
}
