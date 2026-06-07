using MasterAssemblySystem.BLL.Services;
using MasterAssemblySystem.Helpers;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace MasterAssemblySystem.UI.Forms
{
    public partial class ReportsForm : Form
    {
        private ReportService _reportService;
        private DataTable _reportTable;

        public ReportsForm()
        {
            InitializeComponent();
            _reportService = new ReportService();

            DataGridViewHelper.SetupDataGridView(dgvReport);
            SetupAutoGenerate();

            dtpMonth.Value = DateTime.Now;
            dtpYear.Value = DateTime.Now;
            dtpDateFrom.Value = DateTime.Now.AddDays(-30);
            dtpDateTo.Value = DateTime.Now;

            cmbReportType.SelectedIndex = 0;
        }

        private void SetupAutoGenerate()
        {
            cmbReportType.SelectedIndexChanged += (s, e) =>
            {
                UpdatePanelsVisibility();
                GenerateReport();
            };

            dtpMonth.ValueChanged += (s, e) => { if (cmbReportType.SelectedIndex == 0) GenerateReport(); };
            dtpYear.ValueChanged += (s, e) => { if (cmbReportType.SelectedIndex == 0) GenerateReport(); };
            dtpDateFrom.ValueChanged += (s, e) => { if (cmbReportType.SelectedIndex == 1) GenerateReport(); };
            dtpDateTo.ValueChanged += (s, e) => { if (cmbReportType.SelectedIndex == 1) GenerateReport(); };
        }

        private void UpdatePanelsVisibility()
        {
            bool isWorkerReport = cmbReportType.SelectedIndex == 0;
            pnlMonthYear.Visible = isWorkerReport;
            pnlDateRange.Visible = !isWorkerReport;
        }

        private void GenerateReport()
        {
            try
            {
                if (cmbReportType.SelectedIndex == 0)
                {
                    GenerateWorkerReport();
                }
                else
                {
                    GenerateAssemblyReport();
                }

                lblInfo.Text = GetReportTitle();
                lblInfo.ForeColor = Color.Blue;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка формирования отчёта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateWorkerReport()
        {
            int month = dtpMonth.Value.Month;
            int year = dtpYear.Value.Year;
            _reportTable = _reportService.GetWorkerReport(month, year);
            dgvReport.DataSource = _reportTable;

            ConfigureWorkerReportColumns();
            HighlightDeviations();
            CalculateWorkerTotals();
        }

        private void ConfigureWorkerReportColumns()
        {
            if (dgvReport.Columns.Contains("worker_id"))
                dgvReport.Columns["worker_id"].Visible = false;

            DataGridViewHelper.ConfigureColumn(dgvReport, "fio", "ФИО сотрудника", 30);
            DataGridViewHelper.ConfigureColumn(dgvReport, "rank", "Разряд", 10, DataGridViewContentAlignment.MiddleCenter);
            DataGridViewHelper.ConfigureColumn(dgvReport, "plan_hours", "План (часы)", 15, DataGridViewContentAlignment.MiddleRight);
            DataGridViewHelper.ConfigureColumn(dgvReport, "actual_hours", "Факт (часы)", 15, DataGridViewContentAlignment.MiddleRight);
            DataGridViewHelper.ConfigureColumn(dgvReport, "deviation", "Отклонение", 15, DataGridViewContentAlignment.MiddleRight);

            if (dgvReport.Columns.Contains("deviation"))
                dgvReport.Columns["deviation"].DefaultCellStyle.Format = "0.##";
        }

        private void HighlightDeviations()
        {
            if (!dgvReport.Columns.Contains("deviation")) return;

            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                if (row.Cells["deviation"].Value != null && row.Cells["deviation"].Value != DBNull.Value)
                {
                    decimal deviation;
                    if (decimal.TryParse(row.Cells["deviation"].Value.ToString(), out deviation))
                    {
                        if (deviation < 0)
                        {
                            row.Cells["deviation"].Style.ForeColor = Color.Red;
                            row.Cells["deviation"].Style.Font = new Font(dgvReport.Font, FontStyle.Bold);
                            row.DefaultCellStyle.BackColor = Color.LightPink;
                        }
                        else if (deviation > 0)
                        {
                            row.Cells["deviation"].Style.ForeColor = Color.Green;
                            row.Cells["deviation"].Style.Font = new Font(dgvReport.Font, FontStyle.Bold);
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                        }
                        else
                        {
                            row.DefaultCellStyle.BackColor = Color.White;
                        }
                    }
                }
            }
        }

        private void CalculateWorkerTotals()
        {
            if (_reportTable == null || _reportTable.Rows.Count == 0) return;

            decimal totalPlan = 0;
            decimal totalActual = 0;
            decimal totalDeviation = 0;

            foreach (DataRow row in _reportTable.Rows)
            {
                totalPlan += Convert.ToDecimal(row["plan_hours"]);
                totalActual += Convert.ToDecimal(row["actual_hours"]);
                totalDeviation += Convert.ToDecimal(row["deviation"]);
            }

            lblTotals.Text = $"Итого: План: {totalPlan:F1} ч. | Факт: {totalActual:F1} ч. | Отклонение: {totalDeviation:F1} ч.";
            lblTotals.ForeColor = totalDeviation < 0 ? Color.Red : (totalDeviation > 0 ? Color.Green : Color.Black);
        }

        private void GenerateAssemblyReport()
        {
            DateTime dateFrom = dtpDateFrom.Value;
            DateTime dateTo = dtpDateTo.Value;
            _reportTable = _reportService.GetAssemblyReport(dateFrom, dateTo);
            dgvReport.DataSource = _reportTable;

            ConfigureAssemblyReportColumns();
            CalculateAssemblyTotals();
        }

        private void ConfigureAssemblyReportColumns()
        {
            DataGridViewHelper.ConfigureColumn(dgvReport, "assembly_index", "Индекс сборки", 18);
            DataGridViewHelper.ConfigureColumn(dgvReport, "order_number", "Номер заказа", 15);
            DataGridViewHelper.ConfigureColumn(dgvReport, "issue_date", "Дата выдачи", 12, DataGridViewContentAlignment.MiddleCenter);
            DataGridViewHelper.ConfigureColumn(dgvReport, "status", "Статус", 18);
            DataGridViewHelper.ConfigureColumn(dgvReport, "worker_name", "Слесарь-сборщик", 22);
            DataGridViewHelper.ConfigureColumn(dgvReport, "actual_completion_date", "Дата сдачи", 15, DataGridViewContentAlignment.MiddleCenter);

            foreach (DataGridViewRow row in dgvReport.Rows)
            {
                string status = row.Cells["status"].Value?.ToString();
                if (status == "Сдана")
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                else if (status == "В работе")
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                else if (status == "На комплектовке")
                    row.DefaultCellStyle.BackColor = Color.LightGray;
                else if (status == "У слесаря")
                    row.DefaultCellStyle.BackColor = Color.LightBlue;
            }
        }

        private void CalculateAssemblyTotals()
        {
            if (_reportTable == null || _reportTable.Rows.Count == 0)
            {
                lblTotals.Text = "Итого: 0 сборок";
                return;
            }

            int totalAssemblies = _reportTable.Rows.Count;
            int completedAssemblies = 0;
            int inProgressAssemblies = 0;

            foreach (DataRow row in _reportTable.Rows)
            {
                string status = row["status"].ToString();
                if (status == "Сдана")
                    completedAssemblies++;
                else
                    inProgressAssemblies++;
            }

            lblTotals.Text = $"Итого: {totalAssemblies} сборок | Сдано: {completedAssemblies} | В работе: {inProgressAssemblies}";
        }

        private string GetReportTitle()
        {
            if (cmbReportType.SelectedIndex == 0)
                return $"Отчёт по выработке сотрудников за {dtpMonth.Value:MMMM yyyy}";
            else
                return $"Отчёт по сборкам за период с {dtpDateFrom.Value:dd.MM.yyyy} по {dtpDateTo.Value:dd.MM.yyyy}";
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateReport();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportToCsv();
        }

        private void ExportToCsv()
        {
            if (_reportTable == null || _reportTable.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                string reportType = cmbReportType.SelectedIndex == 0 ? "WorkerReport" : "AssemblyReport";
                sfd.Filter = "CSV файлы (*.csv)|*.csv";
                sfd.FileName = $"{reportType}_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (System.IO.StreamWriter sw = new System.IO.StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8))
                        {
                            for (int i = 0; i < dgvReport.Columns.Count; i++)
                            {
                                if (dgvReport.Columns[i].Visible)
                                {
                                    sw.Write($"\"{dgvReport.Columns[i].HeaderText}\"");
                                    if (i < dgvReport.Columns.Count - 1)
                                        sw.Write(";");
                                }
                            }
                            sw.WriteLine();

                            foreach (DataGridViewRow row in dgvReport.Rows)
                            {
                                if (!row.IsNewRow)
                                {
                                    for (int i = 0; i < dgvReport.Columns.Count; i++)
                                    {
                                        if (dgvReport.Columns[i].Visible)
                                        {
                                            string value = row.Cells[i].Value?.ToString() ?? "";
                                            sw.Write($"\"{value.Replace("\"", "\"\"")}\"");
                                            if (i < dgvReport.Columns.Count - 1)
                                                sw.Write(";");
                                        }
                                    }
                                    sw.WriteLine();
                                }
                            }
                        }
                        MessageBox.Show($"Экспорт выполнен успешно!\nФайл: {sfd.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для печати", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDialog printDialog = new PrintDialog();
            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += (s, ev) =>
            {
                Bitmap bmp = new Bitmap(dgvReport.Width, dgvReport.Height);
                dgvReport.DrawToBitmap(bmp, new Rectangle(0, 0, dgvReport.Width, dgvReport.Height));
                ev.Graphics.DrawImage(bmp, 0, 0);
            };
            printDialog.Document = printDocument;

            if (printDialog.ShowDialog() == DialogResult.OK)
                printDocument.Print();
        }
    }
}