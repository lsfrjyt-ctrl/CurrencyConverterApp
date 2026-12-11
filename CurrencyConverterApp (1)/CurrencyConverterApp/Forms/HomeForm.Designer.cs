using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class HomeForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblWelcome;
        private Label lblSubtitle;
        private Label lblHint;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblWelcome = new Label();
            this.lblSubtitle = new Label();
            this.lblHint = new Label();
            this.SuspendLayout();

            this.lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(24, 58, 74);
            this.lblTitle.Location = new Point(40, 60);
            this.lblTitle.Size = new Size(640, 48);
            this.lblTitle.Text = "نظام تحويل العملات";
            this.lblTitle.TextAlign = ContentAlignment.MiddleLeft;

            this.lblWelcome.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            this.lblWelcome.ForeColor = Color.FromArgb(50, 70, 90);
            this.lblWelcome.Location = new Point(40, 125);
            this.lblWelcome.Size = new Size(640, 35);
            this.lblWelcome.Text = "مرحباً بك في نظام تحويل العملات";

            this.lblSubtitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);
            this.lblSubtitle.ForeColor = Color.FromArgb(80, 95, 110);
            this.lblSubtitle.Location = new Point(40, 170);
            this.lblSubtitle.Size = new Size(640, 32);
            this.lblSubtitle.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";

            this.lblHint.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
            this.lblHint.ForeColor = Color.FromArgb(40, 108, 138);
            this.lblHint.Location = new Point(40, 220);
            this.lblHint.Size = new Size(640, 32);
            this.lblHint.Text = "اختر إحدى الوظائف من القائمة الجانبية";

            this.ClientSize = new Size(740, 500);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblHint);
            this.ResumeLayout(false);
        }
    }
}
