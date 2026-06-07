using System;
using System.Data;
using System.Windows.Forms;
using MasterAssemblySystem.BLL.Services;
using MasterAssemblySystem.Helpers;

namespace MasterAssemblySystem.UI.Forms
{
    public partial class AddPartToAssemblyForm : Form
    {
        private int _assemblyId;
        private string _assemblyIndex;
        private AssemblyService _assemblyService;
        private PartService _partService;

        public AddPartToAssemblyForm(int assemblyId, string assemblyIndex)
        {
            InitializeComponent();
            _assemblyId = assemblyId;
            _assemblyIndex = assemblyIndex;
            _assemblyService = new AssemblyService();
            _partService = new PartService();

            this.Text = $"Добавление детали в сборку: {_assemblyIndex}";
            LoadParts();
        }

        private void LoadParts()
        {
            try
            {
                DataTable parts = _partService.GetAllParts();
                cmbPart.DisplayMember = "name";
                cmbPart.ValueMember = "part_id";
                cmbPart.DataSource = parts;

                cmbPart.Format += (s, e) =>
                {
                    DataRowView drv = e.ListItem as DataRowView;
                    if (drv != null)
                    {
                        e.Value = $"{drv["part_number"]} - {drv["name"]} ({drv["material"]})";
                    }
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки деталей: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPart.SelectedValue == null)
                {
                    MessageBox.Show("Выберите деталь", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int partId = Convert.ToInt32(cmbPart.SelectedValue);
                int quantity = (int)numQuantity.Value;

                _assemblyService.AddPartToAssembly(_assemblyId, partId, quantity);

                MessageBox.Show("Деталь добавлена в сборку", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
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