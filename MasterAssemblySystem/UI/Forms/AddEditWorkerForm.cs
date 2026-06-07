using System;
using System.Windows.Forms;
using MasterAssemblySystem.BLL.Services;

namespace MasterAssemblySystem.UI.Forms
{
    public partial class AddEditWorkerForm : Form
    {
        private int _workerId;
        private WorkerService _workerService;

        public AddEditWorkerForm(int workerId = 0, string fio = "", int rank = 3, decimal plan = 160, bool isActive = true)
        {
            InitializeComponent();
            _workerId = workerId;
            _workerService = new WorkerService();

            if (workerId > 0)
            {
                txtFio.Text = fio;
                numRank.Value = rank;
                numPlan.Value = plan;
                chkActive.Checked = isActive;
                this.Text = "Редактирование сотрудника";
            }
            else
            {
                chkActive.Enabled = false;
                chkActive.Checked = true;
                this.Text = "Добавление сотрудника";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string fio = txtFio.Text.Trim();
                int rank = (int)numRank.Value;
                decimal plan = numPlan.Value;

                if (string.IsNullOrEmpty(fio))
                {
                    MessageBox.Show("Введите ФИО сотрудника", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_workerId == 0)
                {
                    _workerService.AddWorker(fio, rank, plan);
                    MessageBox.Show("Сотрудник успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _workerService.UpdateWorker(_workerId, fio, rank, plan);
                    MessageBox.Show("Данные сотрудника обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}