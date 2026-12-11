using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Services
{
    public static class CurrencyNameHelper
    {
        private static readonly Dictionary<string, string> Names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "USD", "دولار أمريكي" },
            { "ILS", "شيكل" },
            { "JOD", "دينار أردني" },
            { "EGP", "جنيه مصري" },
            { "SAR", "ريال سعودي" },
            { "AED", "درهم إماراتي" },
            { "KWD", "دينار كويتي" },
            { "QAR", "ريال قطري" },
            { "BHD", "دينار بحريني" },
            { "OMR", "ريال عماني" },
            { "TRY", "ليرة تركية" }
        };

        public static string GetArabicName(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return string.Empty;

            return Names.TryGetValue(code.Trim(), out string name) ? name : code.Trim().ToUpperInvariant();
        }
    }
}
