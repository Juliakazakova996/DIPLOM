using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MasterAssemblySystem.BLL.Services;
using MasterAssemblySystem.Helpers;

namespace MasterAssemblySystem.UI.Forms
{
    public partial class MainFormMaster : Form
    {
        private int _userId;
        private string _userFio;
        private AssemblyService _assemblyService;
        private WorkerService _workerService;

        public MainFormMaster(int userId, string userFio)
        {
            InitializeComponent();
            _userId = userId;
            _userFio = userFio;
            _assemblyService = new AssemblyService();
            _workerService = new WorkerService();

            lblStatus.Text = $"Мастер: {_userFio}";
            dtpDateFrom.Value = DateTime.Now.AddDays(-30);
            dtpDateTo.Value = DateTime.Now;

            // Настройка DataGridView
            DataGridViewHelper.SetupDataGridView(dgvAssemblies);
            DataGridViewHelper.SetupDataGridView(dgvWorkersSummary);

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new string[] { "Все", "На комплектовке", "У слесаря", "В работе", "Готова к сдаче", "Сдана" });
            cmbStatus.SelectedIndex = 0;

            // Placeholder для полей
            DataGridViewHelper.SetupTextBoxPlaceholder(txtAssemblyIndex, "Индекс сборки");
            DataGridViewHelper.SetupTextBoxPlaceholder(txtOrderNumber, "Номер заказа");

            // Автообновление
            txtAssemblyIndex.TextChanged += (s, e) => LoadAssemblies();
            txtOrderNumber.TextChanged += (s, e) => LoadAssemblies();
            cmbStatus.SelectedIndexChanged += (s, e) => LoadAssemblies();
            chkFilterDate.CheckedChanged += (s, e) =>
            {
                dtpDateFrom.Enabled = chkFilterDate.Checked;
                dtpDateTo.Enabled = chkFilterDate.Checked;
                LoadAssemblies();
            };
            dtpDateFrom.ValueChanged += (s, e) => { if (chkFilterDate.Checked) LoadAssemblies(); };
            dtpDateTo.ValueChanged += (s, e) => { if (chkFilterDate.Checked) LoadAssemblies(); };

            LoadAssemblies();
            LoadWorkersSummary();
        }

        private string GetRealText(TextBox txt)
        {
            string text = txt.Text;
            if (string.IsNullOrEmpty(text)) return null;
            if (text == "Индекс сборки" || text == "Номер заказа") return null;
            return text;
        }

