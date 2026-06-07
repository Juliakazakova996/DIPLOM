namespace MasterAssemblySystem.UI.Forms
{
    partial class MainFormAdmin
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageWorkers;
        private System.Windows.Forms.TabPage tabPageParts;
        private System.Windows.Forms.TabPage tabPageOperations;
        private System.Windows.Forms.TabPage tabPageRequests;
        private System.Windows.Forms.DataGridView dgvWorkers;
        private System.Windows.Forms.DataGridView dgvParts;
        private System.Windows.Forms.DataGridView dgvOperations;
        private System.Windows.Forms.DataGridView dgvChangeRequests;
        private System.Windows.Forms.Button btnAddWorker;
        private System.Windows.Forms.Button btnEditWorker;
        private System.Windows.Forms.Button btnDeleteWorker;
        private System.Windows.Forms.Button btnAddPart;
        private System.Windows.Forms.Button btnEditPart;
        private System.Windows.Forms.Button btnDeletePart;
        private System.Windows.Forms.Button btnAddOperation;
        private System.Windows.Forms.Button btnEditOperation;
        private System.Windows.Forms.Button btnDeleteOperation;
        private System.Windows.Forms.Button btnApproveRequest;
        private System.Windows.Forms.Button btnRejectRequest;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblWorkersCount;
        private System.Windows.Forms.Label lblPartsCount;
        private System.Windows.Forms.Label lblOperationsCount;
        private System.Windows.Forms.Label lblRequestsCount;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.GroupBox grpWorkers;
        private System.Windows.Forms.GroupBox grpParts;
        private System.Windows.Forms.GroupBox grpOperations;
        private System.Windows.Forms.GroupBox grpRequests;
        private System.Windows.Forms.Panel panelWorkersButtons;
        private System.Windows.Forms.Panel panelPartsButtons;
        private System.Windows.Forms.Panel panelOperationsButtons;
        private System.Windows.Forms.Panel panelRequestsButtons;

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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageWorkers = new System.Windows.Forms.TabPage();
            this.grpWorkers = new System.Windows.Forms.GroupBox();
            this.dgvWorkers = new System.Windows.Forms.DataGridView();
            this.panelWorkersButtons = new System.Windows.Forms.Panel();
            this.btnAddWorker = new System.Windows.Forms.Button();
            this.btnEditWorker = new System.Windows.Forms.Button();
            this.btnDeleteWorker = new System.Windows.Forms.Button();
            this.tabPageParts = new System.Windows.Forms.TabPage();
            this.grpParts = new System.Windows.Forms.GroupBox();
            this.dgvParts = new System.Windows.Forms.DataGridView();
            this.panelPartsButtons = new System.Windows.Forms.Panel();
            this.btnAddPart = new System.Windows.Forms.Button();
            this.btnEditPart = new System.Windows.Forms.Button();
            this.btnDeletePart = new System.Windows.Forms.Button();
            this.tabPageOperations = new System.Windows.Forms.TabPage();
            this.grpOperations = new System.Windows.Forms.GroupBox();
            this.dgvOperations = new System.Windows.Forms.DataGridView();
            this.panelOperationsButtons = new System.Windows.Forms.Panel();
            this.btnAddOperation = new System.Windows.Forms.Button();
            this.btnEditOperation = new System.Windows.Forms.Button();
            this.btnDeleteOperation = new System.Windows.Forms.Button();
            this.tabPageRequests = new System.Windows.Forms.TabPage();
            this.grpRequests = new System.Windows.Forms.GroupBox();
            this.dgvChangeRequests = new System.Windows.Forms.DataGridView();
            this.panelRequestsButtons = new System.Windows.Forms.Panel();
            this.btnApproveRequest = new System.Windows.Forms.Button();
            this.btnRejectRequest = new System.Windows.Forms.Button();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblWorkersCount = new System.Windows.Forms.Label();
            this.lblPartsCount = new System.Windows.Forms.Label();
            this.lblOperationsCount = new System.Windows.Forms.Label();
            this.lblRequestsCount = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPageWorkers.SuspendLayout();
            this.grpWorkers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkers)).BeginInit();
            this.panelWorkersButtons.SuspendLayout();
            this.tabPageParts.SuspendLayout();
            this.grpParts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvParts)).BeginInit();
            this.panelPartsButtons.SuspendLayout();
            this.tabPageOperations.SuspendLayout();
            this.grpOperations.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOperations)).BeginInit();
            this.panelOperationsButtons.SuspendLayout();
            this.tabPageRequests.SuspendLayout();
            this.grpRequests.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChangeRequests)).BeginInit();
            this.panelRequestsButtons.SuspendLayout();
            this.panelTop.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPageWorkers);
            this.tabControl1.Controls.Add(this.tabPageParts);
            this.tabControl1.Controls.Add(this.tabPageOperations);
            this.tabControl1.Controls.Add(this.tabPageRequests);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.tabControl1.Location = new System.Drawing.Point(0, 60);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1200, 600);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageWorkers
            // 
            this.tabPageWorkers.Controls.Add(this.grpWorkers);
            this.tabPageWorkers.Location = new System.Drawing.Point(4, 29);
            this.tabPageWorkers.Name = "tabPageWorkers";
            this.tabPageWorkers.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageWorkers.Size = new System.Drawing.Size(1192, 567);
            this.tabPageWorkers.TabIndex = 0;
            this.tabPageWorkers.Text = "👥 Сотрудники";
            // 
            // grpWorkers
            // 
            this.grpWorkers.Controls.Add(this.dgvWorkers);
            this.grpWorkers.Controls.Add(this.panelWorkersButtons);
            this.grpWorkers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpWorkers.Location = new System.Drawing.Point(3, 3);
            this.grpWorkers.Name = "grpWorkers";
            this.grpWorkers.Size = new System.Drawing.Size(1186, 561);
            this.grpWorkers.TabIndex = 0;
            this.grpWorkers.TabStop = false;
            this.grpWorkers.Text = "Управление сотрудниками";
            // 
            // dgvWorkers
            // 
            this.dgvWorkers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWorkers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvWorkers.Location = new System.Drawing.Point(3, 58);
            this.dgvWorkers.Name = "dgvWorkers";
            this.dgvWorkers.RowHeadersWidth = 51;
            this.dgvWorkers.Size = new System.Drawing.Size(1180, 500);
            this.dgvWorkers.TabIndex = 0;
            // 
            // panelWorkersButtons
            // 
            this.panelWorkersButtons.Controls.Add(this.btnAddWorker);
            this.panelWorkersButtons.Controls.Add(this.btnEditWorker);
            this.panelWorkersButtons.Controls.Add(this.btnDeleteWorker);
            this.panelWorkersButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelWorkersButtons.Location = new System.Drawing.Point(3, 22);
            this.panelWorkersButtons.Name = "panelWorkersButtons";
            this.panelWorkersButtons.Size = new System.Drawing.Size(1180, 36);
            this.panelWorkersButtons.TabIndex = 1;
            // 
            // btnAddWorker
            // 
            this.btnAddWorker.BackColor = System.Drawing.Color.LimeGreen;
            this.btnAddWorker.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddWorker.ForeColor = System.Drawing.Color.White;
            this.btnAddWorker.Location = new System.Drawing.Point(6, 5);
            this.btnAddWorker.Name = "btnAddWorker";
            this.btnAddWorker.Size = new System.Drawing.Size(120, 28);
            this.btnAddWorker.TabIndex = 0;
            this.btnAddWorker.Text = "+ Добавить";
            this.btnAddWorker.UseVisualStyleBackColor = false;
            this.btnAddWorker.Click += new System.EventHandler(this.btnAddWorker_Click);
            // 
            // btnEditWorker
            // 
            this.btnEditWorker.BackColor = System.Drawing.Color.SteelBlue;
            this.btnEditWorker.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditWorker.ForeColor = System.Drawing.Color.White;
            this.btnEditWorker.Location = new System.Drawing.Point(132, 5);
            this.btnEditWorker.Name = "btnEditWorker";
            this.btnEditWorker.Size = new System.Drawing.Size(187, 28);
            this.btnEditWorker.TabIndex = 1;
            this.btnEditWorker.Text = "✎ Редактировать";
            this.btnEditWorker.UseVisualStyleBackColor = false;
            this.btnEditWorker.Click += new System.EventHandler(this.btnEditWorker_Click);
            // 
            // btnDeleteWorker
            // 
            this.btnDeleteWorker.BackColor = System.Drawing.Color.DarkRed;
            this.btnDeleteWorker.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteWorker.ForeColor = System.Drawing.Color.White;
            this.btnDeleteWorker.Location = new System.Drawing.Point(325, 5);
            this.btnDeleteWorker.Name = "btnDeleteWorker";
            this.btnDeleteWorker.Size = new System.Drawing.Size(120, 28);
            this.btnDeleteWorker.TabIndex = 2;
            this.btnDeleteWorker.Text = "✖ Уволить";
            this.btnDeleteWorker.UseVisualStyleBackColor = false;
            this.btnDeleteWorker.Click += new System.EventHandler(this.btnDeleteWorker_Click);
            // 
            // tabPageParts
            // 
            this.tabPageParts.Controls.Add(this.grpParts);
            this.tabPageParts.Location = new System.Drawing.Point(4, 29);
            this.tabPageParts.Name = "tabPageParts";
            this.tabPageParts.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageParts.Size = new System.Drawing.Size(1192, 567);
            this.tabPageParts.TabIndex = 1;
            this.tabPageParts.Text = "🔩 Детали";
            // 
            // grpParts
            // 
            this.grpParts.Controls.Add(this.dgvParts);
            this.grpParts.Controls.Add(this.panelPartsButtons);
            this.grpParts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpParts.Location = new System.Drawing.Point(3, 3);
            this.grpParts.Name = "grpParts";
            this.grpParts.Size = new System.Drawing.Size(1186, 561);
            this.grpParts.TabIndex = 0;
            this.grpParts.TabStop = false;
            this.grpParts.Text = "Управление деталями";
            // 
            // dgvParts
            // 
            this.dgvParts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvParts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvParts.Location = new System.Drawing.Point(3, 58);
            this.dgvParts.Name = "dgvParts";
            this.dgvParts.RowHeadersWidth = 51;
            this.dgvParts.Size = new System.Drawing.Size(1180, 500);
            this.dgvParts.TabIndex = 0;
            // 
            // panelPartsButtons
            // 
            this.panelPartsButtons.Controls.Add(this.btnAddPart);
            this.panelPartsButtons.Controls.Add(this.btnEditPart);
            this.panelPartsButtons.Controls.Add(this.btnDeletePart);
            this.panelPartsButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelPartsButtons.Location = new System.Drawing.Point(3, 22);
            this.panelPartsButtons.Name = "panelPartsButtons";
            this.panelPartsButtons.Size = new System.Drawing.Size(1180, 36);
            this.panelPartsButtons.TabIndex = 1;
            // 
            // btnAddPart
            // 
            this.btnAddPart.BackColor = System.Drawing.Color.LimeGreen;
            this.btnAddPart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPart.ForeColor = System.Drawing.Color.White;
            this.btnAddPart.Location = new System.Drawing.Point(6, 5);
            this.btnAddPart.Name = "btnAddPart";
            this.btnAddPart.Size = new System.Drawing.Size(120, 28);
            this.btnAddPart.TabIndex = 0;
            this.btnAddPart.Text = "+ Добавить";
            this.btnAddPart.UseVisualStyleBackColor = false;
            this.btnAddPart.Click += new System.EventHandler(this.btnAddPart_Click);
            // 
            // btnEditPart
            // 
            this.btnEditPart.BackColor = System.Drawing.Color.SteelBlue;
            this.btnEditPart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditPart.ForeColor = System.Drawing.Color.White;
            this.btnEditPart.Location = new System.Drawing.Point(132, 5);
            this.btnEditPart.Name = "btnEditPart";
            this.btnEditPart.Size = new System.Drawing.Size(216, 28);
            this.btnEditPart.TabIndex = 1;
            this.btnEditPart.Text = "✎ Редактировать";
            this.btnEditPart.UseVisualStyleBackColor = false;
            this.btnEditPart.Click += new System.EventHandler(this.btnEditPart_Click);
            // 
            // btnDeletePart
            // 
            this.btnDeletePart.BackColor = System.Drawing.Color.DarkRed;
            this.btnDeletePart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletePart.ForeColor = System.Drawing.Color.White;
            this.btnDeletePart.Location = new System.Drawing.Point(354, 5);
            this.btnDeletePart.Name = "btnDeletePart";
            this.btnDeletePart.Size = new System.Drawing.Size(120, 28);
            this.btnDeletePart.TabIndex = 2;
            this.btnDeletePart.Text = "✖ Удалить";
            this.btnDeletePart.UseVisualStyleBackColor = false;
            this.btnDeletePart.Click += new System.EventHandler(this.btnDeletePart_Click);
            // 
            // tabPageOperations
            // 
            this.tabPageOperations.Controls.Add(this.grpOperations);
            this.tabPageOperations.Location = new System.Drawing.Point(4, 29);
            this.tabPageOperations.Name = "tabPageOperations";
            this.tabPageOperations.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageOperations.Size = new System.Drawing.Size(1192, 567);
            this.tabPageOperations.TabIndex = 2;
            this.tabPageOperations.Text = "⚙ Операции";
            // 
            // grpOperations
            // 
            this.grpOperations.Controls.Add(this.dgvOperations);
            this.grpOperations.Controls.Add(this.panelOperationsButtons);
            this.grpOperations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpOperations.Location = new System.Drawing.Point(3, 3);
            this.grpOperations.Name = "grpOperations";
            this.grpOperations.Size = new System.Drawing.Size(1186, 561);
            this.grpOperations.TabIndex = 0;
            this.grpOperations.TabStop = false;
            this.grpOperations.Text = "Управление операциями";
            // 
            // dgvOperations
            // 
            this.dgvOperations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOperations.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOperations.Location = new System.Drawing.Point(3, 58);
            this.dgvOperations.Name = "dgvOperations";
            this.dgvOperations.RowHeadersWidth = 51;
            this.dgvOperations.Size = new System.Drawing.Size(1180, 500);
            this.dgvOperations.TabIndex = 0;
            // 
            // panelOperationsButtons
            // 
            this.panelOperationsButtons.Controls.Add(this.btnAddOperation);
            this.panelOperationsButtons.Controls.Add(this.btnEditOperation);
            this.panelOperationsButtons.Controls.Add(this.btnDeleteOperation);
            this.panelOperationsButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelOperationsButtons.Location = new System.Drawing.Point(3, 22);
            this.panelOperationsButtons.Name = "panelOperationsButtons";
            this.panelOperationsButtons.Size = new System.Drawing.Size(1180, 36);
            this.panelOperationsButtons.TabIndex = 1;
            // 
            // btnAddOperation
            // 
            this.btnAddOperation.BackColor = System.Drawing.Color.LimeGreen;
            this.btnAddOperation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddOperation.ForeColor = System.Drawing.Color.White;
            this.btnAddOperation.Location = new System.Drawing.Point(6, 5);
            this.btnAddOperation.Name = "btnAddOperation";
            this.btnAddOperation.Size = new System.Drawing.Size(120, 28);
            this.btnAddOperation.TabIndex = 0;
            this.btnAddOperation.Text = "+ Добавить";
            this.btnAddOperation.UseVisualStyleBackColor = false;
            this.btnAddOperation.Click += new System.EventHandler(this.btnAddOperation_Click);
            // 
            // btnEditOperation
            // 
            this.btnEditOperation.BackColor = System.Drawing.Color.SteelBlue;
            this.btnEditOperation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditOperation.ForeColor = System.Drawing.Color.White;
            this.btnEditOperation.Location = new System.Drawing.Point(132, 5);
            this.btnEditOperation.Name = "btnEditOperation";
            this.btnEditOperation.Size = new System.Drawing.Size(222, 28);
            this.btnEditOperation.TabIndex = 1;
            this.btnEditOperation.Text = "✎ Редактировать";
            this.btnEditOperation.UseVisualStyleBackColor = false;
            this.btnEditOperation.Click += new System.EventHandler(this.btnEditOperation_Click);
            // 
            // btnDeleteOperation
            // 
            this.btnDeleteOperation.BackColor = System.Drawing.Color.DarkRed;
            this.btnDeleteOperation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteOperation.ForeColor = System.Drawing.Color.White;
            this.btnDeleteOperation.Location = new System.Drawing.Point(360, 5);
            this.btnDeleteOperation.Name = "btnDeleteOperation";
            this.btnDeleteOperation.Size = new System.Drawing.Size(120, 28);
            this.btnDeleteOperation.TabIndex = 2;
            this.btnDeleteOperation.Text = "✖ Удалить";
            this.btnDeleteOperation.UseVisualStyleBackColor = false;
            this.btnDeleteOperation.Click += new System.EventHandler(this.btnDeleteOperation_Click);
            // 
            // tabPageRequests
            // 
            this.tabPageRequests.Controls.Add(this.grpRequests);
            this.tabPageRequests.Location = new System.Drawing.Point(4, 29);
            this.tabPageRequests.Name = "tabPageRequests";
            this.tabPageRequests.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageRequests.Size = new System.Drawing.Size(1192, 567);
            this.tabPageRequests.TabIndex = 3;
            this.tabPageRequests.Text = "📋 Запросы";
            // 
            // grpRequests
            // 
            this.grpRequests.Controls.Add(this.dgvChangeRequests);
            this.grpRequests.Controls.Add(this.panelRequestsButtons);
            this.grpRequests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpRequests.Location = new System.Drawing.Point(3, 3);
            this.grpRequests.Name = "grpRequests";
            this.grpRequests.Size = new System.Drawing.Size(1186, 561);
            this.grpRequests.TabIndex = 0;
            this.grpRequests.TabStop = false;
            this.grpRequests.Text = "Запросы на изменение норм времени";
            // 
            // dgvChangeRequests
            // 
            this.dgvChangeRequests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvChangeRequests.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvChangeRequests.Location = new System.Drawing.Point(3, 58);
            this.dgvChangeRequests.Name = "dgvChangeRequests";
            this.dgvChangeRequests.RowHeadersWidth = 51;
            this.dgvChangeRequests.Size = new System.Drawing.Size(1180, 500);
            this.dgvChangeRequests.TabIndex = 0;
            // 
            // panelRequestsButtons
            // 
            this.panelRequestsButtons.Controls.Add(this.btnApproveRequest);
            this.panelRequestsButtons.Controls.Add(this.btnRejectRequest);
            this.panelRequestsButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelRequestsButtons.Location = new System.Drawing.Point(3, 22);
            this.panelRequestsButtons.Name = "panelRequestsButtons";
            this.panelRequestsButtons.Size = new System.Drawing.Size(1180, 36);
            this.panelRequestsButtons.TabIndex = 1;
            // 
            // btnApproveRequest
            // 
            this.btnApproveRequest.BackColor = System.Drawing.Color.LimeGreen;
            this.btnApproveRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApproveRequest.ForeColor = System.Drawing.Color.White;
            this.btnApproveRequest.Location = new System.Drawing.Point(6, 5);
            this.btnApproveRequest.Name = "btnApproveRequest";
            this.btnApproveRequest.Size = new System.Drawing.Size(150, 28);
            this.btnApproveRequest.TabIndex = 0;
            this.btnApproveRequest.Text = "✓ Одобрить";
            this.btnApproveRequest.UseVisualStyleBackColor = false;
            this.btnApproveRequest.Click += new System.EventHandler(this.btnApproveRequest_Click);
            // 
            // btnRejectRequest
            // 
            this.btnRejectRequest.BackColor = System.Drawing.Color.DarkRed;
            this.btnRejectRequest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejectRequest.ForeColor = System.Drawing.Color.White;
            this.btnRejectRequest.Location = new System.Drawing.Point(162, 5);
            this.btnRejectRequest.Name = "btnRejectRequest";
            this.btnRejectRequest.Size = new System.Drawing.Size(150, 28);
            this.btnRejectRequest.TabIndex = 1;
            this.btnRejectRequest.Text = "✗ Отклонить";
            this.btnRejectRequest.UseVisualStyleBackColor = false;
            this.btnRejectRequest.Click += new System.EventHandler(this.btnRejectRequest_Click);
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.Navy;
            this.panelTop.Controls.Add(this.lblStatus);
            this.panelTop.Controls.Add(this.btnRefresh);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1200, 60);
            this.panelTop.TabIndex = 1;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Location = new System.Drawing.Point(20, 18);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(190, 25);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "Администратор: ";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.Green;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1070, 15);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 35);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Обновить всё";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // panelBottom
            // 
            this.panelBottom.BackColor = System.Drawing.Color.LightGray;
            this.panelBottom.Controls.Add(this.lblWorkersCount);
            this.panelBottom.Controls.Add(this.lblPartsCount);
            this.panelBottom.Controls.Add(this.lblOperationsCount);
            this.panelBottom.Controls.Add(this.lblRequestsCount);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 660);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(1200, 30);
            this.panelBottom.TabIndex = 2;
            // 
            // lblWorkersCount
            // 
            this.lblWorkersCount.AutoSize = true;
            this.lblWorkersCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblWorkersCount.Location = new System.Drawing.Point(20, 6);
            this.lblWorkersCount.Name = "lblWorkersCount";
            this.lblWorkersCount.Size = new System.Drawing.Size(107, 18);
            this.lblWorkersCount.TabIndex = 0;
            this.lblWorkersCount.Text = "Сотрудники: 0";
            // 
            // lblPartsCount
            // 
            this.lblPartsCount.AutoSize = true;
            this.lblPartsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblPartsCount.Location = new System.Drawing.Point(320, 6);
            this.lblPartsCount.Name = "lblPartsCount";
            this.lblPartsCount.Size = new System.Drawing.Size(76, 18);
            this.lblPartsCount.TabIndex = 1;
            this.lblPartsCount.Text = "Детали: 0";
            // 
            // lblOperationsCount
            // 
            this.lblOperationsCount.AutoSize = true;
            this.lblOperationsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblOperationsCount.Location = new System.Drawing.Point(620, 6);
            this.lblOperationsCount.Name = "lblOperationsCount";
            this.lblOperationsCount.Size = new System.Drawing.Size(92, 18);
            this.lblOperationsCount.TabIndex = 2;
            this.lblOperationsCount.Text = "Операции: 0";
            // 
            // lblRequestsCount
            // 
            this.lblRequestsCount.AutoSize = true;
            this.lblRequestsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblRequestsCount.Location = new System.Drawing.Point(920, 6);
            this.lblRequestsCount.Name = "lblRequestsCount";
            this.lblRequestsCount.Size = new System.Drawing.Size(86, 18);
            this.lblRequestsCount.TabIndex = 3;
            this.lblRequestsCount.Text = "Запросы: 0";
            // 
            // MainFormAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 690);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelBottom);
            this.Name = "MainFormAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Мастерская - Панель администратора";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.tabControl1.ResumeLayout(false);
            this.tabPageWorkers.ResumeLayout(false);
            this.grpWorkers.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkers)).EndInit();
            this.panelWorkersButtons.ResumeLayout(false);
            this.tabPageParts.ResumeLayout(false);
            this.grpParts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvParts)).EndInit();
            this.panelPartsButtons.ResumeLayout(false);
            this.tabPageOperations.ResumeLayout(false);
            this.grpOperations.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOperations)).EndInit();
            this.panelOperationsButtons.ResumeLayout(false);
            this.tabPageRequests.ResumeLayout(false);
            this.grpRequests.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvChangeRequests)).EndInit();
            this.panelRequestsButtons.ResumeLayout(false);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}