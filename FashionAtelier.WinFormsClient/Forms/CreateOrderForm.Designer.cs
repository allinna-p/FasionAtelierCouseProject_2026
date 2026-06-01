namespace FashionAtelier.WinFormsClient.Forms
{
    partial class CreateOrderForm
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
            this.comboBoxClients = new System.Windows.Forms.ComboBox();
            this.comboBoxTailors = new System.Windows.Forms.ComboBox();
            this.comboBoxModels = new System.Windows.Forms.ComboBox();
            this.comboBoxFabrics = new System.Windows.Forms.ComboBox();
            this.btnCreateOrder = new System.Windows.Forms.Button();
            this.lblClient = new System.Windows.Forms.Label();
            this.lblTailor = new System.Windows.Forms.Label();
            this.lblModel = new System.Windows.Forms.Label();
            this.lblFabric = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.lblClient.AutoSize = true;
            this.lblClient.Location = new System.Drawing.Point(70, 50);
            this.lblClient.Name = "lblClient";
            this.lblClient.Size = new System.Drawing.Size(55, 17);
            this.lblClient.Text = "Клієнт";

            this.comboBoxClients.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxClients.Location = new System.Drawing.Point(250, 47);
            this.comboBoxClients.Name = "comboBoxClients";
            this.comboBoxClients.Size = new System.Drawing.Size(320, 24);

            this.lblTailor.AutoSize = true;
            this.lblTailor.Location = new System.Drawing.Point(70, 110);
            this.lblTailor.Name = "lblTailor";
            this.lblTailor.Size = new System.Drawing.Size(80, 17);
            this.lblTailor.Text = "Закрійник";

            this.comboBoxTailors.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxTailors.Location = new System.Drawing.Point(250, 107);
            this.comboBoxTailors.Name = "comboBoxTailors";
            this.comboBoxTailors.Size = new System.Drawing.Size(320, 24);

            this.lblModel.AutoSize = true;
            this.lblModel.Location = new System.Drawing.Point(70, 170);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(60, 17);
            this.lblModel.Text = "Модель";

            this.comboBoxModels.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxModels.Location = new System.Drawing.Point(250, 167);
            this.comboBoxModels.Name = "comboBoxModels";
            this.comboBoxModels.Size = new System.Drawing.Size(320, 24);

            this.lblFabric.AutoSize = true;
            this.lblFabric.Location = new System.Drawing.Point(70, 230);
            this.lblFabric.Name = "lblFabric";
            this.lblFabric.Size = new System.Drawing.Size(65, 17);
            this.lblFabric.Text = "Тканина";

            this.comboBoxFabrics.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFabrics.Location = new System.Drawing.Point(250, 227);
            this.comboBoxFabrics.Name = "comboBoxFabrics";
            this.comboBoxFabrics.Size = new System.Drawing.Size(320, 24);

            this.btnCreateOrder.Location = new System.Drawing.Point(250, 300);
            this.btnCreateOrder.Name = "btnCreateOrder";
            this.btnCreateOrder.Size = new System.Drawing.Size(320, 45);
            this.btnCreateOrder.Text = "Створити замовлення";
            this.btnCreateOrder.UseVisualStyleBackColor = true;
            this.btnCreateOrder.Click += new System.EventHandler(this.btnCreateOrder_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(650, 400);
            this.Controls.Add(this.lblClient);
            this.Controls.Add(this.comboBoxClients);
            this.Controls.Add(this.lblTailor);
            this.Controls.Add(this.comboBoxTailors);
            this.Controls.Add(this.lblModel);
            this.Controls.Add(this.comboBoxModels);
            this.Controls.Add(this.lblFabric);
            this.Controls.Add(this.comboBoxFabrics);
            this.Controls.Add(this.btnCreateOrder);
            this.Name = "CreateOrderForm";
            this.Text = "Створення замовлення";
            this.Load += new System.EventHandler(this.CreateOrderForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ComboBox comboBoxClients;
        private System.Windows.Forms.ComboBox comboBoxTailors;
        private System.Windows.Forms.ComboBox comboBoxModels;
        private System.Windows.Forms.ComboBox comboBoxFabrics;
        private System.Windows.Forms.Button btnCreateOrder;
        private System.Windows.Forms.Label lblClient;
        private System.Windows.Forms.Label lblTailor;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.Label lblFabric;
    }
}