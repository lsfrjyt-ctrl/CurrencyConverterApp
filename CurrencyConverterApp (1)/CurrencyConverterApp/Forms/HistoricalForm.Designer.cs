using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverterApp.Forms
{
    partial class HistoricalForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblHeader;
        private Label lblFromDate;
        private DateTimePicker dtpFrom;
        private Label lblToDate;
        private DateTimePicker dtpTo;
        private Label lblCurrency;
        private ComboBox cmbCurrency;
        private Button btnShowChart;
        private Chart chartHistory;
        private Label lblStats;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new Label();
            this.lblFromDate = new Label();
            this.dtpFrom = new DateTimePicker();
            this.lblToDate = new Label();
            this.dtpTo = new DateTimePicker();
            this.lblCurrency = new Label();
            this.cmbCurrency = new ComboBox();
            this.btnShowChart = new Button();
            this.chartHistory = new Chart();
            this.lblStats = new Label();

            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).BeginInit();
            this.SuspendLayout();

            this.lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblHeader.Location = new Point(30, 18);
            this.lblHeader.Size = new Size(680, 34);
            this.lblHeader.Text = "التحليل التاريخي مقابل الدولار";

            this.lblFromDate.Location = new Point(30, 66);
            this.lblFromDate.Size = new Size(65, 26);
            this.lblFromDate.Text = "من تاريخ";

            this.dtpFrom.Format = DateTimePickerFormat.Custom;
            this.dtpFrom.CustomFormat = "yyyy-MM-dd";
            this.dtpFrom.Location = new Point(100, 64);
            this.dtpFrom.Size = new Size(135, 27);

            this.lblToDate.Location = new Point(250, 66);
            this.lblToDate.Size = new Size(65, 26);
            this.lblToDate.Text = "إلى تاريخ";

            this.dtpTo.Format = DateTimePickerFormat.Custom;
            this.dtpTo.CustomFormat = "yyyy-MM-dd";
            this.dtpTo.Location = new Point(320, 64);
            this.dtpTo.Size = new Size(135, 27);

            this.lblCurrency.Location = new Point(470, 66);
            this.lblCurrency.Size = new Size(55, 26);
            this.lblCurrency.Text = "العملة";

            this.cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCurrency.Location = new Point(530, 64);
            this.cmbCurrency.Size = new Size(100, 28);

            this.btnShowChart.BackColor = PrimaryButtonColor;
            this.btnShowChart.FlatStyle = FlatStyle.Flat;
            this.btnShowChart.FlatAppearance.BorderSize = 0;
            this.btnShowChart.ForeColor = Color.White;
            this.btnShowChart.Location = new Point(30, 105);
            this.btnShowChart.Size = new Size(150, 34);
            this.btnShowChart.Text = "عرض الرسم";
            this.btnShowChart.Cursor = Cursors.Hand;
            this.btnShowChart.Click += btnShowChart_Click;

            var chartArea = new ChartArea("MainArea");
            chartArea.AxisX.Title = "التاريخ";
            chartArea.AxisY.Title = "السعر لكل دولار";
            chartArea.AxisY.IsStartedFromZero = false;
            this.chartHistory.ChartAreas.Add(chartArea);
            this.chartHistory.BackColor = Color.White;
            this.chartHistory.Location = new Point(30, 152);
            this.chartHistory.Size = new Size(680, 285);

            this.lblStats.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            this.lblStats.ForeColor = Color.FromArgb(24, 58, 74);
            this.lblStats.Location = new Point(30, 452);
            this.lblStats.Size = new Size(680, 28);
            this.lblStats.Text = "عدد الأيام: 0";

            this.ClientSize = new Size(740, 500);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblFromDate);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblToDate);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.lblCurrency);
            this.Controls.Add(this.cmbCurrency);
            this.Controls.Add(this.btnShowChart);
            this.Controls.Add(this.chartHistory);
            this.Controls.Add(this.lblStats);
            ((System.ComponentModel.ISupportInitialize)(this.chartHistory)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
