using ITCompanyTimeTracking.Reports;
using Serilog;
using System;
using System.Windows.Forms;

namespace ITCompanyTimeTracking.Forms
{
    public partial class FormWordReport : Form
    {
        private readonly WordReportService _service;

        public FormWordReport(WordReportService service)
        {
            _service = service;
            InitializeComponent();
            btnGenerate.Click += BtnGenerate_Click;
        }

        private void BtnGenerate_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog { Filter = "Word Document|*.docx" };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                _service.Generate(sfd.FileName, chkEmployees.Checked, chkProjects.Checked, chkPositions.Checked);
                MessageBox.Show("Отчет успешно сформирован!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка при формировании Word отчета");
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}