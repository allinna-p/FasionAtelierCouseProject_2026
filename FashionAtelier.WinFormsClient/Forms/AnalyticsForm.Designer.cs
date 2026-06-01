namespace FashionAtelier.WinFormsClient.Forms
{
    partial class AnalyticsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dateTimePickerFrom = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.btnLoadAnalytics = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.lblDateFrom = new System.Windows.Forms.Label();
            this.lblDateTo = new System.Windows.Forms.Label();

            this.lblOrdersCount = new System.Windows.Forms.Label();
            this.lblOrdersCountValue = new System.Windows.Forms.Label();
            this.lblRevenue = new System.Windows.Forms.Label();
            this.lblRevenueValue = new System.Windows.Forms.Label();
            this.lblTopTailor = new System.Windows.Forms.Label();
            this.lblTopTailorValue = new System.Windows.Forms.Label();
            this.lblTopModel = new System.Windows.Forms.Label();
            this.lblTopModelValue = new System.Windows.Forms.Label();
            this.lblTopFabric = new System.Windows.Forms.Label();
            this.lblTopFabricValue = new System.Windows.Forms.Label();
            this.lblTopManufacturer = new System.Windows.Forms.Label();
            this.lblTopManufacturerValue = new System.Windows.Forms.Label();

            this.dataGridViewAnalytics = new System.Windows.Forms.DataGridView();

            this.chartClients = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartTailors = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartModels = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartFabrics = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartManufacturers = new System.Windows.Forms.DataVisualization.Charting.Chart();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAnalytics)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartClients)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTailors)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartModels)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartFabrics)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartManufacturers)).BeginInit();

            this.SuspendLayout();

            // date labels
            this.lblDateFrom.AutoSize = true;
            this.lblDateFrom.Location = new System.Drawing.Point(25, 25);
            this.lblDateFrom.Text = "Період з:";

            this.dateTimePickerFrom.Location = new System.Drawing.Point(100, 22);
            this.dateTimePickerFrom.Size = new System.Drawing.Size(200, 22);

            this.lblDateTo.AutoSize = true;
            this.lblDateTo.Location = new System.Drawing.Point(325, 25);
            this.lblDateTo.Text = "по:";

            this.dateTimePickerTo.Location = new System.Drawing.Point(360, 22);
            this.dateTimePickerTo.Size = new System.Drawing.Size(200, 22);

            this.btnLoadAnalytics.Location = new System.Drawing.Point(590, 17);
            this.btnLoadAnalytics.Size = new System.Drawing.Size(170, 35);
            this.btnLoadAnalytics.Text = "Сформувати";
            this.btnLoadAnalytics.Click += new System.EventHandler(this.btnLoadAnalytics_Click);

            this.btnClose.Location = new System.Drawing.Point(780, 17);
            this.btnClose.Size = new System.Drawing.Size(120, 35);
            this.btnClose.Text = "Закрити";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // summary labels
            this.lblOrdersCount.AutoSize = true;
            this.lblOrdersCount.Location = new System.Drawing.Point(25, 75);
            this.lblOrdersCount.Text = "Кількість замовлень:";

            this.lblOrdersCountValue.AutoSize = true;
            this.lblOrdersCountValue.Location = new System.Drawing.Point(230, 75);
            this.lblOrdersCountValue.Text = "0";

            this.lblRevenue.AutoSize = true;
            this.lblRevenue.Location = new System.Drawing.Point(25, 105);
            this.lblRevenue.Text = "Виручка:";

            this.lblRevenueValue.AutoSize = true;
            this.lblRevenueValue.Location = new System.Drawing.Point(230, 105);
            this.lblRevenueValue.Text = "0";

            this.lblTopTailor.AutoSize = true;
            this.lblTopTailor.Location = new System.Drawing.Point(25, 135);
            this.lblTopTailor.Text = "Найбільш завантажений закрійник:";

            this.lblTopTailorValue.AutoSize = true;
            this.lblTopTailorValue.Location = new System.Drawing.Point(350, 135);
            this.lblTopTailorValue.Text = "-";

            this.lblTopModel.AutoSize = true;
            this.lblTopModel.Location = new System.Drawing.Point(25, 165);
            this.lblTopModel.Text = "Найпопулярніша модель:";

            this.lblTopModelValue.AutoSize = true;
            this.lblTopModelValue.Location = new System.Drawing.Point(350, 165);
            this.lblTopModelValue.Text = "-";

            this.lblTopFabric.AutoSize = true;
            this.lblTopFabric.Location = new System.Drawing.Point(25, 195);
            this.lblTopFabric.Text = "Найпопулярніша тканина:";

            this.lblTopFabricValue.AutoSize = true;
            this.lblTopFabricValue.Location = new System.Drawing.Point(350, 195);
            this.lblTopFabricValue.Text = "-";

            this.lblTopManufacturer.AutoSize = true;
            this.lblTopManufacturer.Location = new System.Drawing.Point(25, 225);
            this.lblTopManufacturer.Text = "Топ виробник:";

            this.lblTopManufacturerValue.AutoSize = true;
            this.lblTopManufacturerValue.Location = new System.Drawing.Point(350, 225);
            this.lblTopManufacturerValue.Text = "-";

            // table
            this.dataGridViewAnalytics.Location = new System.Drawing.Point(25, 270);
            this.dataGridViewAnalytics.Size = new System.Drawing.Size(500, 250);
            this.dataGridViewAnalytics.ReadOnly = true;
            this.dataGridViewAnalytics.AllowUserToAddRows = false;
            this.dataGridViewAnalytics.AllowUserToDeleteRows = false;

            // charts
            this.chartClients.Location = new System.Drawing.Point(550, 75);
            this.chartClients.Size = new System.Drawing.Size(360, 220);

            this.chartTailors.Location = new System.Drawing.Point(930, 75);
            this.chartTailors.Size = new System.Drawing.Size(360, 220);

            this.chartModels.Location = new System.Drawing.Point(550, 320);
            this.chartModels.Size = new System.Drawing.Size(360, 220);

            this.chartFabrics.Location = new System.Drawing.Point(930, 320);
            this.chartFabrics.Size = new System.Drawing.Size(360, 220);

            this.chartManufacturers.Location = new System.Drawing.Point(25, 540);
            this.chartManufacturers.Size = new System.Drawing.Size(1265, 260);

            // form
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1320, 830);
            this.Controls.Add(this.lblDateFrom);
            this.Controls.Add(this.dateTimePickerFrom);
            this.Controls.Add(this.lblDateTo);
            this.Controls.Add(this.dateTimePickerTo);
            this.Controls.Add(this.btnLoadAnalytics);
            this.Controls.Add(this.btnClose);

            this.Controls.Add(this.lblOrdersCount);
            this.Controls.Add(this.lblOrdersCountValue);
            this.Controls.Add(this.lblRevenue);
            this.Controls.Add(this.lblRevenueValue);
            this.Controls.Add(this.lblTopTailor);
            this.Controls.Add(this.lblTopTailorValue);
            this.Controls.Add(this.lblTopModel);
            this.Controls.Add(this.lblTopModelValue);
            this.Controls.Add(this.lblTopFabric);
            this.Controls.Add(this.lblTopFabricValue);
            this.Controls.Add(this.lblTopManufacturer);
            this.Controls.Add(this.lblTopManufacturerValue);

            this.Controls.Add(this.dataGridViewAnalytics);
            this.Controls.Add(this.chartClients);
            this.Controls.Add(this.chartTailors);
            this.Controls.Add(this.chartModels);
            this.Controls.Add(this.chartFabrics);
            this.Controls.Add(this.chartManufacturers);

            this.Name = "AnalyticsForm";
            this.Text = "Аналітика роботи ательє";
            this.Load += new System.EventHandler(this.AnalyticsForm_Load);

            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewAnalytics)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartClients)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTailors)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartModels)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartFabrics)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartManufacturers)).EndInit();

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DateTimePicker dateTimePickerFrom;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.Button btnLoadAnalytics;
        private System.Windows.Forms.Button btnClose;

        private System.Windows.Forms.Label lblDateFrom;
        private System.Windows.Forms.Label lblDateTo;

        private System.Windows.Forms.Label lblOrdersCount;
        private System.Windows.Forms.Label lblOrdersCountValue;
        private System.Windows.Forms.Label lblRevenue;
        private System.Windows.Forms.Label lblRevenueValue;
        private System.Windows.Forms.Label lblTopTailor;
        private System.Windows.Forms.Label lblTopTailorValue;
        private System.Windows.Forms.Label lblTopModel;
        private System.Windows.Forms.Label lblTopModelValue;
        private System.Windows.Forms.Label lblTopFabric;
        private System.Windows.Forms.Label lblTopFabricValue;
        private System.Windows.Forms.Label lblTopManufacturer;
        private System.Windows.Forms.Label lblTopManufacturerValue;

        private System.Windows.Forms.DataGridView dataGridViewAnalytics;

        private System.Windows.Forms.DataVisualization.Charting.Chart chartClients;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTailors;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartModels;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFabrics;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartManufacturers;
    }
}