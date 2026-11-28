using ITCompanyTimeTracking.Forms.Contracts;
using ITCompanyTimeTracking.Forms.Employees;
using ITCompanyTimeTracking.Forms.Positions;
using ITCompanyTimeTracking.Forms.Projects;
using ITCompanyTimeTracking.Forms.TimeRecords;
using Unity;
using System.Linq;
using System.Windows.Forms;

namespace ITCompanyTimeTracking.Forms
{
    public partial class FormMain : Form
    {
        private readonly IUnityContainer _container;

        public FormMain(IUnityContainer container)
        {
            _container = container;
            InitializeComponent();
            Text = "IT Company Time Tracking";

            // Старые обработчики (они у тебя работают, так как имена совпадают)
            должностиToolStripMenuItem.Click += (_, _) => _container.Resolve<FormPositions>().ShowDialog();
            сотрудникиToolStripMenuItem.Click += (_, _) => _container.Resolve<FormEmployees>().ShowDialog();
            проектыToolStripMenuItem.Click += (_, _) => _container.Resolve<FormProjects>().ShowDialog();
            учётВремениToolStripMenuItem.Click += (_, _) => _container.Resolve<FormTimeRecords>().ShowDialog();
            контрактыToolStripMenuItem.Click += (_, _) => _container.Resolve<FormContracts>().ShowDialog();

            // --- Добавляем пункты в меню "Отчеты" ---
            // Ищем пункт, в тексте которого есть "Отчеты" (или его кракозябры)
            var reportsMenu = menuStrip1.Items.OfType<ToolStripMenuItem>()
                .FirstOrDefault(item => item.Text.Contains("Отч") || item.Text.Contains("–Њ—В—З"));

            if (reportsMenu != null)
            {
                // Создаем подпункты
                var wordItem = new ToolStripMenuItem("Выгрузка в Word");
                wordItem.Click += (_, _) => _container.Resolve<FormWordReport>().ShowDialog();

                var excelItem = new ToolStripMenuItem("Выгрузка в Excel");
                excelItem.Click += (_, _) => _container.Resolve<FormExcelReport>().ShowDialog();

                var pdfItem = new ToolStripMenuItem("Диаграмма в PDF");
                pdfItem.Click += (_, _) => _container.Resolve<FormPdfReport>().ShowDialog();

                // Добавляем их в меню
                reportsMenu.DropDownItems.Add(wordItem);
                reportsMenu.DropDownItems.Add(excelItem);
                reportsMenu.DropDownItems.Add(pdfItem);
            }
        }
    }
}