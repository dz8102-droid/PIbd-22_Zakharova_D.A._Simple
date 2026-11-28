using ITCompanyTimeTracking.Reports;
using Serilog;
using System;
using System.Windows.Forms;

namespace ITCompanyTimeTracking.Forms
{
    public partial class FormExcelReport : Form
    {
        private readonly ExcelReportService _service;

        public FormExcelReport(ExcelReportService service)
        {
            _service = service;
            InitializeComponent();
            btnGenerate.Click += BtnGenerate_Click;
        }

        private void BtnGenerate_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog { Filter = "Excel Workbook|*.xlsx" };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                _service.Generate(sfd.FileName, dtpFrom.Value, dtpTo.Value);
                MessageBox.Show("Отчет успешно сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка при формировании Excel отчета");
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}