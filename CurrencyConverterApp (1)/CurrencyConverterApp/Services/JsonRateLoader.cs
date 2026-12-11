using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Services
{
    /// <summary>
    /// يرث من RateDataLoader ويطبق تعدد الأشكال (Polymorphism) لقراءة ملفات JSON.
    /// </summary>
    public class JsonRateLoader : RateDataLoader
    {
        private class RawRateJsonDto
        {
            public string date { get; set; }
            public string @base { get; set; }
            public Dictionary<string, decimal> rates { get; set; }
        }

        public override string LoaderDescription => "قارئ ملفات JSON لأسعار الصرف اليومية";

        public override ExchangeRateDay LoadFromFile(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                throw new FileNotFoundException("ملف الأسعار غير موجود.", filePath);

            string jsonText = File.ReadAllText(filePath);
            if (string.IsNullOrWhiteSpace(jsonText))
                throw new InvalidDataException($"الملف {Path.GetFileName(filePath)} فارغ.");

            var serializer = new JavaScriptSerializer();
            RawRateJsonDto dto;
            try
            {
                dto = serializer.Deserialize<RawRateJsonDto>(jsonText);
            }
            catch (Exception ex)
            {
                throw new InvalidDataException($"صيغة JSON غير صالحة في الملف {Path.GetFileName(filePath)}: {ex.Message}");
            }

            if (dto == null)
                throw new InvalidDataException($"تعذر قراءة بيانات الملف {Path.GetFileName(filePath)}.");

            if (!DateTime.TryParseExact(dto.date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                throw new FormatException($"صيغة التاريخ غير صحيحة في الملف {Path.GetFileName(filePath)}. الصيغة المطلوبة yyyy-MM-dd.");

            return new ExchangeRateDay(parsedDate, dto.@base, dto.rates);
        }
    }
}
