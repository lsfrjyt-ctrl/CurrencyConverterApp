using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    /// <summary>
    /// صنف مجرد (Abstract Class) يمثل آلية قراءة ملفات الأسعار (Abstraction).
    /// </summary>
    public abstract class RateDataLoader
    {
        public abstract ExchangeRateDay LoadFromFile(string filePath);

        public virtual string LoaderDescription => "قارئ بيانات أسعار الصرف";
    }
}
