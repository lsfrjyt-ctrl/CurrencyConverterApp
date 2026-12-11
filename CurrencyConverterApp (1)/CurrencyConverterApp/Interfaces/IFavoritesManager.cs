using System;
using System.Collections.Generic;

namespace CurrencyConverterApp.Interfaces
{
    public interface IFavoritesManager
    {
        bool AddPair(string fromCurrency, string toCurrency);
        bool RemovePair(string fromCurrency, string toCurrency);
        IReadOnlyList<Tuple<string, string>> GetAllPairs();
        void Clear();
    }
}
