using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using System.Collections.Generic;

namespace ITCompanyTimeTracking.Builders
{
    public class PdfBuilder
    {
        private readonly Document _document;
        private readonly Section _section;

        public PdfBuilder(string title)
        {
            _document = new Document();
            _document.Info.Title = title;
            _section = _document.AddSection();
            _section.PageSetup.PageFormat = PageFormat.A4;
        }

        public PdfBuilder AddHeading(string text)
        {
            var p = _section.AddParagraph(text);
            p.Format.Font.Bold = true;
            p.Format.Font.Size = 16;
            p.Format.SpaceAfter = 10;
            return this;
        }

        public PdfBuilder AddText(string text)
        {
            _section.AddParagraph(text);
            return this;
        }

        public PdfBuilder AddPieChart(Dictionary<string, decimal> data, string title)
        {
            var titleParagraph = _section.AddParagraph(title);
            titleParagraph.Format.Font.Bold = true;
            titleParagraph.Format.Font.Size = 14;
            titleParagraph.Format.SpaceAfter = 5;

            var chart = _section.AddChart(ChartType.Pie2D);
            chart.Width = Unit.FromCentimeter(15);
            chart.Height = Unit.FromCentimeter(10);

            var series = chart.SeriesCollection.AddSeries();
            foreach (var item in data)
            {
                series.Add((double)item.Value);
            }

            var xSeries = chart.XValues.AddXSeries();
            foreach (var item in data)
            {
                xSeries.Add(item.Key);
            }

            // ДОБАВЛЯЕМ ЛЕГЕНДУ (подписи цветов справа)
            var legend = chart.RightArea.AddLegend();
            legend.Format.Font.Size = 10;

            return this;
        }

        public void Save(string filePath)
        {
            var renderer = new PdfDocumentRenderer();
            renderer.Document = _document;
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filePath);
        }
    }
}