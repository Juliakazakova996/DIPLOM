using MasterAssemblySystem.BLL.Services;
using System;
using System.Windows.Forms;
using System.Xml.Linq;

namespace MasterAssemblySystem.UI.Forms
{
    public partial class AddEditPartForm : Form
    {
        private int _partId;
        private PartService _partService;

        public AddEditPartForm(int partId = 0, string partNumber = "", string name = "", string material = "")
        {
            InitializeComponent();
            _partId = partId;
            _partService = new PartService();

            if (partId > 0)
            {
                txtPartNumber.Text = partNumber;
                txtName.Text = name;
                txtMaterial.Text = material;
                this.Text = "Редактирование детали";
            }
            else
            {
                this.Text = "Добавление детали";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string partNumber = txtPartNumber.Text.Trim();
                string name = txtName.Text.Trim();
                string material = txtMaterial.Text.Trim();

                if (string.IsNullOrEmpty(partNumber))
                {
                    MessageBox.Show("Введите номер детали", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrEmpty(name))
                {
                    MessageBox.Show("Введите наименование детали", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_partId == 0)
                {
                    _partService.AddPart(partNumber, name, material);
                    MessageBox.Show("Деталь успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _partService.UpdatePart(_partId, partNumber, name, material);
                    MessageBox.Show("Данные детали обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
