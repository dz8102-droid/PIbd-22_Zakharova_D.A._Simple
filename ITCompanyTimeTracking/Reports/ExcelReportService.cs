using ITCompanyTimeTracking.Builders;
using ITCompanyTimeTracking.Repositories;
using Serilog;
using System;
using System.Linq;

namespace ITCompanyTimeTracking.Reports
{
    public class ExcelReportService
    {
        private readonly ITimeRecordRepository _trRepo;
        private readonly IProjectRepository _projRepo;

        public ExcelReportService(ITimeRecordRepository trRepo, IProjectRepository projRepo)
        {
            _trRepo = trRepo;
            _projRepo = projRepo;
        }

        public void Generate(string path, DateTime from, DateTime to)
        {
            Log.Information("Начало генерации Excel отчета за период с {From} по {To}", from, to);

            var builder = new ExcelBuilder(path);
            builder.AddHeading("Отчет по трудозатратам");

            var records = _trRepo.ReadTimeRecords()
                .Where(r => r.WorkDate >= from && r.WorkDate <= to)
                .ToList();

            var projects = _projRepo.ReadProjects().ToDictionary(p => p.Id, p => p.Name);

            var grouped = records
                .GroupBy(r => r.ProjectId)
                .Select(g => new {
                    Project = projects.ContainsKey(g.Key) ? projects[g.Key] : $"Project {g.Key}",
                    TotalHours = g.Sum(x => x.HoursWorked),
                    OvertimeHours = g.Where(x => (x.BonusType & Entities.Enums.BonusType.Overtime) != 0).Sum(x => x.HoursWorked)
                })
                .ToList();

            var data = grouped.Select(g => new[] {
                g.Project,
                g.TotalHours.ToString("F2"),
                g.OvertimeHours.ToString("F2")
            }).ToList();

            builder.AddTable(data, new[] { "Проект", "Всего часов", "Сверхурочные" });

            var totalHours = grouped.Sum(g => g.TotalHours);
            var totalOvertime = grouped.Sum(g => g.OvertimeHours);
            builder.AddTotalRow("ИТОГО", totalHours, totalOvertime);

            builder.Save();
            Log.Information("Excel отчет успешно сохранен: {Path}", path);
        }
    }
}