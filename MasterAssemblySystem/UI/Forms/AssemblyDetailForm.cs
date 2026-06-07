using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MasterAssemblySystem.BLL.Services;

namespace MasterAssemblySystem.UI.Forms
{
    public partial class AssemblyDetailForm : Form
    {
        private int _assemblyId;
        private string _assemblyIndex;
        private int _userId;
        private AssemblyService _assemblyService;
        private WorkerService _workerService;
        private PartService _partService;
        private ChangeRequestService _changeRequestService;
        private DataTable _partsTable;
        private DataTable _operationsTable;
        private int _selectedPartId;
        private bool _isLoading = false;

        public AssemblyDetailForm(int assemblyId, string assemblyIndex, int userId)
        {
            InitializeComponent();
            _assemblyId = assemblyId;
            _assemblyIndex = assemblyIndex;
            _userId = userId;
            _assemblyService = new AssemblyService();
            _workerService = new WorkerService();
            _partService = new PartService();
            _changeRequestService = new ChangeRequestService();

            this.Text = $"Сборка: {_assemblyIndex}";

            SetupDataGridViews();
            LoadWorkers();
            LoadAssemblyInfo();
            LoadParts();

            // Включаем все кнопки принудительно (для тестирования)
            EnableAllButtons();

            // Автоматически выбираем первую деталь, если она есть
            SelectFirstPartIfAvailable();
        }

        // Метод для принудительного включения всех кнопок
        private void EnableAllButtons()
        {
            btnAddPart.Enabled = true;
            btnEditPart.Enabled = true;
            btnDeletePart.Enabled = true;
            btnCompleteOperation.Enabled = true;
            btnAssignWorker.Enabled = true;
            btnUpdateStatus.Enabled = true;
            btnChangeRequest.Enabled = true;
            btnRefresh.Enabled = true;
            cmbOperation.Enabled = true;
            cmbWorker.Enabled = true;
        }

        private void SetupDataGridViews()
        {
            dgvParts.AllowUserToAddRows = false;
            dgvParts.AllowUserToDeleteRows = false;
            dgvParts.ReadOnly = false;
            dgvParts.EditMode = DataGridViewEditMode.EditOnEnter;

            dgvOperations.AllowUserToAddRows = false;
            dgvOperations.AllowUserToDeleteRows = false;
            dgvOperations.ReadOnly = true;

            dgvParts.DataError += (s, e) => e.ThrowException = false;
            dgvOperations.DataError += (s, e) => e.ThrowException = false;

            dgvParts.CellEndEdit += DgvParts_CellEndEdit;
        }

        private void SelectFirstPartIfAvailable()
        {
            if (dgvParts.Rows.Count > 0)
            {
                dgvParts.ClearSelection();
                dgvParts.Rows[0].Selected = true;
                _selectedPartId = Convert.ToInt32(dgvParts.Rows[0].Cells["part_id"].Value);
                string partName = dgvParts.Rows[0].Cells["part_name"].Value.ToString();
                lblSelectedPart.Text = $"Выбрана деталь: {partName}";
                LoadTechRoute();
                LoadPendingOperations();
            }
            else
            {
                lblSelectedPart.Text = "Нет деталей в сборке";
                dgvOperations.DataSource = null;
                cmbOperation.DataSource = null;
            }
        }

