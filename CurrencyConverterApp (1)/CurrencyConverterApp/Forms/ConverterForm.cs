using System;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Forms
{
    public partial class ConverterForm : BaseRtlForm
    {
        private readonly IRateRepository _rateRepository;
        private readonly ICurrencyConverter _converterService;
        private readonly IFavoritesManager _favoritesService;
        private ExchangeRateDay _latestDay;
        private bool _isInitializing;

        public ConverterForm(IRateRepository rateRepository, ICurrencyConverter converterService, IFavoritesManager favoritesService)
        {
            InitializeComponent();
            _rateRepository = rateRepository;
            _converterService = converterService;
            _favoritesService = favoritesService;

            LoadLatestCurrencies();
        }

        private void LoadLatestCurrencies()
        {
            _isInitializing = true;
            _latestDay = _rateRepository.GetLatest();

            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            if (_latestDay == null)
            {
                lblLatestDate.Text = "لا توجد ملفات أسعار متاحة.";
                _isInitializing = false;
                return;
            }

            lblLatestDate.Text = $"أحدث تاريخ للأسعار: {_latestDay.Date:yyyy-MM-dd}";
            foreach (string code in _latestDay.Rates.Keys)
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            if (cmbFrom.Items.Contains("USD")) cmbFrom.SelectedItem = "USD";
            else if (cmbFrom.Items.Count > 0) cmbFrom.SelectedIndex = 0;

            if (cmbTo.Items.Contains("ILS")) cmbTo.SelectedItem = "ILS";
            else if (cmbTo.Items.Count > 1) cmbTo.SelectedIndex = 1;

            _isInitializing = false;
            PerformConversion(showMessageOnInvalid: false);
        }

        public void SelectPair(string fromCurrency, string toCurrency)
        {
            _isInitializing = true;
            if (cmbFrom.Items.Contains(fromCurrency)) cmbFrom.SelectedItem = fromCurrency;
            if (cmbTo.Items.Contains(toCurrency)) cmbTo.SelectedItem = toCurrency;
            _isInitializing = false;
            PerformConversion(showMessageOnInvalid: false);
        }

        private void PerformConversion(bool showMessageOnInvalid)
        {
            if (_isInitializing || _latestDay == null) return;
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            if (!decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal amount) || amount < 0m)
            {
                txtResult.Text = string.Empty;
                lblUnitRate.Text = string.Empty;
                if (showMessageOnInvalid)
                {
                    MessageBox.Show("يرجى إدخال مبلغ رقمي صحيح غير سالب.", "تحقق من المدخلات",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            decimal result = _converterService.Convert(amount, from, to, _latestDay);
            decimal unitRate = _converterService.GetUnitRate(from, to, _latestDay);

            txtResult.Text = $"{result:0.0000} {to}";
            lblUnitRate.Text = $"1 {from} = {unitRate:0.000000} {to}";
        }

        private void InputChanged(object sender, EventArgs e) => PerformConversion(showMessageOnInvalid: false);

        private void btnConvert_Click(object sender, EventArgs e) => PerformConversion(showMessageOnInvalid: true);

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;
            _isInitializing = true;
            object temp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = temp;
            _isInitializing = false;
            PerformConversion(showMessageOnInvalid: false);
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            bool added = _favoritesService.AddPair(from, to);
            if (added)
            {
                MessageBox.Show($"تمت إضافة الزوج ({from} ← {to}) إلى المفضلة.", "المفضلة",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"الزوج ({from} ← {to}) موجود مسبقاً في المفضلة.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
