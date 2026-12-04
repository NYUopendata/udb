using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Domain.Campuses;
namespace IPWeb.Ulist.Infrastructure;

/// <summary>唯讀取得標準活頁簿的校區清單；不修改Python產物或其他工作表。</summary>
public sealed class StandardCampusReader
{
    private static readonly string[] Required = ["來源單位", "來源列識別碼", "校庫學校唯一識別碼", "校區名稱", "地址", "公函發送地"];

    public IReadOnlyList<CampusInput> Read(string path)
    {
        using var document = SpreadsheetDocument.Open(path, false);
        var workbook = document.WorkbookPart ?? throw new InvalidDataException("MissingWorkbook");
        var sheet = workbook.Workbook?.Sheets?.Elements<Sheet>().SingleOrDefault(s => s.Name?.Value == "校區")
            ?? throw new InvalidDataException("MissingCampusSheet");
        var part = (WorksheetPart)workbook.GetPartById(sheet.Id!.Value!);
        var worksheet = part.Worksheet ?? throw new InvalidDataException("MissingCampusWorksheet");
        if (worksheet.Descendants<MergeCell>().Any())
            throw new InvalidDataException("MergedCampusCells");
        var rows = worksheet.GetFirstChild<SheetData>()?.Elements<Row>().ToArray() ?? [];
        if (rows.Length == 0 || rows[0].RowIndex?.Value != 1)
            throw new InvalidDataException("MissingCampusHeader");
        var strings = workbook.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>().Select(s => s.InnerText).ToArray() ?? [];
        var headers = Cells(rows[0], strings);
        if (headers.Values.Any(string.IsNullOrEmpty) || headers.Values.Distinct(StringComparer.Ordinal).Count() != headers.Count || Required.Any(h => !headers.ContainsValue(h)))
            throw new InvalidDataException("InvalidCampusHeaders");
        var columns = headers.ToDictionary(p => p.Value!, p => p.Key, StringComparer.Ordinal);
        var result = new List<CampusInput>();
        foreach (var row in rows.Skip(1))
        {
            var cells = Cells(row, strings);
            if (cells.Values.All(string.IsNullOrEmpty)) continue;
            string? Get(string header) => cells.GetValueOrDefault(columns[header]);
            if (string.IsNullOrEmpty(Get("來源列識別碼")) || Get("來源單位") is not ("HEDB" or "TVEDB"))
                throw new InvalidDataException("InvalidCampusSourceIdentity");
            result.Add(new(Get("來源列識別碼")!, Get("來源單位")!, Get("校庫學校唯一識別碼") ?? "",
                Get("校區名稱"), Get("地址"), Get("公函發送地")));
        }
        return result.AsReadOnly();
    }

    private static Dictionary<string, string?> Cells(Row row, string[] strings)
    {
        var values = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var cell in row.Elements<Cell>())
        {
            if (cell.CellFormula is not null) throw new InvalidDataException("CampusFormulaNotAllowed");
            var reference = cell.CellReference?.Value ?? throw new InvalidDataException("MissingCellReference");
            var column = new string(reference.TakeWhile(char.IsAsciiLetterUpper).ToArray());
            if (column.Length == 0) throw new InvalidDataException("InvalidCellReference");
            var raw = cell.CellValue?.Text;
            string? value;
            if (cell.DataType?.Value == CellValues.InlineString) value = cell.InlineString?.InnerText;
            else if (cell.DataType?.Value == CellValues.SharedString && int.TryParse(raw, out var index) && index >= 0 && index < strings.Length) value = strings[index];
            else if (cell.DataType is null || cell.DataType.Value == CellValues.String || cell.DataType.Value == CellValues.Number) value = raw;
            else throw new InvalidDataException("UnsupportedCampusCellType");
            if (!values.TryAdd(column, value)) throw new InvalidDataException("DuplicateCampusCell");
        }
        return values;
    }
}
