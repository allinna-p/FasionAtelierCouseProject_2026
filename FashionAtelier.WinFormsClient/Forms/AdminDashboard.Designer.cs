namespace FashionAtelier.WinFormsClient.Forms

{
    partial class AdminDashboard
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
            this.btnCreateOrder = new System.Windows.Forms.Button();
            this.btnManageModels = new System.Windows.Forms.Button();
            this.btnManageFabrics = new System.Windows.Forms.Button();
            this.btnManageStock = new System.Windows.Forms.Button();
            this.btnViewOrders = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnAnalytics = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnCreateOrder
            // 
            this.btnCreateOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnCreateOrder.Location = new System.Drawing.Point(429, 209);
            this.btnCreateOrder.Name = "btnCreateOrder";
            this.btnCreateOrder.Size = new System.Drawing.Size(407, 52);
            this.btnCreateOrder.TabIndex = 0;
            this.btnCreateOrder.Text = "Створити замовлення";
            this.btnCreateOrder.UseVisualStyleBackColor = false;
            this.btnCreateOrder.Click += new System.EventHandler(this.btnCreateOrder_Click);
            // 
            // btnManageModels
            // 
            this.btnManageModels.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnManageModels.Location = new System.Drawing.Point(429, 300);
            this.btnManageModels.Name = "btnManageModels";
            this.btnManageModels.Size = new System.Drawing.Size(407, 56);
            this.btnManageModels.TabIndex = 1;
            this.btnManageModels.Text = "Каталог моделей";
            this.btnManageModels.UseVisualStyleBackColor = false;
            this.btnManageModels.Click += new System.EventHandler(this.btnManageModels_Click);
            // 
            // btnManageFabrics
            // 
            this.btnManageFabrics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnManageFabrics.Location = new System.Drawing.Point(429, 388);
            this.btnManageFabrics.Name = "btnManageFabrics";
            this.btnManageFabrics.Size = new System.Drawing.Size(407, 58);
            this.btnManageFabrics.TabIndex = 2;
            this.btnManageFabrics.Text = "Каталог тканин";
            this.btnManageFabrics.UseVisualStyleBackColor = false;
            this.btnManageFabrics.Click += new System.EventHandler(this.btnManageFabrics_Click);
            // 
            // btnManageStock
            // 
            this.btnManageStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnManageStock.Location = new System.Drawing.Point(429, 483);
            this.btnManageStock.Name = "btnManageStock";
            this.btnManageStock.Size = new System.Drawing.Size(407, 55);
            this.btnManageStock.TabIndex = 3;
            this.btnManageStock.Text = "Склад тканин";
            this.btnManageStock.UseVisualStyleBackColor = false;
            this.btnManageStock.Click += new System.EventHandler(this.btnManageStock_Click);
            // 
            // btnViewOrders
            // 
            this.btnViewOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnViewOrders.Location = new System.Drawing.Point(429, 585);
            this.btnViewOrders.Name = "btnViewOrders";
            this.btnViewOrders.Size = new System.Drawing.Size(407, 55);
            this.btnViewOrders.TabIndex = 3;
            this.btnViewOrders.Text = "Переглянути замовлення";
            this.btnViewOrders.UseVisualStyleBackColor = false;
            this.btnViewOrders.Click += new System.EventHandler(this.btnViewOrders_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.1F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnLogout.Location = new System.Drawing.Point(542, 811);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(163, 56);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Вийти";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnAnalytics
            // 
            this.btnAnalytics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnAnalytics.Location = new System.Drawing.Point(429, 680);
            this.btnAnalytics.Name = "btnAnalytics";
            this.btnAnalytics.Size = new System.Drawing.Size(407, 47);
            this.btnAnalytics.TabIndex = 5;
            this.btnAnalytics.Text = "Аналітика";
            this.btnAnalytics.UseVisualStyleBackColor = false;
            this.btnAnalytics.Click += new System.EventHandler(this.btnAnalytics_Click);
            // 
            // AdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 31F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1298, 968);
            this.Controls.Add(this.btnAnalytics);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnViewOrders);
            this.Controls.Add(this.btnManageStock);
            this.Controls.Add(this.btnManageFabrics);
            this.Controls.Add(this.btnManageModels);
            this.Controls.Add(this.btnCreateOrder);
            this.Name = "AdminDashboard";
            this.Text = "AdminDashboard";
            this.Load += new System.EventHandler(this.AdminDashboard_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCreateOrder;
        private System.Windows.Forms.Button btnManageModels;
        private System.Windows.Forms.Button btnManageFabrics;
        private System.Windows.Forms.Button btnManageStock;
        private System.Windows.Forms.Button btnViewOrders;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnAnalytics;
    }
}