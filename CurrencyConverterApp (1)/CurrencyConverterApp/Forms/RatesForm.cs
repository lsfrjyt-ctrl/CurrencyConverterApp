using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class RatesForm : BaseRtlForm
    {
        private readonly IRateRepository _rateRepository;

        public RatesForm(IRateRepository rateRepository)
        {
            InitializeComponent();
            _rateRepository = rateRepository;
            RefreshDatesList();
        }

        private void RefreshDatesList()
        {
            cmbDates.Items.Clear();
            IReadOnlyList<DateTime> dates = _rateRepository.GetAvailableDates();

            foreach (DateTime dt in dates)
            {
                cmbDates.Items.Add(dt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            }

            if (cmbDates.Items.Count > 0)
            {
                cmbDates.SelectedIndex = cmbDates.Items.Count - 1;
            }
            else
            {
                dgvRates.DataSource = null;
                lblStatusCount.Text = "عدد العملات: 0 | لا توجد بيانات أسعار محملة.";
            }
        }

        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDates.SelectedItem == null) return;

            if (DateTime.TryParseExact(cmbDates.SelectedItem.ToString(), "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime selectedDate))
            {
                ExchangeRateDay day = _rateRepository.GetByDate(selectedDate);
                if (day == null)
                {
                    dgvRates.DataSource = null;
                    lblStatusCount.Text = "لا توجد أسعار متاحة لهذا التاريخ.";
                    return;
                }

                var rows = new List<CurrencyRateRow>();
                foreach (var kvp in day.Rates)
                {
                    rows.Add(new CurrencyRateRow
                    {
                        Code = kvp.Key,
                        CurrencyName = CurrencyNameHelper.GetArabicName(kvp.Key),
                        RatePerUsd = kvp.Value
                    });
                }

                dgvRates.DataSource = rows;
                lblStatusCount.Text = $"عدد العملات: {rows.Count} | تاريخ البيانات: {day.Date:yyyy-MM-dd}";
            }
        }

        private void btnImportJson_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Multiselect = true;
                ofd.Filter = "JSON Files (*.json)|*.json";
                ofd.Title = "استيراد ملفات أسعار العملات (JSON)";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        int count = _rateRepository.ImportFiles(ofd.FileNames);
                        RefreshDatesList();
                        MessageBox.Show($"تم استيراد {count} ملف/ملفات بنجاح.", "نجاح الاستيراد",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"فشل استيراد الملف:\n{ex.Message}", "خطأ في الملف",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
