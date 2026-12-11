using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    /// <summary>
    /// نافذة أساسية تطبق الوراثة (Inheritance) لتوحيد التنسيق العربي (RTL) والخطوط.
    /// </summary>
    public class BaseRtlForm : Form
    {
        protected static readonly Color SidebarDarkColor = Color.FromArgb(24, 58, 74);
        protected static readonly Color SidebarActiveColor = Color.FromArgb(40, 108, 138);
        protected static readonly Color PrimaryButtonColor = Color.FromArgb(30, 100, 135);
        protected static readonly Color ContentBgColor = Color.FromArgb(245, 247, 250);

        public BaseRtlForm()
        {
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            BackColor = ContentBgColor;
        }
    }
}
