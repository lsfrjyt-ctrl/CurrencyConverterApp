using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    /// <summary>
    /// يدير أرشيف الأسعار الزمني باستخدام SortedList<DateTime, ExchangeRateDay>.
    /// </summary>
    public class RateArchiveService : IRateRepository
    {
        private readonly SortedList<DateTime, ExchangeRateDay> _archive;
        private readonly RateDataLoader _loader;

        public RateArchiveService(RateDataLoader loader)
        {
            _loader = loader ?? throw new ArgumentNullException(nameof(loader));
            _archive = new SortedList<DateTime, ExchangeRateDay>();
        }

        public void LoadDirectory(string directoryPath)
        {
            if (string.IsNullOrWhiteSpace(directoryPath) || !Directory.Exists(directoryPath))
                return;

            string[] files = Directory.GetFiles(directoryPath, "*.json");
            ImportFiles(files);
        }

        public int ImportFiles(IEnumerable<string> filePaths)
        {
            int loadedCount = 0;
            if (filePaths == null) return 0;

            foreach (string path in filePaths)
            {
                ExchangeRateDay day = _loader.LoadFromFile(path);
                _archive[day.Date] = day;
                loadedCount++;
            }

            return loadedCount;
        }

        public IReadOnlyList<DateTime> GetAvailableDates()
        {
            return _archive.Keys.ToList();
        }

        public ExchangeRateDay GetByDate(DateTime date)
        {
            if (_archive.TryGetValue(date.Date, out ExchangeRateDay day))
                return day;
            return null;
        }

        public ExchangeRateDay GetLatest()
        {
            if (_archive.Count == 0)
                return null;
            return _archive.Values[_archive.Count - 1];
        }

        public IReadOnlyList<HistoricalPoint> GetHistoricalSeries(string currencyCode, DateTime fromDate, DateTime toDate)
        {
            var points = new List<HistoricalPoint>();
            DateTime start = fromDate.Date;
            DateTime end = toDate.Date;

            foreach (var kvp in _archive)
            {
                if (kvp.Key >= start && kvp.Key <= end && kvp.Value.Rates.ContainsKey(currencyCode))
                {
                    points.Add(new HistoricalPoint
                    {
                        Date = kvp.Key,
                        Rate = kvp.Value.Rates[currencyCode]
                    });
                }
            }

            return points;
        }

        public HistoricalStats CalculateStats(IReadOnlyList<HistoricalPoint> points)
        {
            if (points == null || points.Count == 0)
                return new HistoricalStats();

            return new HistoricalStats
            {
                DaysCount = points.Count,
                MinRate = points.Min(p => p.Rate),
                MaxRate = points.Max(p => p.Rate),
                AverageRate = points.Average(p => p.Rate)
            };
        }
    }
}
