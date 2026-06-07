using System;
using System.Data;
using System.Windows.Forms;
using MasterAssemblySystem.BLL.Services;
using MasterAssemblySystem.Helpers;

namespace MasterAssemblySystem.UI.Forms
{
    public partial class AddAssemblyForm : Form
    {
        private AssemblyService _assemblyService;
        private WorkerService _workerService;

        public AddAssemblyForm()
        {
            InitializeComponent();
            _assemblyService = new AssemblyService();
            _workerService = new WorkerService();

            SetupPlaceholders();
            LoadWorkers();
        }

        private void SetupPlaceholders()
        {
            DataGridViewHelper.SetupTextBoxPlaceholder(txtAssemblyIndex, "Например: СБ-001");
            DataGridViewHelper.SetupTextBoxPlaceholder(txtOrderNumber, "Например: ЗАКАЗ-101");
        }

        private void LoadWorkers()
        {
            DataTable workers = _workerService.GetActiveWorkers();
            cmbWorker.DisplayMember = "fio";
            cmbWorker.ValueMember = "worker_id";
            cmbWorker.DataSource = workers;

            DataRow emptyRow = workers.NewRow();
            emptyRow["worker_id"] = -1;
            emptyRow["fio"] = "— Не назначен —";
            workers.Rows.InsertAt(emptyRow, 0);
            cmbWorker.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string assemblyIndex = txtAssemblyIndex.Text;
                string orderNumber = txtOrderNumber.Text;
                DateTime issueDate = dtpIssueDate.Value;
                string status = cmbStatus.SelectedItem.ToString();
                int? workerId = null;

                if (cmbWorker.SelectedValue != null && Convert.ToInt32(cmbWorker.SelectedValue) > 0)
                {
                    workerId = Convert.ToInt32(cmbWorker.SelectedValue);
                }

                if (string.IsNullOrEmpty(assemblyIndex) || assemblyIndex == "Например: СБ-001")
                {
                    MessageBox.Show("Введите индекс сборки", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(orderNumber) || orderNumber == "Например: ЗАКАЗ-101")
                {
                    MessageBox.Show("Введите номер заказа", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int newId = _assemblyService.AddAssembly(assemblyIndex, orderNumber, issueDate, status, workerId);

                MessageBox.Show($"Сборка \"{assemblyIndex}\" успешно добавлена!", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
