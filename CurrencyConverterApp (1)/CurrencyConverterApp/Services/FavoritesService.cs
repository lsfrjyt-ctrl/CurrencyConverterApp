using System;
using System.Collections.Generic;
using System.Linq;
using CurrencyConverterApp.Interfaces;

namespace CurrencyConverterApp.Services
{
    /// <summary>
    /// يدير أزواج التحويل المفضلة مؤقتاً في الذاكرة فقط باستخدام List<Tuple<string, string>>.
    /// </summary>
    public class FavoritesService : IFavoritesManager
    {
        private readonly List<Tuple<string, string>> _favorites = new List<Tuple<string, string>>();

        public bool AddPair(string fromCurrency, string toCurrency)
        {
            if (string.IsNullOrWhiteSpace(fromCurrency) || string.IsNullOrWhiteSpace(toCurrency))
                return false;

            string from = fromCurrency.Trim().ToUpperInvariant();
            string to = toCurrency.Trim().ToUpperInvariant();

            bool exists = _favorites.Any(p =>
                string.Equals(p.Item1, from, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(p.Item2, to, StringComparison.OrdinalIgnoreCase));

            if (exists)
                return false;

            _favorites.Add(Tuple.Create(from, to));
            return true;
        }

        public bool RemovePair(string fromCurrency, string toCurrency)
        {
            int index = _favorites.FindIndex(p =>
                string.Equals(p.Item1, fromCurrency, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(p.Item2, toCurrency, StringComparison.OrdinalIgnoreCase));

            if (index < 0)
                return false;

            _favorites.RemoveAt(index);
            return true;
        }

        public IReadOnlyList<Tuple<string, string>> GetAllPairs()
        {
            return _favorites.AsReadOnly();
        }

        public void Clear()
        {
            _favorites.Clear();
        }
    }
}
