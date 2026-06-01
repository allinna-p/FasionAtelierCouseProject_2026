namespace FashionAtelier.WinFormsClient.Forms
{
    partial class ClientFittingsViewForm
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
            this.lblOrderInfo = new System.Windows.Forms.Label();
            this.dataGridViewFittings = new System.Windows.Forms.DataGridView();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFittings)).BeginInit();
            this.SuspendLayout();

            this.lblOrderInfo.AutoSize = true;
            this.lblOrderInfo.Location = new System.Drawing.Point(30, 25);
            this.lblOrderInfo.Name = "lblOrderInfo";
            this.lblOrderInfo.Size = new System.Drawing.Size(160, 17);
            this.lblOrderInfo.Text = "Примірки замовлення";

            this.dataGridViewFittings.AllowUserToAddRows = false;
            this.dataGridViewFittings.AllowUserToDeleteRows = false;
            this.dataGridViewFittings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewFittings.Location = new System.Drawing.Point(30, 60);
            this.dataGridViewFittings.Name = "dataGridViewFittings";
            this.dataGridViewFittings.ReadOnly = true;
            this.dataGridViewFittings.RowHeadersWidth = 51;
            this.dataGridViewFittings.RowTemplate.Height = 24;
            this.dataGridViewFittings.Size = new System.Drawing.Size(760, 300);

            this.btnClose.Location = new System.Drawing.Point(630, 390);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(160, 40);
            this.btnClose.Text = "Закрити";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 460);
            this.Controls.Add(this.lblOrderInfo);
            this.Controls.Add(this.dataGridViewFittings);
            this.Controls.Add(this.btnClose);
            this.Name = "ClientFittingsViewForm";
            this.Text = "Перегляд примірок";
            this.Load += new System.EventHandler(this.ClientFittingsViewForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFittings)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblOrderInfo;
        private System.Windows.Forms.DataGridView dataGridViewFittings;
        private System.Windows.Forms.Button btnClose;
    }
}