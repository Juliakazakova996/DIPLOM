namespace MasterAssemblySystem.UI.Forms
{
    partial class MainFormMaster
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvAssemblies;
        private System.Windows.Forms.DataGridView dgvWorkersSummary;
        private System.Windows.Forms.TextBox txtAssemblyIndex;
        private System.Windows.Forms.TextBox txtOrderNumber;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.CheckBox chkFilterDate;
        private System.Windows.Forms.Button btnAddAssembly;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnWorkers;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox grpFilters;
        private System.Windows.Forms.GroupBox grpAssemblies;
        private System.Windows.Forms.GroupBox grpWorkers;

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
            this.dgvAssemblies = new System.Windows.Forms.DataGridView();
            this.dgvWorkersSummary = new System.Windows.Forms.DataGridView();
            this.txtAssemblyIndex = new System.Windows.Forms.TextBox();
            this.txtOrderNumber = new System.Windows.Forms.TextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.chkFilterDate = new System.Windows.Forms.CheckBox();
            this.btnAddAssembly = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnWorkers = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblCount = new System.Windows.Forms.Label();
            this.panelTop = new System.Windows.Forms.Panel();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.grpAssemblies = new System.Windows.Forms.GroupBox();
            this.grpWorkers = new System.Windows.Forms.GroupBox();
            this.grpFilters = new System.Windows.Forms.GroupBox();

            ((System.ComponentModel.ISupportInitialize)(this.dgvAssemblies)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkersSummary)).BeginInit();
            this.panelTop.SuspendLayout();
            this.panelBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.grpAssemblies.SuspendLayout();
            this.grpWorkers.SuspendLayout();
            this.grpFilters.SuspendLayout();
            this.SuspendLayout();

            // panelTop - верхняя панель (синяя)
            this.panelTop.BackColor = System.Drawing.Color.Navy;
            this.panelTop.Controls.Add(this.lblStatus);
            this.panelTop.Controls.Add(this.btnRefresh);
            this.panelTop.Controls.Add(this.btnReports);
            this.panelTop.Controls.Add(this.btnWorkers);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1200, 60);
            this.panelTop.TabIndex = 0;

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Location = new System.Drawing.Point(20, 18);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(101, 25);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Мастер: ";

            // btnRefresh
            this.btnRefresh.BackColor = System.Drawing.Color.Green;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1070, 12);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 35);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Обновить";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            // btnReports
            this.btnReports.BackColor = System.Drawing.Color.DarkOrange;
            this.btnReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnReports.ForeColor = System.Drawing.Color.White;
            this.btnReports.Location = new System.Drawing.Point(812, 12);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(100, 35);
            this.btnReports.TabIndex = 2;
            this.btnReports.Text = "Отчёты";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);

            // btnWorkers
            this.btnWorkers.BackColor = System.Drawing.Color.SteelBlue;
            this.btnWorkers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWorkers.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnWorkers.ForeColor = System.Drawing.Color.White;
            this.btnWorkers.Location = new System.Drawing.Point(918, 12);
            this.btnWorkers.Name = "btnWorkers";
            this.btnWorkers.Size = new System.Drawing.Size(142, 35);
            this.btnWorkers.TabIndex = 3;
            this.btnWorkers.Text = "Сотрудники";
            this.btnWorkers.UseVisualStyleBackColor = false;
            this.btnWorkers.Click += new System.EventHandler(this.btnWorkers_Click);

            // grpFilters - панель фильтров (под верхней панелью)
            this.grpFilters.Controls.Add(this.txtAssemblyIndex);
            this.grpFilters.Controls.Add(this.txtOrderNumber);
            this.grpFilters.Controls.Add(this.cmbStatus);
            this.grpFilters.Controls.Add(this.chkFilterDate);
            this.grpFilters.Controls.Add(this.dtpDateFrom);
            this.grpFilters.Controls.Add(this.dtpDateTo);
            this.grpFilters.Controls.Add(this.btnReset);
            this.grpFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpFilters.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.grpFilters.Location = new System.Drawing.Point(0, 60);
            this.grpFilters.Name = "grpFilters";
            this.grpFilters.Size = new System.Drawing.Size(1200, 60);
            this.grpFilters.TabIndex = 1;
            this.grpFilters.TabStop = false;
            this.grpFilters.Text = "Фильтры";

            // txtAssemblyIndex
            this.txtAssemblyIndex.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtAssemblyIndex.Location = new System.Drawing.Point(10, 25);
            this.txtAssemblyIndex.Name = "txtAssemblyIndex";
            this.txtAssemblyIndex.Size = new System.Drawing.Size(150, 24);
            this.txtAssemblyIndex.TabIndex = 0;

            // txtOrderNumber
            this.txtOrderNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.txtOrderNumber.Location = new System.Drawing.Point(170, 25);
            this.txtOrderNumber.Name = "txtOrderNumber";
            this.txtOrderNumber.Size = new System.Drawing.Size(150, 24);
            this.txtOrderNumber.TabIndex = 1;

            // cmbStatus
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Все",
            "На комплектовке",
            "У слесаря",
            "В работе",
            "Готова к сдаче",
            "Сдана"});
            this.cmbStatus.Location = new System.Drawing.Point(330, 25);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(160, 26);
            this.cmbStatus.TabIndex = 2;

            // chkFilterDate
            this.chkFilterDate.AutoSize = true;
            this.chkFilterDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.chkFilterDate.Location = new System.Drawing.Point(500, 28);
            this.chkFilterDate.Name = "chkFilterDate";
            this.chkFilterDate.Size = new System.Drawing.Size(140, 22);
            this.chkFilterDate.TabIndex = 3;
            this.chkFilterDate.Text = "Фильтр по дате";
            this.chkFilterDate.UseVisualStyleBackColor = true;

            // dtpDateFrom
            this.dtpDateFrom.Enabled = false;
            this.dtpDateFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateFrom.Location = new System.Drawing.Point(650, 25);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.dtpDateFrom.Size = new System.Drawing.Size(120, 24);
            this.dtpDateFrom.TabIndex = 4;

            // dtpDateTo
            this.dtpDateTo.Enabled = false;
            this.dtpDateTo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateTo.Location = new System.Drawing.Point(780, 25);
            this.dtpDateTo.Name = "dtpDateTo";
            this.dtpDateTo.Size = new System.Drawing.Size(120, 24);
            this.dtpDateTo.TabIndex = 5;

            // btnReset
            this.btnReset.BackColor = System.Drawing.Color.Navy;
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(920, 22);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(100, 30);
            this.btnReset.TabIndex = 6;
            this.btnReset.Text = "Сброс";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            // splitContainer1 - контейнер с таблицами (под фильтрами)
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 120);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;

            // splitContainer1.Panel1
            this.splitContainer1.Panel1.Controls.Add(this.grpAssemblies);

            // splitContainer1.Panel2
            this.splitContainer1.Panel2.Controls.Add(this.grpWorkers);

            this.splitContainer1.Size = new System.Drawing.Size(1200, 540);
            this.splitContainer1.SplitterDistance = 320;
            this.splitContainer1.TabIndex = 2;

            // grpAssemblies
            this.grpAssemblies.Controls.Add(this.dgvAssemblies);
            this.grpAssemblies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpAssemblies.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.grpAssemblies.Location = new System.Drawing.Point(0, 0);
            this.grpAssemblies.Name = "grpAssemblies";
            this.grpAssemblies.Size = new System.Drawing.Size(1200, 320);
            this.grpAssemblies.TabIndex = 0;
            this.grpAssemblies.TabStop = false;
            this.grpAssemblies.Text = "Список сборок";

            // dgvAssemblies
            this.dgvAssemblies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAssemblies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAssemblies.Location = new System.Drawing.Point(3, 22);
            this.dgvAssemblies.Name = "dgvAssemblies";
            this.dgvAssemblies.RowHeadersWidth = 51;
            this.dgvAssemblies.RowTemplate.Height = 24;
            this.dgvAssemblies.Size = new System.Drawing.Size(1194, 295);
            this.dgvAssemblies.TabIndex = 0;
            this.dgvAssemblies.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAssemblies_CellDoubleClick);

            // grpWorkers
            this.grpWorkers.Controls.Add(this.dgvWorkersSummary);
            this.grpWorkers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpWorkers.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.grpWorkers.Location = new System.Drawing.Point(0, 0);
            this.grpWorkers.Name = "grpWorkers";
            this.grpWorkers.Size = new System.Drawing.Size(1200, 216);
            this.grpWorkers.TabIndex = 0;
            this.grpWorkers.TabStop = false;
            this.grpWorkers.Text = "Активные сотрудники";

            // dgvWorkersSummary
            this.dgvWorkersSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWorkersSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvWorkersSummary.Location = new System.Drawing.Point(3, 22);
            this.dgvWorkersSummary.Name = "dgvWorkersSummary";
            this.dgvWorkersSummary.RowHeadersWidth = 51;
            this.dgvWorkersSummary.RowTemplate.Height = 24;
            this.dgvWorkersSummary.Size = new System.Drawing.Size(1194, 191);
            this.dgvWorkersSummary.TabIndex = 0;

            // panelBottom - нижняя панель
            this.panelBottom.BackColor = System.Drawing.Color.LightGray;
            this.panelBottom.Controls.Add(this.lblCount);
            this.panelBottom.Controls.Add(this.btnAddAssembly);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 660);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1200, 40);
            this.panelBottom.TabIndex = 3;

            // lblCount
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblCount.Location = new System.Drawing.Point(20, 10);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(166, 20);
            this.lblCount.TabIndex = 0;
            this.lblCount.Text = "Найдено сборок: 0";

            // btnAddAssembly
            this.btnAddAssembly.BackColor = System.Drawing.Color.LimeGreen;
            this.btnAddAssembly.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddAssembly.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddAssembly.ForeColor = System.Drawing.Color.White;
            this.btnAddAssembly.Location = new System.Drawing.Point(1050, 5);
            this.btnAddAssembly.Name = "btnAddAssembly";
            this.btnAddAssembly.Size = new System.Drawing.Size(130, 30);
            this.btnAddAssembly.TabIndex = 1;
            this.btnAddAssembly.Text = "+ Добавить сборку";
            this.btnAddAssembly.UseVisualStyleBackColor = false;
            this.btnAddAssembly.Click += new System.EventHandler(this.btnAddAssembly_Click);

            // MainFormMaster
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.grpFilters);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelBottom);
            this.Name = "MainFormMaster";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Мастерская - Панель мастера";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;

            ((System.ComponentModel.ISupportInitialize)(this.dgvAssemblies)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkersSummary)).EndInit();
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.grpAssemblies.ResumeLayout(false);
            this.grpWorkers.ResumeLayout(false);
            this.grpFilters.ResumeLayout(false);
            this.grpFilters.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}