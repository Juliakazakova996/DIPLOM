using System;
using System.Windows.Forms;
using MasterAssemblySystem.BLL.Services;

namespace MasterAssemblySystem.UI.Forms
{
    public partial class UpdateStatusForm : Form
    {
        private int _assemblyId;
        private string _currentStatus;
        private AssemblyService _assemblyService;

        public UpdateStatusForm(int assemblyId, string currentStatus)
        {
            InitializeComponent();
            _assemblyId = assemblyId;
            _currentStatus = currentStatus;
            _assemblyService = new AssemblyService();

            LoadStatuses();
            lblCurrentStatus.Text = $"Текущий статус: {_currentStatus}";
        }

        private void LoadStatuses()
        {
            var statuses = new[] { "На комплектовке", "У слесаря", "В работе", "Готова к сдаче", "Сдана" };
            cmbNewStatus.Items.AddRange(statuses);

            int index = Array.IndexOf(statuses, _currentStatus);
            if (index >= 0)
                cmbNewStatus.SelectedIndex = index;
        }

        private void cmbNewStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedStatus = cmbNewStatus.SelectedItem.ToString();
            chkSetCompletionDate.Enabled = (selectedStatus == "Сдана");

            if (selectedStatus == "Сдана")
                chkSetCompletionDate.Checked = true;
            else
                chkSetCompletionDate.Checked = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string newStatus = cmbNewStatus.SelectedItem.ToString();
                DateTime? completionDate = null;

                if (newStatus == "Сдана" && chkSetCompletionDate.Checked)
                    completionDate = dtpCompletionDate.Value;

                _assemblyService.UpdateAssemblyStatus(_assemblyId, newStatus, completionDate);

                MessageBox.Show($"Статус сборки изменён на \"{newStatus}\"", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка изменения статуса: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}