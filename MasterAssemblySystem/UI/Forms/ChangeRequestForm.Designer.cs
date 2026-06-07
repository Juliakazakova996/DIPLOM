namespace MasterAssemblySystem.UI.Forms
{
    partial class ChangeRequestForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblOperation;
        private System.Windows.Forms.Label lblCurrentNorm;
        private System.Windows.Forms.Label lblNewNorm;
        private System.Windows.Forms.NumericUpDown numNewNorm;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.GroupBox grpMain;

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
            this.grpMain = new System.Windows.Forms.GroupBox();
            this.lblOperation = new System.Windows.Forms.Label();
            this.lblCurrentNorm = new System.Windows.Forms.Label();
            this.lblNewNorm = new System.Windows.Forms.Label();
            this.numNewNorm = new System.Windows.Forms.NumericUpDown();
            this.lblReason = new System.Windows.Forms.Label();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNewNorm)).BeginInit();
            this.SuspendLayout();

            // grpMain
            this.grpMain.Controls.Add(this.lblOperation);
            this.grpMain.Controls.Add(this.lblCurrentNorm);
            this.grpMain.Controls.Add(this.lblNewNorm);
            this.grpMain.Controls.Add(this.numNewNorm);
            this.grpMain.Controls.Add(this.lblReason);
            this.grpMain.Controls.Add(this.txtReason);
            this.grpMain.Controls.Add(this.btnSend);
            this.grpMain.Controls.Add(this.btnCancel);
            this.grpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.grpMain.Location = new System.Drawing.Point(0, 0);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(500, 300);
            this.grpMain.TabIndex = 0;
            this.grpMain.TabStop = false;
            this.grpMain.Text = "Запрос на изменение нормы времени";

            this.lblOperation.AutoSize = true;
            this.lblOperation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblOperation.Location = new System.Drawing.Point(20, 30);
            this.lblOperation.Text = "Операция: ";

            this.lblCurrentNorm.AutoSize = true;
            this.lblCurrentNorm.Location = new System.Drawing.Point(20, 60);
            this.lblCurrentNorm.Text = "Текущая норма: ";

            this.lblNewNorm.AutoSize = true;
            this.lblNewNorm.Location = new System.Drawing.Point(20, 95);
            this.lblNewNorm.Text = "Новая норма (ч.):";
            this.numNewNorm.Location = new System.Drawing.Point(200, 92);
            this.numNewNorm.DecimalPlaces = 2;
            this.numNewNorm.Minimum = 0.1M;
            this.numNewNorm.Size = new System.Drawing.Size(120, 27);

            this.lblReason.AutoSize = true;
            this.lblReason.Location = new System.Drawing.Point(20, 135);
            this.lblReason.Text = "Причина изменения:";
            this.txtReason.Location = new System.Drawing.Point(20, 160);
            this.txtReason.Multiline = true;
            this.txtReason.Size = new System.Drawing.Size(460, 70);

            this.btnSend.BackColor = System.Drawing.Color.LimeGreen;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(150, 245);
            this.btnSend.Size = new System.Drawing.Size(130, 40);
            this.btnSend.Text = "Отправить";
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);

            this.btnCancel.BackColor = System.Drawing.Color.Gray;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(290, 245);
            this.btnCancel.Size = new System.Drawing.Size(130, 40);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // ChangeRequestForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 300);
            this.Controls.Add(this.grpMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ChangeRequestForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Запрос изменения нормы времени";
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNewNorm)).EndInit();
            this.ResumeLayout(false);
        }
    }
}