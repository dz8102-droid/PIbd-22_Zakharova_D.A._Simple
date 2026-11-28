using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using Font = DocumentFormat.OpenXml.Spreadsheet.Font;
using Color = DocumentFormat.OpenXml.Spreadsheet.Color;

namespace ITCompanyTimeTracking.Builders
{
    public class ExcelBuilder
    {
        private readonly string _filePath;
        private readonly List<string[]> _rows = new();
        private string[] _headers = Array.Empty<string>();

        public ExcelBuilder(string filePath)
        {
            _filePath = filePath;
        }

        public ExcelBuilder AddHeading(string text)
        {
            _rows.Add(new[] { text });
            return this;
        }

        public ExcelBuilder AddTable(List<string[]> data, string[] headers)
        {
            _headers = headers;
            _rows.Add(headers);
            _rows.AddRange(data);
            return this;
        }

        public ExcelBuilder AddTotalRow(string label, params decimal[] values)
        {
            var totalRow = new List<string> { label };
            totalRow.AddRange(values.Select(v => v.ToString("F2")));
            _rows.Add(totalRow.ToArray());
            return this;
        }

        public void Save()
        {
            using var spreadsheetDocument = SpreadsheetDocument.Create(_filePath, SpreadsheetDocumentType.Workbook);
            var workbookPart = spreadsheetDocument.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            var sheetData = new SheetData();

            // Добавляем стили
            var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = CreateStylesheet();
            stylesPart.Stylesheet.Save();

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            var sheet = new Sheet { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Отчет" };
            sheets.Append(sheet);

            uint rowIndex = 1;
            bool isFirstDataRow = true;

            foreach (var row in _rows)
            {
                var dataRow = new Row { RowIndex = rowIndex };
                uint colIndex = 1;

                foreach (var cellText in row)
                {
                    var cell = new Cell
                    {
                        DataType = CellValues.String,
                        CellReference = GetCellReference(colIndex, rowIndex)
                    };

                    // Логика стилей:
                    // Если это строка с заголовками (совпадает с _headers) -> стиль заголовка (1)
                    // Если это строка ИТОГО -> стиль ИТОГО (2)
                    // Иначе -> обычный стиль с границами (3)
                    if (isFirstDataRow && row.SequenceEqual(_headers))
                    {
                        cell.StyleIndex = 1; // Заголовок
                        isFirstDataRow = false;
                    }
                    else if (cellText.StartsWith("ИТОГО"))
                    {
                        cell.StyleIndex = 2; // Итого
                    }
                    else
                    {
                        cell.StyleIndex = 3; // Данные с границами
                    }

                    cell.CellValue = new CellValue(cellText);
                    dataRow.AppendChild(cell);
                    colIndex++;
                }
                sheetData.AppendChild(dataRow);
                rowIndex++;
            }

            // Настройка ширины колонок
            var columns = new Columns();
            for (int i = 0; i < _headers.Length; i++)
            {
                columns.Append(new Column { Min = (uint)(i + 1), Max = (uint)(i + 1), Width = 25, CustomWidth = true });
            }
            worksheetPart.Worksheet = new Worksheet(columns, sheetData);
            workbookPart.Workbook.Save();
        }

        private Stylesheet CreateStylesheet()
        {
            var fonts = new Fonts(
                new Font(new FontSize { Val = 11 }), // 0: Обычный
                new Font(new Bold(), new FontSize { Val = 12 }), // 1: Жирный (Заголовок)
                new Font(new Bold(), new FontSize { Val = 11 })  // 2: Жирный (Итого)
            );

            var fills = new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }), // 0: Дефолт
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 }), // 1: Дефолт
                new Fill(new PatternFill(new ForegroundColor { Rgb = "FFD3D3D3" }) { PatternType = PatternValues.Solid }) // 2: Серый фон для заголовка
            );

            var borders = new Borders(
                new Border(), // 0: Без границ
                new Border(   // 1: Границы для всех ячеек
                    new LeftBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new RightBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new TopBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin },
                    new BottomBorder(new Color { Auto = true }) { Style = BorderStyleValues.Thin }
                )
            );

            var cellFormats = new CellFormats(
                new CellFormat(), // 0: Дефолт
                new CellFormat { FontId = 1, FillId = 2, BorderId = 1, ApplyFont = true, ApplyFill = true, ApplyBorder = true, Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center } }, // 1: Заголовок (Жирный, Серый, По центру)
                new CellFormat { FontId = 2, BorderId = 1, ApplyFont = true, ApplyBorder = true, Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Right } }, // 2: Итого (Жирный, Границы)
                new CellFormat { BorderId = 1, ApplyBorder = true } // 3: Обычные данные (Границы)
            );

            return new Stylesheet(fonts, fills, borders, cellFormats);
        }

        private static string GetCellReference(uint col, uint row)
        {
            string columnName = "";
            while (col > 0)
            {
                col--;
                columnName = (char)('A' + col % 26) + columnName;
                col /= 26;
            }
            return columnName + row;
        }
    }
}