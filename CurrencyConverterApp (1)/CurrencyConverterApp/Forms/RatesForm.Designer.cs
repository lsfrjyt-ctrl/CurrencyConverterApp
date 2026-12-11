using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class RatesForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblHeader;
        private Label lblDate;
        private ComboBox cmbDates;
        private Button btnImportJson;
        private DataGridView dgvRates;
        private Label lblStatusCount;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new Label();
            this.lblDate = new Label();
            this.cmbDates = new ComboBox();
            this.btnImportJson = new Button();
            this.dgvRates = new DataGridView();
            this.lblStatusCount = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.SuspendLayout();

            this.lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblHeader.Location = new Point(30, 20);
            this.lblHeader.Size = new Size(680, 36);
            this.lblHeader.Text = "أسعار العملات اليومية";

            this.lblDate.Location = new Point(30, 72);
            this.lblDate.Size = new Size(60, 28);
            this.lblDate.Text = "التاريخ";
            this.lblDate.TextAlign = ContentAlignment.MiddleLeft;

            this.cmbDates.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbDates.Location = new Point(100, 70);
            this.cmbDates.Size = new Size(180, 28);
            this.cmbDates.SelectedIndexChanged += cmbDates_SelectedIndexChanged;

            this.btnImportJson.BackColor = PrimaryButtonColor;
            this.btnImportJson.FlatStyle = FlatStyle.Flat;
            this.btnImportJson.FlatAppearance.BorderSize = 0;
            this.btnImportJson.ForeColor = Color.White;
            this.btnImportJson.Location = new Point(540, 68);
            this.btnImportJson.Size = new Size(170, 34);
            this.btnImportJson.Text = "استيراد JSON";
            this.btnImportJson.Cursor = Cursors.Hand;
            this.btnImportJson.Click += btnImportJson_Click;

            this.dgvRates.AllowUserToAddRows = false;
            this.dgvRates.AllowUserToDeleteRows = false;
            this.dgvRates.AutoGenerateColumns = false;
            this.dgvRates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.BackgroundColor = Color.White;
            this.dgvRates.ColumnHeadersHeight = 36;
            this.dgvRates.Location = new Point(30, 120);
            this.dgvRates.ReadOnly = true;
            this.dgvRates.RowHeadersVisible = false;
            this.dgvRates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvRates.Size = new Size(680, 320);

            var colCode = new DataGridViewTextBoxColumn { HeaderText = "الرمز", DataPropertyName = "Code" };
            var colName = new DataGridViewTextBoxColumn { HeaderText = "العملة", DataPropertyName = "CurrencyName" };
            var colRate = new DataGridViewTextBoxColumn
            {
                HeaderText = "لكل دولار",
                DataPropertyName = "RatePerUsd",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N4" }
            };
            this.dgvRates.Columns.AddRange(new DataGridViewColumn[] { colCode, colName, colRate });

            this.lblStatusCount.Location = new Point(30, 455);
            this.lblStatusCount.Size = new Size(680, 28);
            this.lblStatusCount.Text = "عدد العملات: 0";

            this.ClientSize = new Size(740, 500);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.cmbDates);
            this.Controls.Add(this.btnImportJson);
            this.Controls.Add(this.dgvRates);
            this.Controls.Add(this.lblStatusCount);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
