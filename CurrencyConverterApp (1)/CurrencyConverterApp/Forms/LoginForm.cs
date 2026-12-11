using System;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class LoginForm : BaseRtlForm
    {
        private readonly IAuthService _authService;
        private bool _loginSucceeded;

        public LoginForm()
        {
            InitializeComponent();
            _authService = new AuthService();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            if (_authService.Authenticate(username, password))
            {
                _loginSucceeded = true;
                txtPassword.Clear();
                Hide();

                using (var mainForm = new MainForm())
                {
                    DialogResult result = mainForm.ShowDialog();
                    if (result == DialogResult.Retry)
                    {
                        _loginSucceeded = false;
                        txtPassword.Clear();
                        Show();
                        txtPassword.Focus();
                    }
                    else
                    {
                        Application.Exit();
                    }
                }
            }
            else
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة.",
                    "فشل تسجيل الدخول",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!_loginSucceeded)
            {
                Application.Exit();
            }
        }
    }
}
