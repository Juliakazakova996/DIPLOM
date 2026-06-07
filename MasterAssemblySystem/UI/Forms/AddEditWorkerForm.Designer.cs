namespace MasterAssemblySystem.UI.Forms
{
    partial class AddEditWorkerForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtFio;
        private System.Windows.Forms.NumericUpDown numRank;
        private System.Windows.Forms.NumericUpDown numPlan;
        private System.Windows.Forms.CheckBox chkActive;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblFio;
        private System.Windows.Forms.Label lblRank;
        private System.Windows.Forms.Label lblPlan;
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
            this.lblFio = new System.Windows.Forms.Label();
            this.txtFio = new System.Windows.Forms.TextBox();
            this.lblRank = new System.Windows.Forms.Label();
            this.numRank = new System.Windows.Forms.NumericUpDown();
            this.lblPlan = new System.Windows.Forms.Label();
            this.numPlan = new System.Windows.Forms.NumericUpDown();
            this.chkActive = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRank)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlan)).BeginInit();
            this.SuspendLayout();
            // 
            // grpMain
            // 
            this.grpMain.Controls.Add(this.lblFio);
            this.grpMain.Controls.Add(this.txtFio);
            this.grpMain.Controls.Add(this.lblRank);
            this.grpMain.Controls.Add(this.numRank);
            this.grpMain.Controls.Add(this.lblPlan);
            this.grpMain.Controls.Add(this.numPlan);
            this.grpMain.Controls.Add(this.chkActive);
            this.grpMain.Controls.Add(this.btnSave);
            this.grpMain.Controls.Add(this.btnCancel);
            this.grpMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.grpMain.Location = new System.Drawing.Point(0, 0);
            this.grpMain.Name = "grpMain";
            this.grpMain.Size = new System.Drawing.Size(450, 280);
            this.grpMain.TabIndex = 0;
            this.grpMain.TabStop = false;
            this.grpMain.Text = "Данные сотрудника";
            // 
            // lblFio
            // 
            this.lblFio.AutoSize = true;
            this.lblFio.Location = new System.Drawing.Point(20, 35);
            this.lblFio.Name = "lblFio";
            this.lblFio.Size = new System.Drawing.Size(54, 20);
            this.lblFio.TabIndex = 0;
            this.lblFio.Text = "ФИО:";
            // 
            // txtFio
            // 
            this.txtFio.Location = new System.Drawing.Point(177, 32);
            this.txtFio.Name = "txtFio";
            this.txtFio.Size = new System.Drawing.Size(250, 26);
            this.txtFio.TabIndex = 1;
            // 
            // lblRank
            // 
            this.lblRank.AutoSize = true;
            this.lblRank.Location = new System.Drawing.Point(20, 75);
            this.lblRank.Name = "lblRank";
            this.lblRank.Size = new System.Drawing.Size(76, 20);
            this.lblRank.TabIndex = 2;
            this.lblRank.Text = "Разряд:";
            // 
            // numRank
            // 
            this.numRank.Location = new System.Drawing.Point(177, 73);
            this.numRank.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.numRank.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numRank.Name = "numRank";
            this.numRank.Size = new System.Drawing.Size(100, 26);
            this.numRank.TabIndex = 3;
            this.numRank.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // lblPlan
            // 
            this.lblPlan.AutoSize = true;
            this.lblPlan.Location = new System.Drawing.Point(20, 115);
            this.lblPlan.Name = "lblPlan";
            this.lblPlan.Size = new System.Drawing.Size(151, 20);
            this.lblPlan.TabIndex = 4;
            this.lblPlan.Text = "План (часы/мес):";
            // 
            // numPlan
            // 
            this.numPlan.Location = new System.Drawing.Point(177, 113);
            this.numPlan.Maximum = new decimal(new int[] {
            300,
            0,
            0,
            0});
            this.numPlan.Minimum = new decimal(new int[] {
            80,
            0,
            0,
            0});
            this.numPlan.Name = "numPlan";
            this.numPlan.Size = new System.Drawing.Size(100, 26);
            this.numPlan.TabIndex = 5;
            this.numPlan.Value = new decimal(new int[] {
            160,
            0,
            0,
            0});
            // 
            // chkActive
            // 
            this.chkActive.AutoSize = true;
            this.chkActive.Location = new System.Drawing.Point(150, 155);
            this.chkActive.Name = "chkActive";
            this.chkActive.Size = new System.Drawing.Size(102, 24);
            this.chkActive.TabIndex = 6;
            this.chkActive.Text = "Активен";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.LimeGreen;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(150, 200);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Gray;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(280, 200);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            this.btnCancel.TabIndex = 8;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // AddEditWorkerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 280);
            this.Controls.Add(this.grpMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddEditWorkerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Сотрудник";
            this.grpMain.ResumeLayout(false);
            this.grpMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numRank)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPlan)).EndInit();
            this.ResumeLayout(false);

        }
    }
}