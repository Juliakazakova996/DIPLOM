using MasterAssemblySystem.BLL.Services;
using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace MasterAssemblySystem.UI.Forms
{
    public partial class AddEditOperationForm : Form
    {
        private int _operationId;
        private OperationService _operationService;

        public AddEditOperationForm(int operationId = 0, string name = "", decimal norm = 0, string description = "")
        {
            InitializeComponent();
            _operationId = operationId;
            _operationService = new OperationService();

            if (operationId > 0)
            {
                txtName.Text = name;
                numNormHours.Value = norm;
                txtDescription.Text = description;
                this.Text = "Редактирование операции";
            }
            else
            {
                this.Text = "Добавление операции";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text.Trim();
                decimal norm = numNormHours.Value;
                string description = txtDescription.Text.Trim();

                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Введите наименование операции", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_operationId == 0)
                {
                    _operationService.AddOperation(name, norm, description);
                    MessageBox.Show("Операция успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _operationService.UpdateOperation(_operationId, name, norm, description);
                    MessageBox.Show("Данные операции обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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