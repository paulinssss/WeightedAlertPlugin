using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting;
using Resto.Front.Api;
using Resto.Front.Api.Attributes;
using Resto.Front.Api.Attributes.JetBrains;

namespace WeightedAlert
{
    [UsedImplicitly]
    [PluginLicenseModuleId(21150218)]
    public sealed class WeightedAlertPlugin : IFrontPlugin
    {
        private readonly Stack<IDisposable> subscriptions = new Stack<IDisposable>();

        public WeightedAlertPlugin()
        {
            var assemblyName = Assembly.GetExecutingAssembly().GetName();
            PluginContext.Log.Info($"Initializing {assemblyName.Name} v{assemblyName.Version}");

            ApplyHostCulture();

            subscriptions.Push(
                PluginContext.Notifications.CurrentCultureChanged.Subscribe(xc =>
                    ApplyCulture(xc.culture, xc.uiCulture)));

            subscriptions.Push(new WeightedOrderWatcher());

            PluginContext.Log.Info($"{assemblyName.Name} v{assemblyName.Version} started");
        }

        private static void ApplyHostCulture()
        {
            try
            {
                var settings = PluginContext.Operations.GetHostTerminalSettings();
                ApplyCulture(settings.Culture, settings.UICulture);
            }
            catch (Exception ex)
            {
                PluginContext.Log.Warn($"WeightedAlert: could not read host terminal culture: {ex.Message}");
            }
        }

        private static void ApplyCulture(CultureInfo culture, CultureInfo uiCulture)
        {
            if (culture != null)
            {
                CultureInfo.CurrentCulture = culture;
                CultureInfo.DefaultThreadCurrentCulture = culture;
            }

            if (uiCulture != null)
            {
                CultureInfo.CurrentUICulture = uiCulture;
                CultureInfo.DefaultThreadCurrentUICulture = uiCulture;
            }
        }

        public void Dispose()
        {
            while (subscriptions.Any())
            {
                var subscription = subscriptions.Pop();
                try
                {
                    subscription.Dispose();
                }
                catch (RemotingException)
                {
                    // nothing to do with the lost connection
                }
            }

            PluginContext.Log.Info("WeightedAlertPlugin stopped");
        }
    }
}
