using System;
using System.Windows.Forms;
using CurrencyConverterApp.Forms;

namespace CurrencyConverterApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
