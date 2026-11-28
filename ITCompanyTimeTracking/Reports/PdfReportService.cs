using ITCompanyTimeTracking.Builders;
using ITCompanyTimeTracking.Repositories;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ITCompanyTimeTracking.Reports
{
    public class PdfReportService
    {
        private readonly ITimeRecordRepository _trRepo;
        private readonly IProjectRepository _projRepo;

        public PdfReportService(ITimeRecordRepository trRepo, IProjectRepository projRepo)
        {
            _trRepo = trRepo;
            _projRepo = projRepo;
        }

        public void Generate(string path, DateTime from, DateTime to)
        {
            Log.Information("Начало генерации PDF отчета за период с {From} по {To}", from, to);

            var builder = new PdfBuilder("Отчет по проектам");
            builder.AddHeading("Распределение часов по проектам");
            builder.AddText($"Период: {from.ToShortDateString()} - {to.ToShortDateString()}");

            var start = from.Date;
            var end = to.Date.AddDays(1).AddTicks(-1);

            var records = _trRepo.ReadTimeRecords()
                .Where(r => r.WorkDate >= start && r.WorkDate <= end)
                .ToList();

            Log.Information("Найдено записей за период: {Count}", records.Count);

            if (!records.Any())
            {
                builder.AddText("Нет данных о работе за выбранный период.");
                builder.Save(path);
                return;
            }

            var projects = _projRepo.ReadProjects().ToDictionary(p => p.Id, p => p.Name);

            var data = records
                .GroupBy(r => r.ProjectId)
                .Select(g => new {
                    Name = projects.ContainsKey(g.Key) ? projects[g.Key] : $"Project {g.Key}",
                    Hours = g.Sum(x => x.HoursWorked)
                })
                .ToDictionary(x => x.Name, x => x.Hours);

            builder.AddPieChart(data, "Часы по проектам");
            builder.Save(path);
            Log.Information("PDF отчет успешно сохранен: {Path}", path);
        }
    }
}