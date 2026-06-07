using System;
using System.Windows.Forms;
using MasterAssemblySystem.BLL.Services;

namespace MasterAssemblySystem.UI.Forms
{
    public partial class ChangeRequestForm : Form
    {
        private int _routeId;
        private string _operationName;
        private decimal _currentNorm;
        private int _masterId;
        private ChangeRequestService _changeRequestService;

        public ChangeRequestForm(int routeId, string operationName, decimal currentNorm, int masterId)
        {
            InitializeComponent();
            _routeId = routeId;
            _operationName = operationName;
            _currentNorm = currentNorm;
            _masterId = masterId;
            _changeRequestService = new ChangeRequestService();

            lblOperation.Text = $"Операция: {_operationName}";
            lblCurrentNorm.Text = $"Текущая норма: {_currentNorm:F2} ч.";
            numNewNorm.Value = _currentNorm;
            numNewNorm.Minimum = 0.1M;
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                decimal newNorm = numNewNorm.Value;
                string reason = txtReason.Text.Trim();

                if (newNorm == _currentNorm)
                {
                    MessageBox.Show("Новая норма не может быть равна текущей", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(reason))
                {
                    MessageBox.Show("Укажите причину изменения нормы", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _changeRequestService.AddRequest(_routeId, newNorm, reason, _masterId);

                MessageBox.Show("Запрос на изменение нормы отправлен администратору", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отправки запроса: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
