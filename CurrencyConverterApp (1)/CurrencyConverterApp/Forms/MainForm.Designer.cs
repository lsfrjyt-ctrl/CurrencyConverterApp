using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Button btnToggleMenu;
        private Button btnHome;
        private Button btnRates;
        private Button btnConverter;
        private Button btnFavorites;
        private Button btnHistorical;
        private Button btnLogout;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private Button CreateNavButton(string text, int top)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(0, top),
                Size = new Size(200, 48),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = SidebarDarkColor,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                Dock = DockStyle.Top
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new Panel();
            this.pnlContent = new Panel();

            this.btnToggleMenu = CreateNavButton("☰  القائمة", 0);
            this.btnHome = CreateNavButton("الرئيسية", 48);
            this.btnRates = CreateNavButton("أسعار العملات", 96);
            this.btnConverter = CreateNavButton("تحويل العملات", 144);
            this.btnFavorites = CreateNavButton("المفضلة", 192);
            this.btnHistorical = CreateNavButton("التحليل التاريخي", 240);
            this.btnLogout = CreateNavButton("تسجيل الخروج", 288);

            this.btnToggleMenu.Click += btnToggleMenu_Click;
            this.btnHome.Click += btnHome_Click;
            this.btnRates.Click += btnRates_Click;
            this.btnConverter.Click += btnConverter_Click;
            this.btnFavorites.Click += btnFavorites_Click;
            this.btnHistorical.Click += btnHistorical_Click;
            this.btnLogout.Click += btnLogout_Click;

            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();

            this.pnlSidebar.BackColor = SidebarDarkColor;
            this.pnlSidebar.Dock = DockStyle.Left;
            this.pnlSidebar.Width = 200;

            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnHistorical);
            this.pnlSidebar.Controls.Add(this.btnFavorites);
            this.pnlSidebar.Controls.Add(this.btnConverter);
            this.pnlSidebar.Controls.Add(this.btnRates);
            this.pnlSidebar.Controls.Add(this.btnHome);
            this.pnlSidebar.Controls.Add(this.btnToggleMenu);

            this.pnlContent.BackColor = ContentBgColor;
            this.pnlContent.Dock = DockStyle.Fill;

            this.ClientSize = new Size(960, 560);
            this.MinimumSize = new Size(840, 500);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Currency Converter Application";

            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
