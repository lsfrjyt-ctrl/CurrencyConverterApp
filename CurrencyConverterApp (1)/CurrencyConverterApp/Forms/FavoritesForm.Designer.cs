using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    partial class FavoritesForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblHeader;
        private Button btnUsePair;
        private Button btnDeleteSelected;
        private DataGridView dgvFavorites;
        private Label lblHint;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new Label();
            this.btnUsePair = new Button();
            this.btnDeleteSelected = new Button();
            this.dgvFavorites = new DataGridView();
            this.lblHint = new Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
            this.SuspendLayout();

            this.lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblHeader.Location = new Point(30, 20);
            this.lblHeader.Size = new Size(680, 36);
            this.lblHeader.Text = "التحويلات المفضلة";

            this.btnUsePair.BackColor = PrimaryButtonColor;
            this.btnUsePair.FlatStyle = FlatStyle.Flat;
            this.btnUsePair.FlatAppearance.BorderSize = 0;
            this.btnUsePair.ForeColor = Color.White;
            this.btnUsePair.Location = new Point(30, 68);
            this.btnUsePair.Size = new Size(160, 34);
            this.btnUsePair.Text = "استخدام الزوج";
            this.btnUsePair.Cursor = Cursors.Hand;
            this.btnUsePair.Click += btnUsePair_Click;

            this.btnDeleteSelected.BackColor = Color.FromArgb(170, 65, 65);
            this.btnDeleteSelected.FlatStyle = FlatStyle.Flat;
            this.btnDeleteSelected.FlatAppearance.BorderSize = 0;
            this.btnDeleteSelected.ForeColor = Color.White;
            this.btnDeleteSelected.Location = new Point(205, 68);
            this.btnDeleteSelected.Size = new Size(160, 34);
            this.btnDeleteSelected.Text = "حذف المحدد";
            this.btnDeleteSelected.Cursor = Cursors.Hand;
            this.btnDeleteSelected.Click += btnDeleteSelected_Click;

            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.AllowUserToDeleteRows = false;
            this.dgvFavorites.AutoGenerateColumns = false;
            this.dgvFavorites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavorites.BackgroundColor = Color.White;
            this.dgvFavorites.ColumnHeadersHeight = 36;
            this.dgvFavorites.Location = new Point(30, 118);
            this.dgvFavorites.ReadOnly = true;
            this.dgvFavorites.RowHeadersVisible = false;
            this.dgvFavorites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvFavorites.MultiSelect = false;
            this.dgvFavorites.Size = new Size(680, 300);
            this.dgvFavorites.CellDoubleClick += dgvFavorites_CellDoubleClick;

            var colFrom = new DataGridViewTextBoxColumn { HeaderText = "من عملة", DataPropertyName = "FromCurrency" };
            var colTo = new DataGridViewTextBoxColumn { HeaderText = "إلى عملة", DataPropertyName = "ToCurrency" };
            this.dgvFavorites.Columns.AddRange(new DataGridViewColumn[] { colFrom, colTo });

            this.lblHint.ForeColor = Color.FromArgb(90, 100, 115);
            this.lblHint.Location = new Point(30, 432);
            this.lblHint.Size = new Size(680, 26);
            this.lblHint.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";

            this.ClientSize = new Size(740, 500);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.btnUsePair);
            this.Controls.Add(this.btnDeleteSelected);
            this.Controls.Add(this.dgvFavorites);
            this.Controls.Add(this.lblHint);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
