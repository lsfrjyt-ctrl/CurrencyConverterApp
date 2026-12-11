using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Models
{
    /// <summary>
    /// يمثل أسعار الصرف ليوم واحد مقابل الدولار الأمريكي.
    /// يطبق مبدأ التغليف (Encapsulation) عبر التحقق من صحة الحقول.
    /// </summary>
    public class ExchangeRateDay
    {
        private DateTime _date;
        private string _baseCurrency;
        private Dictionary<string, decimal> _rates;

        public DateTime Date
        {
            get { return _date; }
            set { _date = value.Date; }
        }

        public string BaseCurrency
        {
            get { return _baseCurrency; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().ToUpperInvariant() != "USD")
                    throw new ArgumentException("العملة المرجعية يجب أن تكون USD.");
                _baseCurrency = "USD";
            }
        }

        public Dictionary<string, decimal> Rates
        {
            get { return _rates; }
            set
            {
                if (value == null || value.Count == 0)
                    throw new ArgumentException("قاموس الأسعار لا يمكن أن يكون فارغاً.");
                _rates = new Dictionary<string, decimal>(value, StringComparer.OrdinalIgnoreCase);
            }
        }

        public ExchangeRateDay(DateTime date, string baseCurrency, Dictionary<string, decimal> rates)
        {
            Date = date;
            BaseCurrency = baseCurrency;
            Rates = rates;
            Validate();
        }

        public void Validate()
        {
            if (!_rates.ContainsKey("USD") || _rates["USD"] != 1.0m)
                throw new InvalidOperationException("يجب توفر الدولار الأمريكي USD بسعر 1.0.");

            foreach (var kvp in _rates)
            {
                if (string.IsNullOrWhiteSpace(kvp.Key))
                    throw new InvalidOperationException("رمز العملة غير صالح.");
                if (kvp.Value <= 0m)
                    throw new InvalidOperationException($"سعر العملة {kvp.Key} يجب أن يكون موجباً.");
            }
        }

        public decimal GetRate(string currencyCode)
        {
            if (string.IsNullOrWhiteSpace(currencyCode) || !_rates.ContainsKey(currencyCode))
                throw new KeyNotFoundException($"العملة {currencyCode} غير موجودة في تاريخ {Date:yyyy-MM-dd}.");
            return _rates[currencyCode];
        }
    }
}
