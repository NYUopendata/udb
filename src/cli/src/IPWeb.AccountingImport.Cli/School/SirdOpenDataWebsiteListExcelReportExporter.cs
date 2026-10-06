using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Contracts.School;
using IPWeb.AccountingImport.Contracts.Accounting;
namespace IPWeb.AccountingImport.Cli.School;

public sealed class SirdOpenDataWebsiteListExcelReportExporter : ISirdOpenDataWebsiteListReportExporter
{
    public static string ResolvePath(ImportRequest request, SirdOpenDataWebsiteListReportOptions options) => options.ReportOutput ?? Path.Combine(Path.GetDirectoryName(Path.GetFullPath(request.FilePath))!, Path.GetFileNameWithoutExtension(request.FilePath) + ".url-report.xlsx");
    public static void ValidatePath(ImportRequest request, string original, SirdOpenDataWebsiteListReportOptions options)
    {
        var path = ResolvePath(request, options);
        if (!Path.IsPathFullyQualified(path) || !string.Equals(Path.GetExtension(path), ".xlsx", StringComparison.OrdinalIgnoreCase)) throw new IOException("報表必須是完整路徑的新 .xlsx 檔。");
        var full = Path.GetFullPath(path);
        if (new[] { original, request.FilePath, request.SourceManifestPath, request.OutputPath }.Where(p => !string.IsNullOrWhiteSpace(p)).Any(p => Path.GetFullPath(p!) == full) || File.Exists(full) || Directory.Exists(full)) throw new IOException("報表不得覆蓋原件、正規化檔、manifest、JSON 或既存檔案。");
        for (string? current = full; current is not null; current = Path.GetDirectoryName(current))
            if (new FileInfo(current).LinkTarget is not null) throw new IOException("報表路徑不得經過符號連結。");
        if (!Directory.Exists(Path.GetDirectoryName(full))) throw new DirectoryNotFoundException("報表目的目錄不存在。");
    }

    public SirdOpenDataWebsiteListReportResult Export(SirdOpenDataWebsiteListReportContext report, ImportRequest request, SirdOpenDataWebsiteListReportOptions options)
    {
        ValidatePath(request, report.Source.OriginalPath, options);
        var path = ResolvePath(request, options);
        var problems = report.Checks.Where(c => c.IsProblem).GroupBy(c => c.Request.SourceRowNumber).ToDictionary(g => g.Key, g => g.ToArray());
        using var buffer = new MemoryStream();
        using (var document = SpreadsheetDocument.Create(buffer, SpreadsheetDocumentType.Workbook, true))
        {
            var book = document.AddWorkbookPart();
            book.Workbook = new Workbook(new Sheets());
            var headers = report.Source.OriginalReportHeaders ?? report.Source.Headers.OrderBy(h=>h.Key).Select(h=>h.Value).ToArray();
            var originalRows=report.Source.OriginalReportRows ?? report.Source.Rows.Select(row=>new SirdOpenDataWebsiteListOriginalReportRow(row.RowNumber,report.Source.Headers.OrderBy(h=>h.Key).Select(h=>row.Cells.Single(c=>c.Column==h.Key).Value).ToArray())).ToArray();
            var rows = new List<IReadOnlyList<string>> { headers.Concat(["來源列號", "問題數", "問題摘要"]).ToArray() };
            foreach (var row in originalRows)
                if (problems.TryGetValue(row.RowNumber, out var issues))
                    rows.Add(row.Values.Concat([row.RowNumber.ToString(CultureInfo.InvariantCulture), issues.Length.ToString(CultureInfo.InvariantCulture), string.Join("；", issues.Select(i => i.Request.Field + "：" + i.Reason))]).ToArray());
            AddSheet(book, "問題資料", rows, 1);
            rows = [["來源列號", "學年度", "學校代碼", "學校名稱", "網址欄位", "網址類別", "原始網址", "請求網址", "檢查結果", "HTTP狀態碼", "原因說明", "最終網址", "檢查時間UTC", "耗時毫秒"]];
            rows.AddRange(report.Checks.Select(c => (IReadOnlyList<string>)new[] { c.Request.SourceRowNumber.ToString(CultureInfo.InvariantCulture), c.Request.Year, c.Request.SchoolId, c.Request.SchoolName, c.Request.Field, c.Request.Category, c.Request.RawUrl, c.RequestUrl, c.Result, c.HttpStatus?.ToString(CultureInfo.InvariantCulture) ?? "", c.Reason, c.FinalUrl ?? "", c.CheckedAtUtc.ToString("O", CultureInfo.InvariantCulture), c.DurationMilliseconds.ToString(CultureInfo.InvariantCulture) }));
            AddSheet(book, "網址檢查明細", rows, 2);
            book.Workbook.Save();
        }
        // Build the complete package before acquiring the new path; never truncate a user's file.
        using (var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { buffer.Position = 0; buffer.CopyTo(file); file.Flush(true); }
        return new(true, Path.GetFullPath(path), problems.Count, report.Checks.Count, null);
    }

    private static void AddSheet(WorkbookPart book, string name, IReadOnlyList<IReadOnlyList<string>> values, uint id)
    {
        var part = book.AddNewPart<WorksheetPart>();
        var data = new SheetData();
        foreach (var cells in values)
        {
            var row = new Row();
            foreach (var value in cells) row.Append(new Cell { DataType = CellValues.InlineString, InlineString = new InlineString(new Text(value) { Space = SpaceProcessingModeValues.Preserve }) });
            data.Append(row);
        }
        part.Worksheet = new Worksheet(data);
        book.Workbook.GetFirstChild<Sheets>()!.Append(new Sheet { Id = book.GetIdOfPart(part), SheetId = id, Name = name });
    }
}
