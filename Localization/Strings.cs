using System;
using System.Globalization;
using System.Resources;

namespace WeightedAlert.Localization
{
    internal static class Strings
    {
        private static readonly ResourceManager ResourceManager = new ResourceManager(
            "WeightedAlert.Localization.Resources",
            typeof(Strings).Assembly);

        private static CultureInfo ResolveCulture()
        {
            var culture = CultureInfo.CurrentUICulture ?? CultureInfo.CurrentCulture;
            if (culture != null && culture.TwoLetterISOLanguageName.Equals("it", StringComparison.OrdinalIgnoreCase))
            {
                return culture.Name.Equals("it-IT", StringComparison.OrdinalIgnoreCase)
                    ? culture
                    : CultureInfo.GetCultureInfo("it-IT");
            }

            return culture ?? CultureInfo.InvariantCulture;
        }

        private static string Get(string key) => ResourceManager.GetString(key, ResolveCulture()) ?? key;

        public static string PopupTitle => Get(nameof(PopupTitle));
        public static string PopupOkButtonText => Get(nameof(PopupOkButtonText));
        public static string PopupMessageHeader => Get(nameof(PopupMessageHeader));
        public static string PopupMessageFooter => Get(nameof(PopupMessageFooter));
        public static string ItemEntryFormat => Get(nameof(ItemEntryFormat));
    }
}
