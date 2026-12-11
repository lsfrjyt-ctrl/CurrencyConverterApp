using System;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    public class CurrencyConverterService : ICurrencyConverter
    {
        public decimal Convert(decimal amount, string fromCurrency, string toCurrency, ExchangeRateDay rateDay)
        {
            if (amount < 0m)
                throw new ArgumentOutOfRangeException(nameof(amount), "المبلغ يجب أن يكون قيمة غير سالبة.");
            if (rateDay == null)
                throw new ArgumentNullException(nameof(rateDay), "لا توجد بيانات أسعار متاحة.");

            decimal rateFrom = rateDay.GetRate(fromCurrency);
            decimal rateTo = rateDay.GetRate(toCurrency);

            return amount * (rateTo / rateFrom);
        }

        public decimal GetUnitRate(string fromCurrency, string toCurrency, ExchangeRateDay rateDay)
        {
            return Convert(1m, fromCurrency, toCurrency, rateDay);
        }
    }
}
