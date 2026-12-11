using System;
using System.IO;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class MainForm : BaseRtlForm
    {
        private readonly IRateRepository _rateRepository;
        private readonly ICurrencyConverter _converterService;
        private readonly IFavoritesManager _favoritesService;
        private bool _sidebarExpanded = true;
        private Form _activeChildForm;

        public MainForm()
        {
            InitializeComponent();

            _rateRepository = new RateArchiveService(new JsonRateLoader());
            _converterService = new CurrencyConverterService();
            _favoritesService = new FavoritesService();

            LoadBundledRates();
            OpenChildForm(new HomeForm(), btnHome);
        }

        private void LoadBundledRates()
        {
            try
            {
                string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
                _rateRepository.LoadDirectory(dataFolder);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"حدث خطأ أثناء تحميل ملفات الأسعار المرفقة: {ex.Message}",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void HighlightActiveButton(Button activeButton)
        {
            Button[] navButtons = { btnHome, btnRates, btnConverter, btnFavorites, btnHistorical };
            foreach (Button btn in navButtons)
            {
                btn.BackColor = (btn == activeButton) ? SidebarActiveColor : SidebarDarkColor;
            }
        }

        private void OpenChildForm(Form childForm, Button navButton)
        {
            if (_activeChildForm != null)
            {
                _activeChildForm.Close();
                _activeChildForm.Dispose();
            }

            _activeChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            childForm.Show();

            HighlightActiveButton(navButton);
        }

        public void OpenConverterWithPair(string fromCurrency, string toCurrency)
        {
            var converterForm = new ConverterForm(_rateRepository, _converterService, _favoritesService);
            OpenChildForm(converterForm, btnConverter);
            converterForm.SelectPair(fromCurrency, toCurrency);
        }

        private void btnToggleMenu_Click(object sender, EventArgs e)
        {
            _sidebarExpanded = !_sidebarExpanded;
            pnlSidebar.Width = _sidebarExpanded ? 200 : 60;

            btnToggleMenu.Text = _sidebarExpanded ? "☰  القائمة" : "☰";
            btnHome.Text = _sidebarExpanded ? "الرئيسية" : "🏠";
            btnRates.Text = _sidebarExpanded ? "أسعار العملات" : "💱";
            btnConverter.Text = _sidebarExpanded ? "تحويل العملات" : "⇄";
            btnFavorites.Text = _sidebarExpanded ? "المفضلة" : "★";
            btnHistorical.Text = _sidebarExpanded ? "التحليل التاريخي" : "📈";
            btnLogout.Text = _sidebarExpanded ? "تسجيل الخروج" : "⏻";
        }

        private void btnHome_Click(object sender, EventArgs e) => OpenChildForm(new HomeForm(), btnHome);

        private void btnRates_Click(object sender, EventArgs e) => OpenChildForm(new RatesForm(_rateRepository), btnRates);

        private void btnConverter_Click(object sender, EventArgs e) =>
            OpenChildForm(new ConverterForm(_rateRepository, _converterService, _favoritesService), btnConverter);

        private void btnFavorites_Click(object sender, EventArgs e) =>
            OpenChildForm(new FavoritesForm(_favoritesService, OpenConverterWithPair), btnFavorites);

        private void btnHistorical_Click(object sender, EventArgs e) =>
            OpenChildForm(new HistoricalForm(_rateRepository), btnHistorical);

        private void btnLogout_Click(object sender, EventArgs e)
        {
            _favoritesService.Clear();
            DialogResult = DialogResult.Retry;
            Close();
        }
    }
}
