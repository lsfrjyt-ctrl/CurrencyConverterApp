using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface ICurrencyConverter
    {
        decimal Convert(decimal amount, string fromCurrency, string toCurrency, ExchangeRateDay rateDay);
        decimal GetUnitRate(string fromCurrency, string toCurrency, ExchangeRateDay rateDay);
    }
}
