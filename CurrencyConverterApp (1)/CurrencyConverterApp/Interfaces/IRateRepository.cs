using System;
using System.Collections.Generic;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Interfaces
{
    public interface IRateRepository
    {
        void LoadDirectory(string directoryPath);
        int ImportFiles(IEnumerable<string> filePaths);
        IReadOnlyList<DateTime> GetAvailableDates();
        ExchangeRateDay GetByDate(DateTime date);
        ExchangeRateDay GetLatest();
        IReadOnlyList<HistoricalPoint> GetHistoricalSeries(string currencyCode, DateTime fromDate, DateTime toDate);
    }
}