        private void LoadWorkers()
        {
            try
            {
                DataTable workers = _workerService.GetActiveWorkers();
                cmbWorker.DisplayMember = "fio";
                cmbWorker.ValueMember = "worker_id";
                cmbWorker.DataSource = workers;

                if (cmbWorker.Items.Count > 0)
                    cmbWorker.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки рабочих: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAssemblyInfo()
        {
            try
            {
                DataTable dt = _assemblyService.GetAllAssemblies();
                DataRow[] rows = dt.Select($"assembly_id = {_assemblyId}");
                if (rows.Length > 0)
                {
                    txtAssemblyIndex.Text = rows[0]["assembly_index"].ToString();
                    txtOrderNumber.Text = rows[0]["order_number"].ToString();
                    txtStatus.Text = rows[0]["status"].ToString();
                    dtpIssueDate.Value = Convert.ToDateTime(rows[0]["issue_date"]);

                    if (rows[0]["worker_id"] != DBNull.Value && cmbWorker.Items.Count > 0)
                    {
                        try
                        {
                            cmbWorker.SelectedValue = Convert.ToInt32(rows[0]["worker_id"]);
                        }
                        catch { }
                    }

                    lblAssemblyStatus.Text = $"Статус сборки: {txtStatus.Text}";

                    if (txtStatus.Text == "Сдана")
                        lblAssemblyStatus.ForeColor = Color.Green;
                    else if (txtStatus.Text == "В работе")
                        lblAssemblyStatus.ForeColor = Color.Orange;
                    else if (txtStatus.Text == "На комплектовке")
                        lblAssemblyStatus.ForeColor = Color.Gray;
                    else
                        lblAssemblyStatus.ForeColor = Color.Blue;

                    // Раскомментируйте, если нужно блокировать кнопки для сданных сборок
                    /*
                    bool isCompleted = txtStatus.Text == "Сдана";
                    btnAddPart.Enabled = !isCompleted;
                    btnEditPart.Enabled = !isCompleted;
                    btnDeletePart.Enabled = !isCompleted;
                    btnCompleteOperation.Enabled = !isCompleted;
                    btnAssignWorker.Enabled = !isCompleted;
                    dgvParts.ReadOnly = isCompleted;
                    cmbOperation.Enabled = !isCompleted;
                    */
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки информации о сборке: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadParts()
        {
            try
            {
                _isLoading = true;
                _partsTable = _assemblyService.GetAssemblyParts(_assemblyId);
                dgvParts.DataSource = _partsTable;

                ConfigurePartsColumns();

                lblPartsCount.Text = $"Деталей в сборке: {_partsTable.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки деталей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void ConfigurePartsColumns()
        {
            if (dgvParts.Columns.Contains("id"))
                dgvParts.Columns["id"].Visible = false;
            if (dgvParts.Columns.Contains("part_id"))
                dgvParts.Columns["part_id"].Visible = false;
            if (dgvParts.Columns.Contains("assembly_id"))
                dgvParts.Columns["assembly_id"].Visible = false;

            if (dgvParts.Columns.Contains("part_number"))
            {
                dgvParts.Columns["part_number"].HeaderText = "Номер детали";
                dgvParts.Columns["part_number"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvParts.Columns["part_number"].FillWeight = 20;
            }

            if (dgvParts.Columns.Contains("part_name"))
            {
                dgvParts.Columns["part_name"].HeaderText = "Наименование";
                dgvParts.Columns["part_name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvParts.Columns["part_name"].FillWeight = 35;
            }

            if (dgvParts.Columns.Contains("material"))
            {
                dgvParts.Columns["material"].HeaderText = "Материал";
                dgvParts.Columns["material"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvParts.Columns["material"].FillWeight = 25;
            }

            if (dgvParts.Columns.Contains("required_quantity"))
            {
                dgvParts.Columns["required_quantity"].HeaderText = "Количество";
                dgvParts.Columns["required_quantity"].ReadOnly = false;
                dgvParts.Columns["required_quantity"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvParts.Columns["required_quantity"].FillWeight = 20;
                dgvParts.Columns["required_quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        private void DgvParts_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (_isLoading) return;

            if (e.RowIndex >= 0 && dgvParts.Columns[e.ColumnIndex].Name == "required_quantity")
            {
                var row = dgvParts.Rows[e.RowIndex];
                int partId = Convert.ToInt32(row.Cells["part_id"].Value);
                int newQuantity = Convert.ToInt32(row.Cells["required_quantity"].Value);

                if (newQuantity <= 0)
                {
                    MessageBox.Show("Количество должно быть больше 0", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadParts();
                    return;
                }

                UpdatePartQuantity(partId, newQuantity);
            }
        }

        private void UpdatePartQuantity(int partId, int newQuantity)
        {
            try
            {
                _assemblyService.UpdatePartQuantity(_assemblyId, partId, newQuantity);
                MessageBox.Show("Количество успешно обновлено", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления количества: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadParts();
            }
        }

        private void BtnEditPart_Click(object sender, EventArgs e)
        {
            if (dgvParts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите деталь для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int partId = Convert.ToInt32(dgvParts.SelectedRows[0].Cells["part_id"].Value);
            string partName = dgvParts.SelectedRows[0].Cells["part_name"].Value.ToString();
            int currentQuantity = Convert.ToInt32(dgvParts.SelectedRows[0].Cells["required_quantity"].Value);

            using (var dialog = new Form())
            {
                dialog.Text = "Изменение количества";
                dialog.Size = new Size(300, 130);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                Label label = new Label() { Text = $"Количество для детали \"{partName}\":", Location = new Point(12, 15), AutoSize = true };
                NumericUpDown nudQuantity = new NumericUpDown() { Location = new Point(12, 45), Size = new Size(120, 23), Minimum = 1, Maximum = 9999, Value = currentQuantity };
                Button btnOk = new Button() { Text = "OK", Location = new Point(140, 43), Size = new Size(60, 27), DialogResult = DialogResult.OK };
                Button btnCancel = new Button() { Text = "Отмена", Location = new Point(210, 43), Size = new Size(60, 27), DialogResult = DialogResult.Cancel };

                dialog.Controls.Add(label);
                dialog.Controls.Add(nudQuantity);
                dialog.Controls.Add(btnOk);
                dialog.Controls.Add(btnCancel);

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    int newQuantity = (int)nudQuantity.Value;
                    if (newQuantity > 0)
                    {
                        UpdatePartQuantity(partId, newQuantity);
                        LoadParts();
                    }
                }
            }
        }

        private void BtnDeletePart_Click(object sender, EventArgs e)
        {
            if (dgvParts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите деталь для удаления", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string partName = dgvParts.SelectedRows[0].Cells["part_name"].Value.ToString();

            DialogResult result = MessageBox.Show($"Удалить деталь \"{partName}\" из сборки?\nВсе операции по этой детали будут удалены.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int partId = Convert.ToInt32(dgvParts.SelectedRows[0].Cells["part_id"].Value);
                    _assemblyService.RemovePartFromAssembly(_assemblyId, partId);
                    LoadParts();
                    dgvOperations.DataSource = null;
                    lblSelectedPart.Text = "";
                    cmbOperation.DataSource = null;
                    MessageBox.Show("Деталь удалена из сборки", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Выбираем первую деталь, если она осталась
                    SelectFirstPartIfAvailable();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvParts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvParts.SelectedRows.Count > 0)
            {
                _selectedPartId = Convert.ToInt32(dgvParts.SelectedRows[0].Cells["part_id"].Value);
                string partName = dgvParts.SelectedRows[0].Cells["part_name"].Value.ToString();
                lblSelectedPart.Text = $"Выбрана деталь: {partName}";
                LoadTechRoute();
                LoadPendingOperations();
            }
        }

        private void LoadTechRoute()
        {
            try
            {
                _operationsTable = _assemblyService.GetTechRouteWithStatus(_assemblyId, _selectedPartId);
                dgvOperations.DataSource = _operationsTable;
                ConfigureOperationsColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки техмаршрута: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureOperationsColumns()
        {
            if (dgvOperations.Columns.Contains("route_id"))
                dgvOperations.Columns["route_id"].Visible = false;
            if (dgvOperations.Columns.Contains("operation_id"))
                dgvOperations.Columns["operation_id"].Visible = false;

            if (dgvOperations.Columns.Contains("operation_order"))
            {
                dgvOperations.Columns["operation_order"].HeaderText = "№";
                dgvOperations.Columns["operation_order"].Width = 50;
                dgvOperations.Columns["operation_order"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvOperations.Columns.Contains("operation_name"))
            {
                dgvOperations.Columns["operation_name"].HeaderText = "Операция";
                dgvOperations.Columns["operation_name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvOperations.Columns["operation_name"].FillWeight = 30;
            }

            if (dgvOperations.Columns.Contains("norm_hours"))
            {
                dgvOperations.Columns["norm_hours"].HeaderText = "Норма (ч.)";
                dgvOperations.Columns["norm_hours"].Width = 80;
                dgvOperations.Columns["norm_hours"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            if (dgvOperations.Columns.Contains("required_rank"))
            {
                dgvOperations.Columns["required_rank"].HeaderText = "Треб. разряд";
                dgvOperations.Columns["required_rank"].Width = 80;
                dgvOperations.Columns["required_rank"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvOperations.Columns.Contains("status"))
            {
                dgvOperations.Columns["status"].HeaderText = "Статус";
                dgvOperations.Columns["status"].Width = 100;
            }

            if (dgvOperations.Columns.Contains("execution_date"))
            {
                dgvOperations.Columns["execution_date"].HeaderText = "Дата выполнения";
                dgvOperations.Columns["execution_date"].Width = 120;
                dgvOperations.Columns["execution_date"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (dgvOperations.Columns.Contains("worker_name"))
            {
                dgvOperations.Columns["worker_name"].HeaderText = "Исполнитель";
                dgvOperations.Columns["worker_name"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvOperations.Columns["worker_name"].FillWeight = 20;
            }

            foreach (DataGridViewRow row in dgvOperations.Rows)
            {
                if (row.Cells["status"].Value?.ToString() == "Выполнена")
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                }
            }
        }

        private void LoadPendingOperations()
        {
            try
            {
                DataTable pendingOps = _assemblyService.GetPendingOperations(_assemblyId, _selectedPartId);
                cmbOperation.DisplayMember = "operation_name";
                cmbOperation.ValueMember = "operation_id";
                cmbOperation.DataSource = pendingOps;

                // Добавляем форматирование для отображения
                cmbOperation.Format -= cmbOperation_Format;
                cmbOperation.Format += cmbOperation_Format;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                cmbOperation.DataSource = null;
            }
        }

        private void cmbOperation_Format(object sender, ListControlConvertEventArgs e)
        {
            if (e.ListItem is DataRowView drv)
            {
                string operationName = drv["operation_name"].ToString();
                decimal normHours = Convert.ToDecimal(drv["norm_hours"]);
                e.Value = $"{operationName} (норма: {normHours} ч.)";
            }
        }

        private void btnAddPart_Click(object sender, EventArgs e)
        {
            using (var form = new AddPartToAssemblyForm(_assemblyId, _assemblyIndex))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    LoadParts();
                    // После добавления детали выбираем её
                    SelectFirstPartIfAvailable();
                }
            }
        }

        private void btnCompleteOperation_Click(object sender, EventArgs e)
        {
            if (cmbOperation.SelectedItem == null)
            {
                MessageBox.Show("Выберите операцию", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbWorker.SelectedValue == null)
            {
                MessageBox.Show("Выберите исполнителя", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedPartId == 0)
            {
                MessageBox.Show("Выберите деталь", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataRowView drv = cmbOperation.SelectedItem as DataRowView;
            if (drv == null) return;

            int operationId = Convert.ToInt32(drv["operation_id"]);
            int workerId = Convert.ToInt32(cmbWorker.SelectedValue);
            string operationName = drv["operation_name"].ToString();

            DialogResult result = MessageBox.Show($"Отметить операцию \"{operationName}\" как выполненную?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    var response = _assemblyService.CompleteOperation(_assemblyId, _selectedPartId, operationId, workerId);
                    if (response.Success)
                    {
                        MessageBox.Show("Операция выполнена! Часы начислены исполнителю.", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadParts();
                        LoadTechRoute();
                        LoadAssemblyInfo();
                        LoadPendingOperations();
                    }
                    else
                    {
                        MessageBox.Show(response.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAssignWorker_Click(object sender, EventArgs e)
        {
            if (cmbWorker.SelectedValue == null)
            {
                MessageBox.Show("Выберите исполнителя", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int workerId = Convert.ToInt32(cmbWorker.SelectedValue);
            string workerName = cmbWorker.Text;

            DialogResult result = MessageBox.Show($"Назначить исполнителя \"{workerName}\" на сборку?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _assemblyService.AssignWorkerToAssembly(_assemblyId, workerId);
                    MessageBox.Show("Исполнитель назначен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAssemblyInfo();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            using (var form = new UpdateStatusForm(_assemblyId, txtStatus.Text))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadAssemblyInfo();
            }
        }

        private void btnChangeRequest_Click(object sender, EventArgs e)
        {
            if (dgvOperations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите операцию для изменения нормы", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int routeId = Convert.ToInt32(dgvOperations.SelectedRows[0].Cells["route_id"].Value);
            string operationName = dgvOperations.SelectedRows[0].Cells["operation_name"].Value.ToString();
            decimal currentNorm = Convert.ToDecimal(dgvOperations.SelectedRows[0].Cells["norm_hours"].Value);

            using (var form = new ChangeRequestForm(routeId, operationName, currentNorm, _userId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    MessageBox.Show("Запрос отправлен администратору", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAssemblyInfo();
            LoadParts();
            if (_selectedPartId > 0)
            {
                LoadTechRoute();
                LoadPendingOperations();
            }
            else
            {
                SelectFirstPartIfAvailable();
            }
        }
    }
}