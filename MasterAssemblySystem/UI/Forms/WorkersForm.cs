using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MasterAssemblySystem.BLL.Services;
using MasterAssemblySystem.Helpers;

namespace MasterAssemblySystem.UI.Forms
{
    public partial class WorkersForm : Form
    {
        private WorkerService _workerService;
        private DataTable _workersTable;

        public WorkersForm()
        {
            InitializeComponent();
            _workerService = new WorkerService();

            DataGridViewHelper.SetupDataGridView(dgvWorkers);
            // Отключаем ошибки DataGridView
            dgvWorkers.DataError += (s, e) => e.ThrowException = false;

            LoadWorkers();
        }

        private void LoadWorkers()
        {
            try
            {
                _workersTable = _workerService.GetAllWorkers();
                dgvWorkers.DataSource = _workersTable;

                // Настройка колонок
                if (dgvWorkers.Columns.Contains("worker_id"))
                    dgvWorkers.Columns["worker_id"].Visible = false;

                DataGridViewHelper.ConfigureColumn(dgvWorkers, "fio", "ФИО", 35);
                DataGridViewHelper.ConfigureColumn(dgvWorkers, "rank", "Разряд", 10, DataGridViewContentAlignment.MiddleCenter);
                DataGridViewHelper.ConfigureColumn(dgvWorkers, "monthly_plan_hours", "План (часы)", 15, DataGridViewContentAlignment.MiddleRight);
                DataGridViewHelper.ConfigureColumn(dgvWorkers, "actual_hours", "Факт (часы)", 15, DataGridViewContentAlignment.MiddleRight);

                // Колонка is_active - просто меняем заголовок, значение оставляем как есть (bool)
                if (dgvWorkers.Columns.Contains("is_active"))
                {
                    dgvWorkers.Columns["is_active"].HeaderText = "Активен";
                    dgvWorkers.Columns["is_active"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvWorkers.Columns["is_active"].FillWeight = 10;
                    dgvWorkers.Columns["is_active"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                lblCount.Text = $"Всего сотрудников: {_workersTable.Rows.Count}";

                // Подсветка строк
                foreach (DataGridViewRow row in dgvWorkers.Rows)
                {
                    if (row.Cells["is_active"].Value != null && Convert.ToBoolean(row.Cells["is_active"].Value) == false)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightGray;
                        row.DefaultCellStyle.ForeColor = Color.DarkGray;
                    }
                    else if (row.Cells["actual_hours"].Value != null && row.Cells["monthly_plan_hours"].Value != null)
                    {
                        decimal actual = Convert.ToDecimal(row.Cells["actual_hours"].Value);
                        decimal plan = Convert.ToDecimal(row.Cells["monthly_plan_hours"].Value);

                        if (actual < plan)
                            row.DefaultCellStyle.BackColor = Color.LightPink;
                        else if (actual > plan)
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new AddEditWorkerForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadWorkers();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvWorkers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника для редактирования", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvWorkers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сотрудника", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fio = dgvWorkers.SelectedRows[0].Cells["fio"].Value.ToString();
            bool isActive = Convert.ToBoolean(dgvWorkers.SelectedRows[0].Cells["is_active"].Value);
            int workerId = Convert.ToInt32(dgvWorkers.SelectedRows[0].Cells["worker_id"].Value);

            string message = isActive ? $"Уволить сотрудника \"{fio}\"?" : $"Восстановить сотрудника \"{fio}\"?";

            DialogResult result = MessageBox.Show(message, "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    _workerService.DeleteWorker(workerId);
                    MessageBox.Show(isActive ? "Сотрудник уволен" : "Сотрудник восстановлен", "Успех",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadWorkers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_workersTable == null || _workersTable.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV файлы (*.csv)|*.csv";
                sfd.FileName = $"Workers_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ExportToCsv(sfd.FileName);
                        MessageBox.Show($"Экспорт выполнен!\nФайл: {sfd.FileName}", "Успех",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void ExportToCsv(string fileName)
        {
            using (System.IO.StreamWriter sw = new System.IO.StreamWriter(fileName, false, System.Text.Encoding.UTF8))
            {
                // Заголовки
                for (int i = 0; i < dgvWorkers.Columns.Count; i++)
                {
                    if (dgvWorkers.Columns[i].Visible)
                    {
                        sw.Write($"\"{dgvWorkers.Columns[i].HeaderText}\"");
                        if (i < dgvWorkers.Columns.Count - 1)
                            sw.Write(";");
                    }
                }
                sw.WriteLine();

                // Данные
                foreach (DataGridViewRow row in dgvWorkers.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        for (int i = 0; i < dgvWorkers.Columns.Count; i++)
                        {
                            if (dgvWorkers.Columns[i].Visible)
                            {
                                string value = row.Cells[i].Value?.ToString() ?? "";
                                sw.Write($"\"{value.Replace("\"", "\"\"")}\"");
                                if (i < dgvWorkers.Columns.Count - 1)
                                    sw.Write(";");
                            }
                        }
                        sw.WriteLine();
                    }
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadWorkers();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_workersTable != null)
            {
                string searchText = txtSearch.Text;
                if (string.IsNullOrWhiteSpace(searchText))
                    _workersTable.DefaultView.RowFilter = "";
                else
                    _workersTable.DefaultView.RowFilter = $"fio LIKE '%{searchText.Replace("'", "''")}%'";
            }
        }
    }
}