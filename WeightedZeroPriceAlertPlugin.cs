using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting;
using Resto.Front.Api;
using Resto.Front.Api.Attributes;
using Resto.Front.Api.Attributes.JetBrains;

namespace WeightedZeroPriceAlert
{
    [UsedImplicitly]
    [PluginLicenseModuleId(21150218)]
    public sealed class WeightedZeroPriceAlertPlugin : IFrontPlugin
    {
        private readonly Stack<IDisposable> subscriptions = new Stack<IDisposable>();

        public WeightedZeroPriceAlertPlugin()
        {
            PluginContext.Log.Info("Initializing WeightedZeroPriceAlertPlugin");

            subscriptions.Push(new WeightedZeroPriceOrderWatcher());

            PluginContext.Log.Info("WeightedZeroPriceAlertPlugin started");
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

            PluginContext.Log.Info("WeightedZeroPriceAlertPlugin stopped");
        }
    }
}
