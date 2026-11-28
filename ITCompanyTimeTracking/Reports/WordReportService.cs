using ITCompanyTimeTracking.Builders;
using ITCompanyTimeTracking.Repositories;
using Serilog;
using System;
using System.Linq;

namespace ITCompanyTimeTracking.Reports
{
    public class WordReportService
    {
        private readonly IEmployeeRepository _empRepo;
        private readonly IProjectRepository _projRepo;
        private readonly IPositionRepository _posRepo;

        public WordReportService(IEmployeeRepository empRepo, IProjectRepository projRepo, IPositionRepository posRepo)
        {
            _empRepo = empRepo;
            _projRepo = projRepo;
            _posRepo = posRepo;
        }

        public void Generate(string path, bool includeEmployees, bool includeProjects, bool includePositions)
        {
            Log.Information("Начало генерации Word отчета. Сотрудники: {Emp}, Проекты: {Proj}, Должности: {Pos}",
                includeEmployees, includeProjects, includePositions);

            var builder = new WordBuilder(path);
            builder.AddHeading("Справочники IT-компании");

            if (includeEmployees)
            {
                builder.AddHeading("Сотрудники");
                var emps = _empRepo.ReadEmployees()
                    .Select(e => new[] { e.Id.ToString(), e.FullName, e.PositionId.ToString(), e.HireDate.ToShortDateString() })
                    .ToList();
                builder.AddTable(emps, new[] { "ID", "ФИО", "Должность ID", "Дата найма" });
            }
            if (includeProjects)
            {
                builder.AddHeading("Проекты");
                var projs = _projRepo.ReadProjects()
                    .Select(p => new[] { p.Id.ToString(), p.Name, p.ProjectType.ToString(), p.StartDate.ToShortDateString() })
                    .ToList();
                builder.AddTable(projs, new[] { "ID", "Название", "Тип", "Дата старта" });
            }
            if (includePositions)
            {
                builder.AddHeading("Должности");
                var pos = _posRepo.ReadPositions()
                    .Select(p => new[] { p.Id.ToString(), p.Name, p.BaseHourlyRate.ToString("F2") })
                    .ToList();
                builder.AddTable(pos, new[] { "ID", "Название", "Ставка" });
            }

            builder.Save();
            Log.Information("Word отчет успешно сохранен: {Path}", path);
        }
    }
}