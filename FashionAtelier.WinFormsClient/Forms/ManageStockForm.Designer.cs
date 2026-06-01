namespace FashionAtelier.WinFormsClient.Forms
{
    partial class ManageStockForm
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
            this.dataGridViewStock = new System.Windows.Forms.DataGridView();
            this.dataGridViewTransactions = new System.Windows.Forms.DataGridView();
            this.comboBoxFabrics = new System.Windows.Forms.ComboBox();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.btnAddIncome = new System.Windows.Forms.Button();
            this.lblStock = new System.Windows.Forms.Label();
            this.lblTransactions = new System.Windows.Forms.Label();
            this.lblFabric = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblReason = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTransactions)).BeginInit();
            this.SuspendLayout();

            this.lblStock.AutoSize = true;
            this.lblStock.Location = new System.Drawing.Point(30, 20);
            this.lblStock.Name = "lblStock";
            this.lblStock.Size = new System.Drawing.Size(170, 17);
            this.lblStock.Text = "Залишки тканин на складі";

            this.dataGridViewStock.Location = new System.Drawing.Point(30, 50);
            this.dataGridViewStock.Name = "dataGridViewStock";
            this.dataGridViewStock.Size = new System.Drawing.Size(850, 250);
            this.dataGridViewStock.ReadOnly = true;
            this.dataGridViewStock.AllowUserToAddRows = false;
            this.dataGridViewStock.AllowUserToDeleteRows = false;

            this.lblTransactions.AutoSize = true;
            this.lblTransactions.Location = new System.Drawing.Point(30, 330);
            this.lblTransactions.Name = "lblTransactions";
            this.lblTransactions.Size = new System.Drawing.Size(135, 17);
            this.lblTransactions.Text = "Історія руху тканин";

            this.dataGridViewTransactions.Location = new System.Drawing.Point(30, 360);
            this.dataGridViewTransactions.Name = "dataGridViewTransactions";
            this.dataGridViewTransactions.Size = new System.Drawing.Size(850, 250);
            this.dataGridViewTransactions.ReadOnly = true;
            this.dataGridViewTransactions.AllowUserToAddRows = false;
            this.dataGridViewTransactions.AllowUserToDeleteRows = false;

            this.lblFabric.AutoSize = true;
            this.lblFabric.Location = new System.Drawing.Point(930, 70);
            this.lblFabric.Name = "lblFabric";
            this.lblFabric.Size = new System.Drawing.Size(104, 17);
            this.lblFabric.Text = "Оберіть тканину";

            this.comboBoxFabrics.Location = new System.Drawing.Point(930, 100);
            this.comboBoxFabrics.Name = "comboBoxFabrics";
            this.comboBoxFabrics.Size = new System.Drawing.Size(260, 24);
            this.comboBoxFabrics.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(930, 160);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(121, 17);
            this.lblQuantity.Text = "Кількість метрів";

            this.txtQuantity.Location = new System.Drawing.Point(930, 190);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(260, 22);

            this.lblReason.AutoSize = true;
            this.lblReason.Location = new System.Drawing.Point(930, 250);
            this.lblReason.Name = "lblReason";
            this.lblReason.Size = new System.Drawing.Size(65, 17);
            this.lblReason.Text = "Причина";

            this.txtReason.Location = new System.Drawing.Point(930, 280);
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(260, 22);

            this.btnAddIncome.Location = new System.Drawing.Point(930, 340);
            this.btnAddIncome.Name = "btnAddIncome";
            this.btnAddIncome.Size = new System.Drawing.Size(260, 45);
            this.btnAddIncome.Text = "Поповнити склад";
            this.btnAddIncome.UseVisualStyleBackColor = true;
            this.btnAddIncome.Click += new System.EventHandler(this.btnAddIncome_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1240, 650);
            this.Controls.Add(this.lblStock);
            this.Controls.Add(this.dataGridViewStock);
            this.Controls.Add(this.lblTransactions);
            this.Controls.Add(this.dataGridViewTransactions);
            this.Controls.Add(this.lblFabric);
            this.Controls.Add(this.comboBoxFabrics);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.txtQuantity);
            this.Controls.Add(this.lblReason);
            this.Controls.Add(this.txtReason);
            this.Controls.Add(this.btnAddIncome);
            this.Name = "ManageStockForm";
            this.Text = "Склад тканин";
            this.Load += new System.EventHandler(this.ManageStockForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewStock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTransactions)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.DataGridView dataGridViewStock;
        private System.Windows.Forms.DataGridView dataGridViewTransactions;
        private System.Windows.Forms.ComboBox comboBoxFabrics;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Button btnAddIncome;
        private System.Windows.Forms.Label lblStock;
        private System.Windows.Forms.Label lblTransactions;
        private System.Windows.Forms.Label lblFabric;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblReason;
    }
}