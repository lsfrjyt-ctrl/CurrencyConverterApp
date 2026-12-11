using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlCard;
        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlCard = new Panel();
            this.lblTitle = new Label();
            this.lblUsername = new Label();
            this.lblPassword = new Label();
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();

            this.pnlCard.BackColor = Color.White;
            this.pnlCard.BorderStyle = BorderStyle.FixedSingle;
            this.pnlCard.Location = new Point(70, 45);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new Size(420, 260);

            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(30, 45, 60);
            this.lblTitle.Location = new Point(20, 22);
            this.lblTitle.Size = new Size(380, 38);
            this.lblTitle.Text = "نظام تحويل العملات";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            this.lblUsername.Location = new Point(280, 82);
            this.lblUsername.Size = new Size(110, 26);
            this.lblUsername.Text = "اسم المستخدم";
            this.lblUsername.TextAlign = ContentAlignment.MiddleLeft;

            this.txtUsername.Location = new Point(35, 80);
            this.txtUsername.Size = new Size(230, 27);
            this.txtUsername.Text = "Admin";

            this.lblPassword.Location = new Point(280, 128);
            this.lblPassword.Size = new Size(110, 26);
            this.lblPassword.Text = "كلمة المرور";
            this.lblPassword.TextAlign = ContentAlignment.MiddleLeft;

            this.txtPassword.Location = new Point(35, 126);
            this.txtPassword.Size = new Size(230, 27);
            this.txtPassword.UseSystemPasswordChar = true;

            this.btnLogin.BackColor = Color.FromArgb(30, 100, 135);
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.Location = new Point(35, 185);
            this.btnLogin.Size = new Size(355, 40);
            this.btnLogin.Text = "تسجيل الدخول";
            this.btnLogin.Cursor = Cursors.Hand;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);

            this.pnlCard.Controls.Add(this.lblTitle);
            this.pnlCard.Controls.Add(this.lblUsername);
            this.pnlCard.Controls.Add(this.txtUsername);
            this.pnlCard.Controls.Add(this.lblPassword);
            this.pnlCard.Controls.Add(this.txtPassword);
            this.pnlCard.Controls.Add(this.btnLogin);

            this.AcceptButton = this.btnLogin;
            this.ClientSize = new Size(560, 350);
            this.Controls.Add(this.pnlCard);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Currency Converter Application";
            this.FormClosed += new FormClosedEventHandler(this.LoginForm_FormClosed);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
