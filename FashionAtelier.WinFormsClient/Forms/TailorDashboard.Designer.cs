namespace FashionAtelier.WinFormsClient.Forms
{
    partial class TailorDashboard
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.dataGridViewOrders = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnStartOrder = new System.Windows.Forms.Button();
            this.btnFittings = new System.Windows.Forms.Button();
            this.btnCompleteOrder = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(30, 25);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(250, 17);
            this.lblTitle.Text = "Кабінет закрійника — мої замовлення";

            this.dataGridViewOrders.AllowUserToAddRows = false;
            this.dataGridViewOrders.AllowUserToDeleteRows = false;
            this.dataGridViewOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewOrders.Location = new System.Drawing.Point(30, 60);
            this.dataGridViewOrders.Name = "dataGridViewOrders";
            this.dataGridViewOrders.ReadOnly = true;
            this.dataGridViewOrders.RowHeadersWidth = 51;
            this.dataGridViewOrders.RowTemplate.Height = 24;
            this.dataGridViewOrders.Size = new System.Drawing.Size(1120, 430);

            this.btnRefresh.Location = new System.Drawing.Point(150, 520);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(160, 40);
            this.btnRefresh.Text = "Оновити";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.btnStartOrder.Location = new System.Drawing.Point(330, 520);
            this.btnStartOrder.Name = "btnStartOrder";
            this.btnStartOrder.Size = new System.Drawing.Size(160, 40);
            this.btnStartOrder.Text = "Взяти в роботу";
            this.btnStartOrder.UseVisualStyleBackColor = true;
            this.btnStartOrder.Click += new System.EventHandler(this.btnStartOrder_Click);

            this.btnFittings.Location = new System.Drawing.Point(510, 520);
            this.btnFittings.Name = "btnFittings";
            this.btnFittings.Size = new System.Drawing.Size(160, 40);
            this.btnFittings.Text = "Примірки";
            this.btnFittings.UseVisualStyleBackColor = true;
            this.btnFittings.Click += new System.EventHandler(this.btnFittings_Click);

            this.btnCompleteOrder.Location = new System.Drawing.Point(690, 520);
            this.btnCompleteOrder.Name = "btnCompleteOrder";
            this.btnCompleteOrder.Size = new System.Drawing.Size(190, 40);
            this.btnCompleteOrder.Text = "Позначити виконаним";
            this.btnCompleteOrder.UseVisualStyleBackColor = true;
            this.btnCompleteOrder.Click += new System.EventHandler(this.btnCompleteOrder_Click);

            this.btnLogout.Location = new System.Drawing.Point(900, 520);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(160, 40);
            this.btnLogout.Text = "Вийти";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 600);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.dataGridViewOrders);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnStartOrder);
            this.Controls.Add(this.btnFittings);
            this.Controls.Add(this.btnCompleteOrder);
            this.Controls.Add(this.btnLogout);
            this.Name = "TailorDashboard";
            this.Text = "Кабінет закрійника";
            this.Load += new System.EventHandler(this.TailorDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewOrders)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dataGridViewOrders;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnStartOrder;
        private System.Windows.Forms.Button btnFittings;
        private System.Windows.Forms.Button btnCompleteOrder;
        private System.Windows.Forms.Button btnLogout;
    }
}