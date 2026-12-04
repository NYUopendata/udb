using System.Xml;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Application;

namespace IPWeb.Ulist.Infrastructure;

/// <summary>依舊行政報表欄序寫出單一Excel；全為文字，空工作表省略，既存檔案不覆寫。</summary>
public sealed class ErrorReportWorkbookWriter
{
    /// <returns>有資料並成功發布檔案為true；全部工作表無資料時為false且不建立檔案。</returns>
    public bool Write(string path, IReadOnlyList<ErrorReportSheet> sheets)
    {
        if (sheets.Select(s => s.Definition.Id).Distinct(StringComparer.Ordinal).Count() != sheets.Count)
            throw new ArgumentException("DuplicateErrorReportSheet");
        var selected = ErrorReportCatalog.All.Concat(ErrorReportCatalog.Supplemental)
            .Select(d => sheets.SingleOrDefault(s => s.Definition.Id == d.Id))
            .Where(s => s is { Rows.Count: > 0 }).Cast<ErrorReportSheet>().ToArray();
        foreach (var sheet in selected)
        {
            if (sheet.Rows.Count > 1_048_575) throw new ArgumentException("ErrorReportRowLimitExceeded");
            foreach (var row in sheet.Rows)
                foreach (var value in row)
                {
                    if (value?.Length > 32_767) throw new ArgumentException("ErrorReportCellLimitExceeded");
                    if (value is not null) XmlConvert.VerifyXmlChars(value);
                }
        }
        var target = Path.GetFullPath(path);
        if (File.Exists(target) || Directory.Exists(target)) throw new ArgumentException("ErrorReportOutputExists");
        if (selected.Length == 0) return false;
        var parent = Path.GetDirectoryName(target)!;
        // Directory lifecycle and multi-workbook atomic publication belong to the caller.
        if (!Directory.Exists(parent)) throw new DirectoryNotFoundException();
        var temporary = Path.Combine(parent, ".ulist-errors-" + Guid.NewGuid().ToString("N") + ".xlsx");
        try
        {
            var options = new FileStreamOptions
            {
                Mode = FileMode.CreateNew, Access = FileAccess.ReadWrite, Share = FileShare.None
            };
            if (!OperatingSystem.IsWindows()) options.UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite;
            using (var stream = new FileStream(temporary, options))
            using (var document = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook))
            {
                var workbook = document.AddWorkbookPart();
                workbook.Workbook = new Workbook(new Sheets());
                uint id = 0;
                foreach (var sheet in selected)
                {
                    var part = workbook.AddNewPart<WorksheetPart>();
                    using (var writer = OpenXmlWriter.Create(part))
                    {
                        writer.WriteStartElement(new Worksheet());
                        writer.WriteStartElement(new SheetData());
                        WriteRow(writer, sheet.Definition.Headers, 1);
                        uint rowIndex = 2;
                        foreach (var row in sheet.Rows) WriteRow(writer, row, rowIndex++);
                        writer.WriteEndElement();
                        writer.WriteEndElement();
                    }
                    workbook.Workbook.Sheets!.Append(new Sheet
                    {
                        Id = workbook.GetIdOfPart(part), SheetId = ++id, Name = sheet.Definition.SheetName
                    });
                }
                workbook.Workbook.Save();
            }
            File.Move(temporary, target, overwrite: false);
            return true;
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    private static void WriteRow(OpenXmlWriter writer, IEnumerable<string?> values, uint index)
    {
        writer.WriteStartElement(new Row { RowIndex = index });
        foreach (var value in values)
            writer.WriteElement(new Cell(new InlineString(new Text(value ?? " ")
            {
                Space = SpaceProcessingModeValues.Preserve
            })) { DataType = CellValues.InlineString });
        writer.WriteEndElement();
    }
}
