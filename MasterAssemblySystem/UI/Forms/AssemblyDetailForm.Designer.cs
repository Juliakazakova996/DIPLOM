namespace MasterAssemblySystem.UI.Forms
{
    partial class AssemblyDetailForm
    {
        private System.ComponentModel.IContainer components = null;

        // Контролы
        private System.Windows.Forms.DataGridView dgvParts;
        private System.Windows.Forms.DataGridView dgvOperations;
        private System.Windows.Forms.ComboBox cmbWorker;
        private System.Windows.Forms.ComboBox cmbOperation;
        private System.Windows.Forms.TextBox txtAssemblyIndex;
        private System.Windows.Forms.TextBox txtOrderNumber;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.DateTimePicker dtpIssueDate;
        private System.Windows.Forms.Label lblAssemblyStatus;
        private System.Windows.Forms.Label lblPartsCount;
        private System.Windows.Forms.Label lblSelectedPart;
        private System.Windows.Forms.Button btnAddPart;
        private System.Windows.Forms.Button btnCompleteOperation;
        private System.Windows.Forms.Button btnAssignWorker;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.Button btnChangeRequest;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnEditPart;
        private System.Windows.Forms.Button btnDeletePart;
        private System.Windows.Forms.Label lblIndex;
        private System.Windows.Forms.Label lblOrder;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblWorker;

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
            this.dgvParts = new System.Windows.Forms.DataGridView();
            this.dgvOperations = new System.Windows.Forms.DataGridView();
            this.cmbWorker = new System.Windows.Forms.ComboBox();
            this.cmbOperation = new System.Windows.Forms.ComboBox();
            this.txtAssemblyIndex = new System.Windows.Forms.TextBox();
            this.txtOrderNumber = new System.Windows.Forms.TextBox();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.dtpIssueDate = new System.Windows.Forms.DateTimePicker();
            this.lblAssemblyStatus = new System.Windows.Forms.Label();
            this.lblPartsCount = new System.Windows.Forms.Label();
            this.lblSelectedPart = new System.Windows.Forms.Label();
            this.btnAddPart = new System.Windows.Forms.Button();
            this.btnCompleteOperation = new System.Windows.Forms.Button();
            this.btnAssignWorker = new System.Windows.Forms.Button();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.btnChangeRequest = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnEditPart = new System.Windows.Forms.Button();
            this.btnDeletePart = new System.Windows.Forms.Button();
            this.lblIndex = new System.Windows.Forms.Label();
            this.lblOrder = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblWorker = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvParts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOperations)).BeginInit();
            this.SuspendLayout();

            // 
            // lblIndex
            // 
            this.lblIndex.AutoSize = true;
            this.lblIndex.Location = new System.Drawing.Point(12, 15);
            this.lblIndex.Name = "lblIndex";
            this.lblIndex.Size = new System.Drawing.Size(55, 17);
            this.lblIndex.TabIndex = 0;
            this.lblIndex.Text = "Индекс:";

            // 
            // txtAssemblyIndex
            // 
            this.txtAssemblyIndex.Location = new System.Drawing.Point(80, 12);
            this.txtAssemblyIndex.Name = "txtAssemblyIndex";
            this.txtAssemblyIndex.ReadOnly = true;
            this.txtAssemblyIndex.Size = new System.Drawing.Size(150, 23);
            this.txtAssemblyIndex.TabIndex = 1;

            // 
            // lblOrder
            // 
            this.lblOrder.AutoSize = true;
            this.lblOrder.Location = new System.Drawing.Point(250, 15);
            this.lblOrder.Name = "lblOrder";
            this.lblOrder.Size = new System.Drawing.Size(48, 17);
            this.lblOrder.TabIndex = 2;
            this.lblOrder.Text = "Заказ:";

            // 
            // txtOrderNumber
            // 
            this.txtOrderNumber.Location = new System.Drawing.Point(310, 12);
            this.txtOrderNumber.Name = "txtOrderNumber";
            this.txtOrderNumber.ReadOnly = true;
            this.txtOrderNumber.Size = new System.Drawing.Size(150, 23);
            this.txtOrderNumber.TabIndex = 3;

            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(480, 15);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(52, 17);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Статус:";

            // 
            // txtStatus
            // 
            this.txtStatus.Location = new System.Drawing.Point(540, 12);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.ReadOnly = true;
            this.txtStatus.Size = new System.Drawing.Size(120, 23);
            this.txtStatus.TabIndex = 5;

            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.Location = new System.Drawing.Point(670, 10);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(100, 27);
            this.btnUpdateStatus.TabIndex = 6;
            this.btnUpdateStatus.Text = "Изменить статус";
            this.btnUpdateStatus.UseVisualStyleBackColor = true;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);

            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(12, 50);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(90, 17);
            this.lblDate.TabIndex = 7;
            this.lblDate.Text = "Дата выдачи:";

            // 
            // dtpIssueDate
            // 
            this.dtpIssueDate.Enabled = false;
            this.dtpIssueDate.Location = new System.Drawing.Point(110, 47);
            this.dtpIssueDate.Name = "dtpIssueDate";
            this.dtpIssueDate.Size = new System.Drawing.Size(150, 23);
            this.dtpIssueDate.TabIndex = 8;

            // 
            // lblWorker
            // 
            this.lblWorker.AutoSize = true;
            this.lblWorker.Location = new System.Drawing.Point(280, 50);
            this.lblWorker.Name = "lblWorker";
            this.lblWorker.Size = new System.Drawing.Size(81, 17);
            this.lblWorker.TabIndex = 9;
            this.lblWorker.Text = "Исполнитель:";

            // 
            // cmbWorker
            // 
            this.cmbWorker.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbWorker.Location = new System.Drawing.Point(370, 47);
            this.cmbWorker.Name = "cmbWorker";
            this.cmbWorker.Size = new System.Drawing.Size(180, 25);
            this.cmbWorker.TabIndex = 10;

            // 
            // btnAssignWorker
            // 
            this.btnAssignWorker.Location = new System.Drawing.Point(560, 45);
            this.btnAssignWorker.Name = "btnAssignWorker";
            this.btnAssignWorker.Size = new System.Drawing.Size(90, 27);
            this.btnAssignWorker.TabIndex = 11;
            this.btnAssignWorker.Text = "Назначить";
            this.btnAssignWorker.UseVisualStyleBackColor = true;
            this.btnAssignWorker.Click += new System.EventHandler(this.btnAssignWorker_Click);

            // 
            // lblAssemblyStatus
            // 
            this.lblAssemblyStatus.AutoSize = true;
            this.lblAssemblyStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAssemblyStatus.Location = new System.Drawing.Point(12, 85);
            this.lblAssemblyStatus.Name = "lblAssemblyStatus";
            this.lblAssemblyStatus.Size = new System.Drawing.Size(0, 19);
            this.lblAssemblyStatus.TabIndex = 12;

            // 
            // lblPartsCount
            // 
            this.lblPartsCount.AutoSize = true;
            this.lblPartsCount.Location = new System.Drawing.Point(12, 115);
            this.lblPartsCount.Name = "lblPartsCount";
            this.lblPartsCount.Size = new System.Drawing.Size(0, 17);
            this.lblPartsCount.TabIndex = 13;

            // 
            // btnAddPart
            // 
            this.btnAddPart.Location = new System.Drawing.Point(15, 140);
            this.btnAddPart.Name = "btnAddPart";
            this.btnAddPart.Size = new System.Drawing.Size(120, 30);
            this.btnAddPart.TabIndex = 14;
            this.btnAddPart.Text = "Добавить деталь";
            this.btnAddPart.UseVisualStyleBackColor = true;
            this.btnAddPart.Click += new System.EventHandler(this.btnAddPart_Click);

            // 
            // btnEditPart
            // 
            this.btnEditPart.Location = new System.Drawing.Point(145, 140);
            this.btnEditPart.Name = "btnEditPart";
            this.btnEditPart.Size = new System.Drawing.Size(110, 30);
            this.btnEditPart.TabIndex = 15;
            this.btnEditPart.Text = "Редактировать";
            this.btnEditPart.UseVisualStyleBackColor = true;
            this.btnEditPart.Click += new System.EventHandler(this.BtnEditPart_Click);

            // 
            // btnDeletePart
            // 
            this.btnDeletePart.Location = new System.Drawing.Point(265, 140);
            this.btnDeletePart.Name = "btnDeletePart";
            this.btnDeletePart.Size = new System.Drawing.Size(90, 30);
            this.btnDeletePart.TabIndex = 16;
            this.btnDeletePart.Text = "Удалить";
            this.btnDeletePart.UseVisualStyleBackColor = true;
            this.btnDeletePart.Click += new System.EventHandler(this.BtnDeletePart_Click);

            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(670, 140);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 17;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // 
            // dgvParts
            // 
            this.dgvParts.AllowUserToAddRows = false;
            this.dgvParts.AllowUserToDeleteRows = false;
            this.dgvParts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvParts.Location = new System.Drawing.Point(12, 180);
            this.dgvParts.Name = "dgvParts";
            this.dgvParts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvParts.Size = new System.Drawing.Size(760, 180);
            this.dgvParts.TabIndex = 18;
            this.dgvParts.SelectionChanged += new System.EventHandler(this.dgvParts_SelectionChanged);

            // 
            // lblSelectedPart
            // 
            this.lblSelectedPart.AutoSize = true;
            this.lblSelectedPart.Location = new System.Drawing.Point(12, 375);
            this.lblSelectedPart.Name = "lblSelectedPart";
            this.lblSelectedPart.Size = new System.Drawing.Size(0, 17);
            this.lblSelectedPart.TabIndex = 19;

            // 
            // cmbOperation
            // 
            this.cmbOperation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbOperation.Location = new System.Drawing.Point(12, 400);
            this.cmbOperation.Name = "cmbOperation";
            this.cmbOperation.Size = new System.Drawing.Size(300, 25);
            this.cmbOperation.TabIndex = 20;

            // 
            // btnCompleteOperation
            // 
            this.btnCompleteOperation.Location = new System.Drawing.Point(325, 398);
            this.btnCompleteOperation.Name = "btnCompleteOperation";
            this.btnCompleteOperation.Size = new System.Drawing.Size(150, 27);
            this.btnCompleteOperation.TabIndex = 21;
            this.btnCompleteOperation.Text = "Выполнить операцию";
            this.btnCompleteOperation.UseVisualStyleBackColor = true;
            this.btnCompleteOperation.Click += new System.EventHandler(this.btnCompleteOperation_Click);

            // 
            // btnChangeRequest
            // 
            this.btnChangeRequest.Location = new System.Drawing.Point(490, 398);
            this.btnChangeRequest.Name = "btnChangeRequest";
            this.btnChangeRequest.Size = new System.Drawing.Size(150, 27);
            this.btnChangeRequest.TabIndex = 22;
            this.btnChangeRequest.Text = "Запрос на изменение";
            this.btnChangeRequest.UseVisualStyleBackColor = true;
            this.btnChangeRequest.Click += new System.EventHandler(this.btnChangeRequest_Click);

            // 
            // dgvOperations
            // 
            this.dgvOperations.AllowUserToAddRows = false;
            this.dgvOperations.AllowUserToDeleteRows = false;
            this.dgvOperations.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvOperations.Location = new System.Drawing.Point(12, 440);
            this.dgvOperations.Name = "dgvOperations";
            this.dgvOperations.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOperations.Size = new System.Drawing.Size(760, 150);
            this.dgvOperations.TabIndex = 23;

            // 
            // AssemblyDetailForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 611);
            this.Controls.Add(this.dgvOperations);
            this.Controls.Add(this.btnChangeRequest);
            this.Controls.Add(this.btnCompleteOperation);
            this.Controls.Add(this.cmbOperation);
            this.Controls.Add(this.lblSelectedPart);
            this.Controls.Add(this.dgvParts);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnDeletePart);
            this.Controls.Add(this.btnEditPart);
            this.Controls.Add(this.btnAddPart);
            this.Controls.Add(this.lblPartsCount);
            this.Controls.Add(this.lblAssemblyStatus);
            this.Controls.Add(this.btnAssignWorker);
            this.Controls.Add(this.cmbWorker);
            this.Controls.Add(this.lblWorker);
            this.Controls.Add(this.dtpIssueDate);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.btnUpdateStatus);
            this.Controls.Add(this.txtStatus);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.txtOrderNumber);
            this.Controls.Add(this.lblOrder);
            this.Controls.Add(this.txtAssemblyIndex);
            this.Controls.Add(this.lblIndex);

            this.MinimumSize = new System.Drawing.Size(800, 650);
            this.Name = "AssemblyDetailForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AssemblyDetailForm";

            ((System.ComponentModel.ISupportInitialize)(this.dgvParts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOperations)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}