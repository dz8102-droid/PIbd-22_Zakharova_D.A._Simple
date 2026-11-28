using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using Color = DocumentFormat.OpenXml.Wordprocessing.Color;

namespace ITCompanyTimeTracking.Builders
{
    public class WordBuilder
    {
        private readonly string _filePath;
        private readonly WordprocessingDocument _wordDocument;
        private readonly MainDocumentPart _mainPart;
        private readonly Document _document;
        private readonly Body _body;

        public WordBuilder(string filePath)
        {
            _filePath = filePath;
            _wordDocument = WordprocessingDocument.Create(_filePath, WordprocessingDocumentType.Document);
            _mainPart = _wordDocument.AddMainDocumentPart();
            _mainPart.Document = new Document();
            _document = _mainPart.Document;
            _body = _document.AppendChild(new Body());
        }

        public WordBuilder AddHeading(string text)
        {
            var paragraph = new Paragraph();
            var run = new Run(new Text(text));

            // Красивый заголовок: жирный, 16pt, темно-синий, по центру
            run.RunProperties = new RunProperties(
                new Bold(),
                new FontSize { Val = "32" }, // 16pt
                new Color { Val = "2F5496" }
            );

            paragraph.AppendChild(run);
            paragraph.ParagraphProperties = new ParagraphProperties(
                new Justification { Val = JustificationValues.Center },
                new SpacingBetweenLines { After = "200" } // Отступ снизу
            );

            _body.AppendChild(paragraph);
            return this;
        }

        public WordBuilder AddText(string text)
        {
            var paragraph = new Paragraph(new Run(new Text(text)));
            paragraph.ParagraphProperties = new ParagraphProperties(
                new SpacingBetweenLines { After = "100" }
            );
            _body.AppendChild(paragraph);
            return this;
        }

        public WordBuilder AddTable(List<string[]> rows, string[] headers)
        {
            var table = new Table();

            // Делаем таблицу на всю ширину страницы
            var tblProps = new TableProperties(
                new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct },
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4, Color = "A6A6A6" },
                    new BottomBorder { Val = BorderValues.Single, Size = 4, Color = "A6A6A6" },
                    new LeftBorder { Val = BorderValues.Single, Size = 4, Color = "A6A6A6" },
                    new RightBorder { Val = BorderValues.Single, Size = 4, Color = "A6A6A6" },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4, Color = "A6A6A6" },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4, Color = "A6A6A6" }
                )
            );
            table.AppendChild(tblProps);

            // Заголовок таблицы (жирный, с серым фоном)
            var headerRow = new TableRow();
            foreach (var h in headers)
            {
                var cell = new TableCell(new Paragraph(new Run(new Text(h))
                {
                    RunProperties = new RunProperties(new Bold())
                }));

                cell.TableCellProperties = new TableCellProperties(
                    new Shading { Fill = "D9E2F3", Val = ShadingPatternValues.Clear }, // Светло-голубой фон
                    new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Center }
                );
                headerRow.AppendChild(cell);
            }
            table.AppendChild(headerRow);

            // Данные
            foreach (var row in rows)
            {
                var tr = new TableRow();
                foreach (var cellText in row)
                {
                    tr.AppendChild(new TableCell(new Paragraph(new Run(new Text(cellText ?? "")))));
                }
                table.AppendChild(tr);
            }

            _body.AppendChild(table);

            // Добавляем пустой абзац после таблицы для отступа
            _body.AppendChild(new Paragraph());

            return this;
        }

        public void Save()
        {
            _mainPart.Document.Save();
            _wordDocument.Dispose();
        }
    }
}