        private void LoadAssemblies()
        {
            try
            {
                DateTime? dateFrom = chkFilterDate.Checked ? dtpDateFrom.Value : (DateTime?)null;
                DateTime? dateTo = chkFilterDate.Checked ? dtpDateTo.Value : (DateTime?)null;
                string assemblyIndex = GetRealText(txtAssemblyIndex);
                string orderNumber = GetRealText(txtOrderNumber);
                string status = cmbStatus.SelectedIndex == 0 ? null : cmbStatus.SelectedItem.ToString();

                // Формируем запрос
                string query = @"
                    SELECT a.assembly_id, a.assembly_index, a.order_number, a.issue_date, a.status, 
                           a.planned_completion_date, a.actual_completion_date,
                           a.worker_id, w.fio AS worker_name
                    FROM Assemblies a
                    LEFT JOIN Workers w ON a.worker_id = w.worker_id
                    WHERE 1=1";

                if (dateFrom.HasValue)
                    query += " AND a.issue_date >= '" + dateFrom.Value.ToString("yyyy-MM-dd") + "'";

                if (dateTo.HasValue)
                    query += " AND a.issue_date <= '" + dateTo.Value.ToString("yyyy-MM-dd") + "'";

                if (!string.IsNullOrEmpty(assemblyIndex))
                    query += " AND a.assembly_index LIKE '%" + assemblyIndex.Replace("'", "''") + "%'";

                if (!string.IsNullOrEmpty(orderNumber))
                    query += " AND a.order_number = '" + orderNumber.Replace("'", "''") + "'";

                if (!string.IsNullOrEmpty(status) && status != "Все")
                    query += " AND a.status = N'" + status + "'";

                query += " ORDER BY a.issue_date DESC";

                // Используем строку подключения (замени на свою)
                string connectionString = @"Server=LAPTOP-73SMOQ95\SQLEXPRESS;Database=MasterAssemblyDB;Integrated Security=True;";

                using (var conn = new System.Data.SqlClient.SqlConnection(connectionString))
                {
                    System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvAssemblies.DataSource = dt;

                    // Настройка колонок через Helper
                    if (dgvAssemblies.Columns.Contains("assembly_id"))
                        dgvAssemblies.Columns["assembly_id"].Visible = false;
                    if (dgvAssemblies.Columns.Contains("worker_id"))
                        dgvAssemblies.Columns["worker_id"].Visible = false;

                    DataGridViewHelper.ConfigureColumn(dgvAssemblies, "assembly_index", "Индекс сборки", 15);
                    DataGridViewHelper.ConfigureColumn(dgvAssemblies, "order_number", "Номер заказа", 12);
                    DataGridViewHelper.ConfigureColumn(dgvAssemblies, "issue_date", "Дата выдачи", 10, DataGridViewContentAlignment.MiddleCenter);
                    DataGridViewHelper.ConfigureColumn(dgvAssemblies, "status", "Статус", 15);
                    DataGridViewHelper.ConfigureColumn(dgvAssemblies, "worker_name", "Слесарь-сборщик", 20);
                    DataGridViewHelper.ConfigureColumn(dgvAssemblies, "planned_completion_date", "Плановая дата", 12, DataGridViewContentAlignment.MiddleCenter);
                    DataGridViewHelper.ConfigureColumn(dgvAssemblies, "actual_completion_date", "Дата сдачи", 12, DataGridViewContentAlignment.MiddleCenter);

                    lblCount.Text = $"Найдено сборок: {dt.Rows.Count}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadWorkersSummary()
        {
            try
            {
                string query = "SELECT worker_id, fio, rank, monthly_plan_hours, actual_hours FROM Workers WHERE is_active = 1 ORDER BY fio";
                string connectionString = @"Server=LAPTOP-73SMOQ95\SQLEXPRESS;Database=MasterAssemblyDB;Integrated Security=True;";

                using (var conn = new System.Data.SqlClient.SqlConnection(connectionString))
                {
                    System.Data.SqlClient.SqlDataAdapter da = new System.Data.SqlClient.SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvWorkersSummary.DataSource = dt;

                    if (dgvWorkersSummary.Columns.Contains("worker_id"))
                        dgvWorkersSummary.Columns["worker_id"].Visible = false;

                    DataGridViewHelper.ConfigureColumn(dgvWorkersSummary, "fio", "ФИО", 40);
                    DataGridViewHelper.ConfigureColumn(dgvWorkersSummary, "rank", "Разряд", 15, DataGridViewContentAlignment.MiddleCenter);
                    DataGridViewHelper.ConfigureColumn(dgvWorkersSummary, "monthly_plan_hours", "План (часы)", 20, DataGridViewContentAlignment.MiddleRight);
                    DataGridViewHelper.ConfigureColumn(dgvWorkersSummary, "actual_hours", "Факт (часы)", 20, DataGridViewContentAlignment.MiddleRight);
                }
            }
            catch (Exception ex)
            {
                // Не критичная ошибка
                System.Diagnostics.Debug.WriteLine("Ошибка загрузки сотрудников: " + ex.Message);
            }
        }

        private void btnAddAssembly_Click(object sender, EventArgs e)
        {
            using (var form = new AddAssemblyForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    LoadAssemblies();
            }
        }

        private void dgvAssemblies_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int assemblyId = Convert.ToInt32(dgvAssemblies.Rows[e.RowIndex].Cells["assembly_id"].Value);
                string assemblyIndex = dgvAssemblies.Rows[e.RowIndex].Cells["assembly_index"].Value.ToString();

                using (var form = new AssemblyDetailForm(assemblyId, assemblyIndex, _userId))
                {
                    form.ShowDialog();
                    LoadAssemblies();
                    LoadWorkersSummary();
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtAssemblyIndex.Text = "Индекс сборки";
            txtAssemblyIndex.ForeColor = Color.Gray;
            txtOrderNumber.Text = "Номер заказа";
            txtOrderNumber.ForeColor = Color.Gray;
            cmbStatus.SelectedIndex = 0;
            chkFilterDate.Checked = false;
            LoadAssemblies();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            using (var form = new ReportsForm())
            {
                form.ShowDialog();
            }
        }

        private void btnWorkers_Click(object sender, EventArgs e)
        {
            using (var form = new WorkersForm())
            {
                form.ShowDialog();
                LoadWorkersSummary();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAssemblies();
            LoadWorkersSummary();
        }
    }
}