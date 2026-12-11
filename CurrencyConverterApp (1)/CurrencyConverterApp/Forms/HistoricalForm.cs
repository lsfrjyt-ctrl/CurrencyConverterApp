using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class HistoricalForm : BaseRtlForm
    {
        private readonly IRateRepository _rateRepository;

        public HistoricalForm(IRateRepository rateRepository)
        {
            InitializeComponent();
            _rateRepository = rateRepository;
            InitializeDefaults();
        }

        private void InitializeDefaults()
        {
            IReadOnlyList<DateTime> dates = _rateRepository.GetAvailableDates();
            if (dates.Count > 0)
            {
                dtpFrom.Value = dates[0];
                dtpTo.Value = dates[dates.Count - 1];
            }

            ExchangeRateDay latest = _rateRepository.GetLatest();
            cmbCurrency.Items.Clear();
            if (latest != null)
            {
                foreach (string code in latest.Rates.Keys)
                {
                    if (!string.Equals(code, "USD", StringComparison.OrdinalIgnoreCase))
                        cmbCurrency.Items.Add(code);
                }
            }

            if (cmbCurrency.Items.Contains("ILS")) cmbCurrency.SelectedItem = "ILS";
            else if (cmbCurrency.Items.Count > 0) cmbCurrency.SelectedIndex = 0;

            RenderChart(showEmptyWarning: false);
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            RenderChart(showEmptyWarning: true);
        }

        private void RenderChart(bool showEmptyWarning)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل أو مساوياً لتاريخ النهاية.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCurrency.SelectedItem == null)
            {
                if (showEmptyWarning)
                    MessageBox.Show("لا توجد عملات متاحة للتحليل.", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string currency = cmbCurrency.SelectedItem.ToString();
            IReadOnlyList<HistoricalPoint> points = _rateRepository.GetHistoricalSeries(
                currency, dtpFrom.Value.Date, dtpTo.Value.Date);

            chartHistory.Series.Clear();
            if (points.Count == 0)
            {
                lblStats.Text = "عدد الأيام: 0 | لا توجد بيانات في الفترة المحددة.";
                if (showEmptyWarning)
                {
                    MessageBox.Show("لا توجد بيانات أسعار متاحة ضمن الفترة الزمنية المحددة.", "لا توجد بيانات",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            var series = new Series(currency)
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 3,
                Color = Color.FromArgb(30, 100, 135),
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                MarkerColor = Color.FromArgb(24, 58, 74)
            };

            foreach (HistoricalPoint pt in points)
            {
                series.Points.AddXY(pt.Date.ToString("MM-dd"), (double)pt.Rate);
            }

            chartHistory.Series.Add(series);

            var statsService = _rateRepository as RateArchiveService;
            if (statsService != null)
            {
                HistoricalStats stats = statsService.CalculateStats(points);
                lblStats.Text =
                    $"عدد الأيام: {stats.DaysCount}  |  أدنى: {stats.MinRate:0.0000}  |  أعلى: {stats.MaxRate:0.0000}  |  المتوسط: {stats.AverageRate:0.0000}";
            }
        }
    }
}
