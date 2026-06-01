namespace FashionAtelier.WinFormsClient.Forms
{
    partial class FittingsForm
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
            this.lblFittingDate = new System.Windows.Forms.Label();
            this.dateTimePickerFitting = new System.Windows.Forms.DateTimePicker();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.btnAddFitting = new System.Windows.Forms.Button();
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
            this.dataGridViewFittings.Size = new System.Drawing.Size(720, 300);

            this.lblFittingDate.AutoSize = true;
            this.lblFittingDate.Location = new System.Drawing.Point(790, 70);
            this.lblFittingDate.Name = "lblFittingDate";
            this.lblFittingDate.Size = new System.Drawing.Size(97, 17);
            this.lblFittingDate.Text = "Дата примірки";

            this.dateTimePickerFitting.Location = new System.Drawing.Point(790, 100);
            this.dateTimePickerFitting.Name = "dateTimePickerFitting";
            this.dateTimePickerFitting.Size = new System.Drawing.Size(260, 22);

            this.lblNotes.AutoSize = true;
            this.lblNotes.Location = new System.Drawing.Point(790, 160);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(58, 17);
            this.lblNotes.Text = "Нотатки";

            this.txtNotes.Location = new System.Drawing.Point(790, 190);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(260, 90);

            this.btnAddFitting.Location = new System.Drawing.Point(790, 310);
            this.btnAddFitting.Name = "btnAddFitting";
            this.btnAddFitting.Size = new System.Drawing.Size(260, 40);
            this.btnAddFitting.Text = "Додати примірку";
            this.btnAddFitting.UseVisualStyleBackColor = true;
            this.btnAddFitting.Click += new System.EventHandler(this.btnAddFitting_Click);

            this.btnClose.Location = new System.Drawing.Point(890, 390);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(160, 40);
            this.btnClose.Text = "Закрити";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1090, 460);
            this.Controls.Add(this.lblOrderInfo);
            this.Controls.Add(this.dataGridViewFittings);
            this.Controls.Add(this.lblFittingDate);
            this.Controls.Add(this.dateTimePickerFitting);
            this.Controls.Add(this.lblNotes);
            this.Controls.Add(this.txtNotes);
            this.Controls.Add(this.btnAddFitting);
            this.Controls.Add(this.btnClose);
            this.Name = "FittingsForm";
            this.Text = "Примірки";
            this.Load += new System.EventHandler(this.FittingsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewFittings)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblOrderInfo;
        private System.Windows.Forms.DataGridView dataGridViewFittings;
        private System.Windows.Forms.Label lblFittingDate;
        private System.Windows.Forms.DateTimePicker dateTimePickerFitting;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Button btnAddFitting;
        private System.Windows.Forms.Button btnClose;
    }
}