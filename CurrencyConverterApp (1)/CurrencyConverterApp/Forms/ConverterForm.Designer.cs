using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class ConverterForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblHeader;
        private Label lblLatestDate;
        private Label lblFrom;
        private ComboBox cmbFrom;
        private Label lblAmount;
        private TextBox txtAmount;
        private Button btnSwap;
        private Label lblTo;
        private ComboBox cmbTo;
        private Label lblResult;
        private TextBox txtResult;
        private Button btnConvert;
        private Button btnAddFavorite;
        private Label lblUnitRate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new Label();
            this.lblLatestDate = new Label();
            this.lblFrom = new Label();
            this.cmbFrom = new ComboBox();
            this.lblAmount = new Label();
            this.txtAmount = new TextBox();
            this.btnSwap = new Button();
            this.lblTo = new Label();
            this.cmbTo = new ComboBox();
            this.lblResult = new Label();
            this.txtResult = new TextBox();
            this.btnConvert = new Button();
            this.btnAddFavorite = new Button();
            this.lblUnitRate = new Label();
            this.SuspendLayout();

            this.lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblHeader.Location = new Point(40, 25);
            this.lblHeader.Size = new Size(500, 36);
            this.lblHeader.Text = "تحويل العملات";

            this.lblLatestDate.ForeColor = Color.FromArgb(70, 85, 100);
            this.lblLatestDate.Location = new Point(40, 65);
            this.lblLatestDate.Size = new Size(500, 26);
            this.lblLatestDate.Text = "أحدث تاريخ للأسعار: -";

            this.lblFrom.Location = new Point(40, 110);
            this.lblFrom.Size = new Size(130, 28);
            this.lblFrom.Text = "من عملة";

            this.cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbFrom.Location = new Point(190, 108);
            this.cmbFrom.Size = new Size(300, 28);
            this.cmbFrom.SelectedIndexChanged += InputChanged;

            this.lblAmount.Location = new Point(40, 155);
            this.lblAmount.Size = new Size(130, 28);
            this.lblAmount.Text = "المبلغ";

            this.txtAmount.Location = new Point(190, 153);
            this.txtAmount.Size = new Size(300, 27);
            this.txtAmount.Text = "100";
            this.txtAmount.TextChanged += InputChanged;

            this.btnSwap.BackColor = PrimaryButtonColor;
            this.btnSwap.FlatStyle = FlatStyle.Flat;
            this.btnSwap.FlatAppearance.BorderSize = 0;
            this.btnSwap.ForeColor = Color.White;
            this.btnSwap.Location = new Point(190, 195);
            this.btnSwap.Size = new Size(300, 34);
            this.btnSwap.Text = "تبديل العملات";
            this.btnSwap.Cursor = Cursors.Hand;
            this.btnSwap.Click += btnSwap_Click;

            this.lblTo.Location = new Point(40, 248);
            this.lblTo.Size = new Size(130, 28);
            this.lblTo.Text = "إلى عملة";

            this.cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbTo.Location = new Point(190, 246);
            this.cmbTo.Size = new Size(300, 28);
            this.cmbTo.SelectedIndexChanged += InputChanged;

            this.lblResult.Location = new Point(40, 294);
            this.lblResult.Size = new Size(130, 28);
            this.lblResult.Text = "المبلغ بعد التحويل";

            this.txtResult.Location = new Point(190, 292);
            this.txtResult.ReadOnly = true;
            this.txtResult.BackColor = Color.White;
            this.txtResult.Size = new Size(300, 27);

            this.btnConvert.BackColor = PrimaryButtonColor;
            this.btnConvert.FlatStyle = FlatStyle.Flat;
            this.btnConvert.FlatAppearance.BorderSize = 0;
            this.btnConvert.ForeColor = Color.White;
            this.btnConvert.Location = new Point(350, 345);
            this.btnConvert.Size = new Size(140, 36);
            this.btnConvert.Text = "تحويل";
            this.btnConvert.Cursor = Cursors.Hand;
            this.btnConvert.Click += btnConvert_Click;

            this.btnAddFavorite.BackColor = Color.FromArgb(40, 108, 138);
            this.btnAddFavorite.FlatStyle = FlatStyle.Flat;
            this.btnAddFavorite.FlatAppearance.BorderSize = 0;
            this.btnAddFavorite.ForeColor = Color.White;
            this.btnAddFavorite.Location = new Point(190, 345);
            this.btnAddFavorite.Size = new Size(145, 36);
            this.btnAddFavorite.Text = "إضافة للمفضلة";
            this.btnAddFavorite.Cursor = Cursors.Hand;
            this.btnAddFavorite.Click += btnAddFavorite_Click;

            this.lblUnitRate.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblUnitRate.ForeColor = Color.FromArgb(24, 58, 74);
            this.lblUnitRate.Location = new Point(190, 400);
            this.lblUnitRate.Size = new Size(300, 28);
            this.lblUnitRate.Text = "";

            this.ClientSize = new Size(740, 500);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblLatestDate);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.cmbFrom);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.btnSwap);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.cmbTo);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.btnAddFavorite);
            this.Controls.Add(this.lblUnitRate);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
