using System;
using System.Collections.Generic;
using System.Linq;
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
            PluginContext.Log.Info("Initializing WeightedAlertPlugin");

            subscriptions.Push(new WeightedOrderWatcher());

            PluginContext.Log.Info("WeightedAlertPlugin started");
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
