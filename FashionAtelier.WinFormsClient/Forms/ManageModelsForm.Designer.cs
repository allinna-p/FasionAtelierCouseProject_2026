namespace FashionAtelier.WinFormsClient.Forms
{
    partial class ManageModelsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            
            this.comboBoxCatalog = new System.Windows.Forms.ComboBox();
            this.lblCatalog = new System.Windows.Forms.Label();
            this.txtModelName = new System.Windows.Forms.TextBox();
            this.lblModelName = new System.Windows.Forms.Label();
            this.txtModelCost = new System.Windows.Forms.TextBox();
            this.lblModelCost = new System.Windows.Forms.Label();
            this.btnAddModel = new System.Windows.Forms.Button();
            this.dataGridViewModels = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewModels)).BeginInit();
            this.SuspendLayout();

            // 
            // comboBoxCatalog
            // 
            this.comboBoxCatalog.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCatalog.FormattingEnabled = true;
            this.comboBoxCatalog.Location = new System.Drawing.Point(2020, 120);
            this.comboBoxCatalog.Name = "comboBoxCatalog";
            this.comboBoxCatalog.Size = new System.Drawing.Size(360, 39);
            this.comboBoxCatalog.TabIndex = 0;
            // 
            // lblCatalog
            // 
            this.lblCatalog.AutoSize = true;
            this.lblCatalog.Location = new System.Drawing.Point(1660, 123);
            this.lblCatalog.Name = "lblCatalog";
            this.lblCatalog.Size = new System.Drawing.Size(320, 32);
            this.lblCatalog.TabIndex = 1;
            this.lblCatalog.Text = "Рекомендована тканина:";
            // 
            // txtModelName
            // 
            this.txtModelName.Location = new System.Drawing.Point(2020, 210);
            this.txtModelName.Name = "txtModelName";
            this.txtModelName.Size = new System.Drawing.Size(360, 38);
            this.txtModelName.TabIndex = 4;
            // 
            // lblModelName
            // 
            this.lblModelName.AutoSize = true;
            this.lblModelName.Location = new System.Drawing.Point(1770, 213);
            this.lblModelName.Name = "lblModelName";
            this.lblModelName.Size = new System.Drawing.Size(193, 32);
            this.lblModelName.TabIndex = 5;
            this.lblModelName.Text = "Назва моделі";
            // 
            // txtModelCost
            // 
            this.txtModelCost.Location = new System.Drawing.Point(2020, 300);
            this.txtModelCost.Name = "txtModelCost";
            this.txtModelCost.Size = new System.Drawing.Size(360, 38);
            this.txtModelCost.TabIndex = 6;
            // 
            // lblModelCost
            // 
            this.lblModelCost.AutoSize = true;
            this.lblModelCost.Location = new System.Drawing.Point(1800, 303);
            this.lblModelCost.Name = "lblModelCost";
            this.lblModelCost.Size = new System.Drawing.Size(172, 32);
            this.lblModelCost.TabIndex = 7;
            this.lblModelCost.Text = "Ціна моделі";
            // 
            // btnAddModel
            // 
            this.btnAddModel.Location = new System.Drawing.Point(2020, 410);
            this.btnAddModel.Name = "btnAddModel";
            this.btnAddModel.Size = new System.Drawing.Size(360, 57);
            this.btnAddModel.TabIndex = 8;
            this.btnAddModel.Text = "Додати модель";
            this.btnAddModel.UseVisualStyleBackColor = true;
            this.btnAddModel.Click += new System.EventHandler(this.btnAddModel_Click);
            // 
            // dataGridViewModels
            // 
            this.dataGridViewModels.AllowUserToAddRows = false;
            this.dataGridViewModels.AllowUserToDeleteRows = false;
            this.dataGridViewModels.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewModels.Location = new System.Drawing.Point(120, 70);
            this.dataGridViewModels.Name = "dataGridViewModels";
            this.dataGridViewModels.ReadOnly = true;
            this.dataGridViewModels.RowHeadersWidth = 102;
            this.dataGridViewModels.RowTemplate.Height = 40;
            this.dataGridViewModels.Size = new System.Drawing.Size(1500, 650);
            this.dataGridViewModels.TabIndex = 12;
            this.dataGridViewModels.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewModels_CellClick);
            // 
            // ManageModelsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(1800, 700);
            this.Controls.Add(this.dataGridViewModels);
            this.Controls.Add(this.btnAddModel);
            this.Controls.Add(this.lblModelCost);
            this.Controls.Add(this.txtModelCost);
            this.Controls.Add(this.lblModelName);
            this.Controls.Add(this.txtModelName);
            this.Controls.Add(this.lblCatalog);
            this.Controls.Add(this.comboBoxCatalog);
            this.Name = "ManageModelsForm";
            this.Text = "ManageModelsForm";
            this.Load += new System.EventHandler(this.ManageModelsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewModels)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxCatalog;
        private System.Windows.Forms.Label lblCatalog;
        private System.Windows.Forms.TextBox txtModelName;
        private System.Windows.Forms.Label lblModelName;
        private System.Windows.Forms.TextBox txtModelCost;
        private System.Windows.Forms.Label lblModelCost;
        private System.Windows.Forms.Button btnAddModel;
        private System.Windows.Forms.DataGridView dataGridViewModels;
    }
}