namespace CurrencyConverterApp.Models
{
    public class HistoricalStats
    {
        public int DaysCount { get; set; }
        public decimal MinRate { get; set; }
        public decimal MaxRate { get; set; }
        public decimal AverageRate { get; set; }
    }
}
