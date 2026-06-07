namespace MasterAssemblySystem.UI.Forms
{
    partial class UpdateStatusForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbNewStatus;
        private System.Windows.Forms.DateTimePicker dtpCompletionDate;
        private System.Windows.Forms.CheckBox chkSetCompletionDate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblCurrentStatus;
        private System.Windows.Forms.Label lblNewStatus;
        private System.Windows.Forms.Label lblCompletionDate;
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
            this.lblCurrentStatus = new System.Windows.Forms.Label();
            this.lblNewStatus = new System.Windows.Forms.Label();
            this.cmbNewStatus = new System.Windows.Forms.ComboBox();
            this.lblCompletionDate = new System.Windows.Forms.Label();
            this.dtpCompletionDate = new System.Windows.Forms.DateTimePicker();
            this.chkSetCompletionDate = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpMain.SuspendLayout();
            this.SuspendLayout();

            // grpMain
            this.grpMain.Controls.Add(this.lblCurrentStatus);
            this.grpMain.Controls.Add(this.lblNewStatus);
            this.grpMain.Controls.Add(this.cmbNewStatus);
            this.grpMain.Controls.Add(this.lblCompletionDate);
            this.grpMain.Controls.Add(this.dtpCompletionDate);
            this.grpMain.Controls.Add(this.chkSetCompletionDate);
            this.grpMain.Controls.Add(this.btnSave);
            this.grpMain.Controls.Add(this.btnCancel);
            this.grpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.grpMain.Location = new System.Drawing.Point(0, 0);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(450, 280);
            this.grpMain.TabIndex = 0;
            this.grpMain.TabStop = false;
            this.grpMain.Text = "Изменение статуса";

            this.lblCurrentStatus.AutoSize = true;
            this.lblCurrentStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblCurrentStatus.Location = new System.Drawing.Point(20, 30);
            this.lblCurrentStatus.Text = "Текущий статус: —";

            this.lblNewStatus.AutoSize = true;
            this.lblNewStatus.Location = new System.Drawing.Point(20, 70);
            this.lblNewStatus.Text = "Новый статус:";
            this.cmbNewStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNewStatus.Location = new System.Drawing.Point(150, 67);
            this.cmbNewStatus.Size = new System.Drawing.Size(250, 28);
            this.cmbNewStatus.SelectedIndexChanged += new System.EventHandler(this.cmbNewStatus_SelectedIndexChanged);

            this.lblCompletionDate.AutoSize = true;
            this.lblCompletionDate.Location = new System.Drawing.Point(20, 130);
            this.lblCompletionDate.Text = "Дата сдачи:";
            this.dtpCompletionDate.Enabled = false;
            this.dtpCompletionDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCompletionDate.Location = new System.Drawing.Point(150, 127);
            this.dtpCompletionDate.Size = new System.Drawing.Size(150, 27);
            this.dtpCompletionDate.Value = System.DateTime.Now;

            this.chkSetCompletionDate.AutoSize = true;
            this.chkSetCompletionDate.Enabled = false;
            this.chkSetCompletionDate.Location = new System.Drawing.Point(150, 100);
            this.chkSetCompletionDate.Text = "Установить дату";
            this.chkSetCompletionDate.Size = new System.Drawing.Size(140, 24);

            this.btnSave.BackColor = System.Drawing.Color.LimeGreen;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(150, 180);
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.Text = "Сохранить";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.BackColor = System.Drawing.Color.Gray;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(280, 180);
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // UpdateStatusForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 280);
            this.Controls.Add(this.grpMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "UpdateStatusForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Изменение статуса сборки";
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
