using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MasterAssemblySystem.BLL.Services;
using MasterAssemblySystem.Helpers;

namespace MasterAssemblySystem.UI.Forms
{
    public partial class MainFormAdmin : Form
    {
        private int _userId;
        private string _userFio;
        private WorkerService _workerService;
        private PartService _partService;
        private OperationService _operationService;
        private ChangeRequestService _changeRequestService;

        public MainFormAdmin(int userId, string userFio)
        {
            InitializeComponent();
            _userId = userId;
            _userFio = userFio;
            _workerService = new WorkerService();
            _partService = new PartService();
            _operationService = new OperationService();
            _changeRequestService = new ChangeRequestService();

            lblStatus.Text = $"Администратор: {_userFio}";

            SetupDataGridViews();
            LoadWorkers();
            LoadParts();
            LoadOperations();
            LoadChangeRequests();
        }

        private void SetupDataGridViews()
        {
            DataGridViewHelper.SetupDataGridView(dgvWorkers);
            DataGridViewHelper.SetupDataGridView(dgvParts);
            DataGridViewHelper.SetupDataGridView(dgvOperations);
            DataGridViewHelper.SetupDataGridView(dgvChangeRequests);
        }

        private void LoadWorkers()
        {
            try
            {
                DataTable dt = _workerService.GetAllWorkers();
                dgvWorkers.DataSource = dt;

                if (dgvWorkers.Columns.Contains("worker_id"))
                    dgvWorkers.Columns["worker_id"].Visible = false;

                DataGridViewHelper.ConfigureColumn(dgvWorkers, "fio", "ФИО", 35);
                DataGridViewHelper.ConfigureColumn(dgvWorkers, "rank", "Разряд", 10, DataGridViewContentAlignment.MiddleCenter);
                DataGridViewHelper.ConfigureColumn(dgvWorkers, "monthly_plan_hours", "План (часы)", 15, DataGridViewContentAlignment.MiddleRight);
                DataGridViewHelper.ConfigureColumn(dgvWorkers, "actual_hours", "Факт (часы)", 15, DataGridViewContentAlignment.MiddleRight);
                DataGridViewHelper.ConfigureColumn(dgvWorkers, "is_active", "Активен", 10, DataGridViewContentAlignment.MiddleCenter);

                lblWorkersCount.Text = $"Всего: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadParts()
        {
            try
            {
                DataTable dt = _partService.GetAllParts();
                dgvParts.DataSource = dt;

                if (dgvParts.Columns.Contains("part_id"))
                    dgvParts.Columns["part_id"].Visible = false;

                DataGridViewHelper.ConfigureColumn(dgvParts, "part_number", "Номер детали", 20);
                DataGridViewHelper.ConfigureColumn(dgvParts, "name", "Наименование", 40);
                DataGridViewHelper.ConfigureColumn(dgvParts, "material", "Материал", 30);

                lblPartsCount.Text = $"Всего: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки деталей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOperations()
        {
            try
            {
                DataTable dt = _operationService.GetAllOperations();
                dgvOperations.DataSource = dt;

                if (dgvOperations.Columns.Contains("operation_id"))
                    dgvOperations.Columns["operation_id"].Visible = false;

                DataGridViewHelper.ConfigureColumn(dgvOperations, "name", "Наименование операции", 40);
                DataGridViewHelper.ConfigureColumn(dgvOperations, "default_norm_hours", "Норма (часы)", 20, DataGridViewContentAlignment.MiddleRight);
                DataGridViewHelper.ConfigureColumn(dgvOperations, "description", "Описание", 40);

                lblOperationsCount.Text = $"Всего: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки операций: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChangeRequests()
        {
            try
            {
                DataTable dt = _changeRequestService.GetPendingRequests();
                dgvChangeRequests.DataSource = dt;

                if (dgvChangeRequests.Columns.Contains("request_id"))
                    dgvChangeRequests.Columns["request_id"].Visible = false;

                DataGridViewHelper.ConfigureColumn(dgvChangeRequests, "operation_name", "Операция", 30);
                DataGridViewHelper.ConfigureColumn(dgvChangeRequests, "requested_norm", "Новая норма", 15, DataGridViewContentAlignment.MiddleRight);
                DataGridViewHelper.ConfigureColumn(dgvChangeRequests, "reason", "Причина", 25);
                DataGridViewHelper.ConfigureColumn(dgvChangeRequests, "master_name", "Мастер", 15);
                DataGridViewHelper.ConfigureColumn(dgvChangeRequests, "created_at", "Дата запроса", 15, DataGridViewContentAlignment.MiddleCenter);

                lblRequestsCount.Text = $"Новых: {dt.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки запросов: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Работа с сотрудниками
        private void btnAddWorker_Click(object sender, EventArgs e)
        {
            using (var form = new AddEditWorkerForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadWorkers();
            }
        }

        private void btnEditWorker_Click(object sender, EventArgs e)
        {
            if (dgvWorkers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int workerId = Convert.ToInt32(dgvWorkers.SelectedRows[0].Cells["worker_id"].Value);
            string fio = dgvWorkers.SelectedRows[0].Cells["fio"].Value.ToString();
            int rank = Convert.ToInt32(dgvWorkers.SelectedRows[0].Cells["rank"].Value);
            decimal plan = Convert.ToDecimal(dgvWorkers.SelectedRows[0].Cells["monthly_plan_hours"].Value);
            bool isActive = Convert.ToBoolean(dgvWorkers.SelectedRows[0].Cells["is_active"].Value);

            using (var form = new AddEditWorkerForm(workerId, fio, rank, plan, isActive))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadWorkers();
            }
        }

        private void btnDeleteWorker_Click(object sender, EventArgs e)
        {
            if (dgvWorkers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fio = dgvWorkers.SelectedRows[0].Cells["fio"].Value.ToString();
            bool isActive = Convert.ToBoolean(dgvWorkers.SelectedRows[0].Cells["is_active"].Value);
            int workerId = Convert.ToInt32(dgvWorkers.SelectedRows[0].Cells["worker_id"].Value);

            string message = isActive ? $"Уволить сотрудника \"{fio}\"?" : $"Восстановить сотрудника \"{fio}\"?";

            DialogResult result = MessageBox.Show(message, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _workerService.DeleteWorker(workerId);
                    MessageBox.Show(isActive ? "Сотрудник уволен" : "Сотрудник восстановлен", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadWorkers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Работа с деталями
        private void btnAddPart_Click(object sender, EventArgs e)
        {
            using (var form = new AddEditPartForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadParts();
            }
        }

        private void btnEditPart_Click(object sender, EventArgs e)
        {
            if (dgvParts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите деталь", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int partId = Convert.ToInt32(dgvParts.SelectedRows[0].Cells["part_id"].Value);
            string partNumber = dgvParts.SelectedRows[0].Cells["part_number"].Value.ToString();
            string name = dgvParts.SelectedRows[0].Cells["name"].Value.ToString();
            string material = dgvParts.SelectedRows[0].Cells["material"].Value?.ToString();

            using (var form = new AddEditPartForm(partId, partNumber, name, material))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadParts();
            }
        }

        private void btnDeletePart_Click(object sender, EventArgs e)
        {
            if (dgvParts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите деталь", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = dgvParts.SelectedRows[0].Cells["name"].Value.ToString();
            int partId = Convert.ToInt32(dgvParts.SelectedRows[0].Cells["part_id"].Value);

            DialogResult result = MessageBox.Show($"Удалить деталь \"{name}\"?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _partService.DeletePart(partId);
                    MessageBox.Show("Деталь удалена", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadParts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Работа с операциями
        private void btnAddOperation_Click(object sender, EventArgs e)
        {
            using (var form = new AddEditOperationForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadOperations();
            }
        }

        private void btnEditOperation_Click(object sender, EventArgs e)
        {
            if (dgvOperations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите операцию", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int operationId = Convert.ToInt32(dgvOperations.SelectedRows[0].Cells["operation_id"].Value);
            string name = dgvOperations.SelectedRows[0].Cells["name"].Value.ToString();
            decimal norm = Convert.ToDecimal(dgvOperations.SelectedRows[0].Cells["default_norm_hours"].Value);
            string description = dgvOperations.SelectedRows[0].Cells["description"].Value?.ToString();

            using (var form = new AddEditOperationForm(operationId, name, norm, description))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadOperations();
            }
        }

        private void btnDeleteOperation_Click(object sender, EventArgs e)
        {
            if (dgvOperations.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите операцию", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name = dgvOperations.SelectedRows[0].Cells["name"].Value.ToString();
            int operationId = Convert.ToInt32(dgvOperations.SelectedRows[0].Cells["operation_id"].Value);

            DialogResult result = MessageBox.Show($"Удалить операцию \"{name}\"?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _operationService.DeleteOperation(operationId);
                    MessageBox.Show("Операция удалена", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadOperations();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Работа с запросами
        private void btnApproveRequest_Click(object sender, EventArgs e)
        {
            if (dgvChangeRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запрос", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestId = Convert.ToInt32(dgvChangeRequests.SelectedRows[0].Cells["request_id"].Value);

            DialogResult result = MessageBox.Show("Одобрить запрос на изменение нормы времени?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _changeRequestService.ApproveRequest(requestId);
                    MessageBox.Show("Запрос одобрен. Норма времени изменена.", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadChangeRequests();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnRejectRequest_Click(object sender, EventArgs e)
        {
            if (dgvChangeRequests.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите запрос", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int requestId = Convert.ToInt32(dgvChangeRequests.SelectedRows[0].Cells["request_id"].Value);
            string comment = ShowInputDialog("Введите причину отклонения:", "Отклонение запроса");

            if (string.IsNullOrWhiteSpace(comment))
            {
                MessageBox.Show("Необходимо указать причину отклонения", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _changeRequestService.RejectRequest(requestId, comment);
                MessageBox.Show("Запрос отклонён", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadChangeRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string ShowInputDialog(string prompt, string title)
        {
            Form dialog = new Form();
            dialog.Text = title;
            dialog.Width = 450;
            dialog.Height = 220;
            dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            dialog.StartPosition = FormStartPosition.CenterParent;
            dialog.MaximizeBox = false;
            dialog.MinimizeBox = false;

            Label label = new Label();
            label.Text = prompt;
            label.Location = new Point(12, 20);
            label.Size = new Size(410, 40);
            label.Font = new Font("Microsoft Sans Serif", 9F);

            TextBox textBox = new TextBox();
            textBox.Location = new Point(12, 70);
            textBox.Size = new Size(410, 22);
            textBox.Multiline = true;
            textBox.Height = 70;

            Button okButton = new Button();
            okButton.Text = "OK";
            okButton.Location = new Point(335, 150);
            okButton.Size = new Size(85, 30);
            okButton.DialogResult = DialogResult.OK;

            Button cancelButton = new Button();
            cancelButton.Text = "Отмена";
            cancelButton.Location = new Point(240, 150);
            cancelButton.Size = new Size(85, 30);
            cancelButton.DialogResult = DialogResult.Cancel;

            dialog.Controls.Add(label);
            dialog.Controls.Add(textBox);
            dialog.Controls.Add(okButton);
            dialog.Controls.Add(cancelButton);

            if (dialog.ShowDialog() == DialogResult.OK)
                return textBox.Text;
            else
                return null;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadWorkers();
            LoadParts();
            LoadOperations();
            LoadChangeRequests();
        }
    }
}