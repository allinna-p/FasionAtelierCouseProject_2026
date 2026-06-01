namespace FashionAtelier.WinFormsClient.Forms
{
    partial class ManageFabricsForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dataGridViewFabrics = new System.Windows.Forms.DataGridView();
            this.txtFabricName = new System.Windows.Forms.TextBox();
            this.txtFabricWidth = new System.Windows.Forms.TextBox();
            this.txtFabricPrice = new System.Windows.Forms.TextBox();
            this.txtFabricColor = new System.Windows.Forms.TextBox();
            this.comboBoxMakers = new System.Windows.Forms.ComboBox();
            this.btnAddFabric = new System.Windows.Forms.Button();
            this.txtMakerName = new System.Windows.Forms.TextBox();
            this.lblMakerName = new System.Windows.Forms.Label();
            this.txtMakerCountry = new System.Windows.Forms.TextBox();
            this.lblMakerCountry = new System.Windows.Forms.Label();
            this.btnAddMaker = new System.Windows.Forms.Button();
            this.txtCatalogName = new System.Windows.Forms.TextBox();
            this.lblCatalogName = new System.Windows.Forms.Label();
            this.btnAddCatalog = new System.Windows.Forms.Button();
            this.lblFabricName = new System.Windows.Forms.Label();
            this.lblFabricWidth = new System.Windows.Forms.Label();
            this.lblFabricPrice = new System.Windows.Forms.Label();
            this.lblFabricColor = new System.Windows.Forms.Label();
            this.lblMakers = new System.Windows.Forms.Label();
            this.lblCatalog = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFabrics)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewFabrics
            // 
            this.dataGridViewFabrics.AllowUserToAddRows = false;
            this.dataGridViewFabrics.AllowUserToDeleteRows = false;
            this.dataGridViewFabrics.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewFabrics.Location = new System.Drawing.Point(77, 40);
            this.dataGridViewFabrics.Name = "dataGridViewFabrics";
            this.dataGridViewFabrics.ReadOnly = true;
            this.dataGridViewFabrics.RowHeadersWidth = 102;
            this.dataGridViewFabrics.RowTemplate.Height = 40;
            this.dataGridViewFabrics.Size = new System.Drawing.Size(709, 261);
            this.dataGridViewFabrics.TabIndex = 0;
            this.dataGridViewFabrics.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewFabrics_CellClick);
            // 
            // txtFabricName
            // 
            this.txtFabricName.Location = new System.Drawing.Point(1093, 40);
            this.txtFabricName.Name = "txtFabricName";
            this.txtFabricName.Size = new System.Drawing.Size(207, 38);
            this.txtFabricName.TabIndex = 1;
            // 
            // txtFabricWidth
            // 
            this.txtFabricWidth.Location = new System.Drawing.Point(1093, 112);
            this.txtFabricWidth.Name = "txtFabricWidth";
            this.txtFabricWidth.Size = new System.Drawing.Size(207, 38);
            this.txtFabricWidth.TabIndex = 3;
            // 
            // txtFabricPrice
            // 
            this.txtFabricPrice.Location = new System.Drawing.Point(1093, 193);
            this.txtFabricPrice.Name = "txtFabricPrice";
            this.txtFabricPrice.Size = new System.Drawing.Size(207, 38);
            this.txtFabricPrice.TabIndex = 5;
            // 
            // txtFabricColor
            // 
            this.txtFabricColor.Location = new System.Drawing.Point(1093, 262);
            this.txtFabricColor.Name = "txtFabricColor";
            this.txtFabricColor.Size = new System.Drawing.Size(207, 38);
            this.txtFabricColor.TabIndex = 7;
            // 
            // comboBoxMakers
            // 
            this.comboBoxMakers.FormattingEnabled = true;
            this.comboBoxMakers.Location = new System.Drawing.Point(1093, 332);
            this.comboBoxMakers.Name = "comboBoxMakers";
            this.comboBoxMakers.Size = new System.Drawing.Size(207, 39);
            this.comboBoxMakers.TabIndex = 9;
            
            // 
            // btnAddFabric
            // 
            this.btnAddFabric.Location = new System.Drawing.Point(1036, 521);
            this.btnAddFabric.Name = "btnAddFabric";
            this.btnAddFabric.Size = new System.Drawing.Size(263, 56);
            this.btnAddFabric.TabIndex = 13;
            this.btnAddFabric.Text = "Додати тканину\n";
            this.btnAddFabric.UseVisualStyleBackColor = true;
            this.btnAddFabric.Click += new System.EventHandler(this.btnAddFabric_Click);
            // 
            // txtMakerName
            // 
            this.txtMakerName.Location = new System.Drawing.Point(349, 408);
            this.txtMakerName.Name = "txtMakerName";
            this.txtMakerName.Size = new System.Drawing.Size(214, 38);
            this.txtMakerName.TabIndex = 14;
            // 
            // lblMakerName
            // 
            this.lblMakerName.AutoSize = true;
            this.lblMakerName.Location = new System.Drawing.Point(79, 408);
            this.lblMakerName.Name = "lblMakerName";
            this.lblMakerName.Size = new System.Drawing.Size(243, 32);
            this.lblMakerName.TabIndex = 15;
            this.lblMakerName.Text = "Назва виробника";
            // 
            // txtMakerCountry
            // 
            this.txtMakerCountry.Location = new System.Drawing.Point(349, 479);
            this.txtMakerCountry.Name = "txtMakerCountry";
            this.txtMakerCountry.Size = new System.Drawing.Size(214, 38);
            this.txtMakerCountry.TabIndex = 16;
            // 
            // lblMakerCountry
            // 
            this.lblMakerCountry.AutoSize = true;
            this.lblMakerCountry.Location = new System.Drawing.Point(79, 479);
            this.lblMakerCountry.Name = "lblMakerCountry";
            this.lblMakerCountry.Size = new System.Drawing.Size(251, 32);
            this.lblMakerCountry.TabIndex = 17;
            this.lblMakerCountry.Text = "Країна виробника";
            // 
            // btnAddMaker
            // 
            this.btnAddMaker.Location = new System.Drawing.Point(167, 560);
            this.btnAddMaker.Name = "btnAddMaker";
            this.btnAddMaker.Size = new System.Drawing.Size(317, 40);
            this.btnAddMaker.TabIndex = 18;
            this.btnAddMaker.Text = "Додати виробника";
            this.btnAddMaker.UseVisualStyleBackColor = true;
            this.btnAddMaker.Click += new System.EventHandler(this.btnAddMaker_Click);
            // 
            // txtCatalogName
            // 
            this.txtCatalogName.Location = new System.Drawing.Point(349, 708);
            this.txtCatalogName.Name = "txtCatalogName";
            this.txtCatalogName.Size = new System.Drawing.Size(214, 38);
            this.txtCatalogName.TabIndex = 19;
            
            // 
            // lblFabricName
            // 
            this.lblFabricName.AutoSize = true;
            this.lblFabricName.Location = new System.Drawing.Point(870, 40);
            this.lblFabricName.Name = "lblFabricName";
            this.lblFabricName.Size = new System.Drawing.Size(217, 32);
            this.lblFabricName.TabIndex = 22;
            this.lblFabricName.Text = "Назва тканини:";
            // 
            // lblFabricWidth
            // 
            this.lblFabricWidth.AutoSize = true;
            this.lblFabricWidth.Location = new System.Drawing.Point(870, 112);
            this.lblFabricWidth.Name = "lblFabricWidth";
            this.lblFabricWidth.Size = new System.Drawing.Size(185, 32);
            this.lblFabricWidth.TabIndex = 23;
            this.lblFabricWidth.Text = "Ширина (см):";
            // 
            // lblFabricPrice
            // 
            this.lblFabricPrice.AutoSize = true;
            this.lblFabricPrice.Location = new System.Drawing.Point(870, 193);
            this.lblFabricPrice.Name = "lblFabricPrice";
            this.lblFabricPrice.Size = new System.Drawing.Size(191, 32);
            this.lblFabricPrice.TabIndex = 24;
            this.lblFabricPrice.Text = "Ціна за метр:";
            // 
            // lblFabricColor
            // 
            this.lblFabricColor.AutoSize = true;
            this.lblFabricColor.Location = new System.Drawing.Point(870, 262);
            this.lblFabricColor.Name = "lblFabricColor";
            this.lblFabricColor.Size = new System.Drawing.Size(96, 32);
            this.lblFabricColor.TabIndex = 25;
            this.lblFabricColor.Text = "Колір:";
            // 
            // lblMakers
            // 
            this.lblMakers.AutoSize = true;
            this.lblMakers.Location = new System.Drawing.Point(870, 332);
            this.lblMakers.Name = "lblMakers";
            this.lblMakers.Size = new System.Drawing.Size(151, 32);
            this.lblMakers.TabIndex = 26;
            this.lblMakers.Text = "Виробник:";
            
            // 
            // ManageFabricsForm
            // 
            this.ClientSize = new System.Drawing.Size(1523, 938);
            this.Controls.Add(this.lblCatalog);
            this.Controls.Add(this.lblMakers);
            this.Controls.Add(this.lblFabricColor);
            this.Controls.Add(this.lblFabricPrice);
            this.Controls.Add(this.lblFabricWidth);
            this.Controls.Add(this.lblFabricName);
            this.Controls.Add(this.btnAddCatalog);
            this.Controls.Add(this.lblCatalogName);
            this.Controls.Add(this.btnAddMaker);
            this.Controls.Add(this.lblMakerCountry);
            this.Controls.Add(this.txtMakerCountry);
            this.Controls.Add(this.lblMakerName);
            this.Controls.Add(this.txtMakerName);
            this.Controls.Add(this.btnAddFabric);
            this.Controls.Add(this.comboBoxMakers);
            this.Controls.Add(this.txtFabricColor);
            this.Controls.Add(this.txtFabricPrice);
            this.Controls.Add(this.txtFabricWidth);
            this.Controls.Add(this.txtFabricName);
            this.Controls.Add(this.dataGridViewFabrics);
            this.Name = "ManageFabricsForm";
            this.Load += new System.EventHandler(this.ManageFabricsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFabrics)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewFabrics;
        private System.Windows.Forms.TextBox txtFabricName;
        private System.Windows.Forms.TextBox txtFabricWidth;
        private System.Windows.Forms.TextBox txtFabricPrice;
        private System.Windows.Forms.TextBox txtFabricColor;
        private System.Windows.Forms.ComboBox comboBoxMakers;
        private System.Windows.Forms.Button btnAddFabric;
        private System.Windows.Forms.TextBox txtMakerName;
        private System.Windows.Forms.Label lblMakerName;
        private System.Windows.Forms.TextBox txtMakerCountry;
        private System.Windows.Forms.Label lblMakerCountry;
        private System.Windows.Forms.Button btnAddMaker;
        private System.Windows.Forms.TextBox txtCatalogName;
        private System.Windows.Forms.Label lblCatalogName;
        private System.Windows.Forms.Button btnAddCatalog;
        private System.Windows.Forms.Label lblFabricName;
        private System.Windows.Forms.Label lblFabricWidth;
        private System.Windows.Forms.Label lblFabricPrice;
        private System.Windows.Forms.Label lblFabricColor;
        private System.Windows.Forms.Label lblMakers;
        private System.Windows.Forms.Label lblCatalog;
    }
}
