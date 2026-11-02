using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.Ulist.Application;

namespace IPWeb.Ulist.Infrastructure;

internal static class StandardWorkbookDataReader
{
    internal static (IReadOnlyList<StandardSourceTable> Tables, string SemanticHash) Read(
        string path, StandardWorkbookContract contract, ImportScope scope)
    {
        using var document = SpreadsheetDocument.Open(path, false);
        if (document.DocumentType != SpreadsheetDocumentType.Workbook)
            throw new ImportPackageException("UnsupportedWorkbookType");
        var workbook = document.WorkbookPart ?? throw new ImportPackageException("MissingWorkbook");
        var sheets = workbook.Workbook?.Sheets?.Elements<Sheet>().ToArray() ?? [];
        if (!sheets.Select(s => s.Name?.Value).SequenceEqual(contract.Sheets.Select(s => s.Name)))
            throw new ImportPackageException("WorkbookSheetsMismatch");
        var strings = workbook.SharedStringTablePart?.SharedStringTable?.Elements<SharedStringItem>()
            .Select(s => s.InnerText).ToArray() ?? [];
        var tables = new List<StandardSourceTable>();
        var identities = new HashSet<string>(StringComparer.Ordinal);
        using var semantic = new PackageTokenHash("ulist-semantic-v1\n");
        for (var index = 0; index < sheets.Length; index++)
        {
            var schema = contract.Sheets[index];
            var part = workbook.GetPartById(sheets[index].Id!.Value!) as WorksheetPart
                ?? throw new ImportPackageException("MissingWorksheet", schema.Name);
            var rows = new List<StandardSourceRow>();
            // Stream one row at a time: do not load 2.4M XML cells into a DOM.
            using var reader = OpenXmlReader.Create(part);
            var nextRow = 1;
            while (reader.Read())
            {
                if (!reader.IsStartElement) continue;
                if (reader.ElementType == typeof(MergeCell))
                    throw new ImportPackageException("MergedCellsNotAllowed", schema.Name);
                if (reader.ElementType != typeof(Row)) continue;
                var row = (Row)reader.LoadCurrentElement()!;
                if (row.RowIndex?.Value != nextRow)
                    throw new ImportPackageException("NonContiguousRows", schema.Name, nextRow);
                var values = ReadCells(row, schema, strings, nextRow == 1);
                if (nextRow == 1)
                {
                    if (!values.SequenceEqual(schema.Headers))
                        throw new ImportPackageException("WorkbookHeadersMismatch", schema.Name, 1);
                }
                else
                {
                    var source = new StandardSourceRow(schema, nextRow, values);
                    if (source.Provider is not ("HEDB" or "TVEDB") || string.IsNullOrEmpty(source.SourceRowId))
                        throw new ImportPackageException("InvalidSourceIdentity", schema.Name, nextRow);
                    if (!identities.Add(source.SourceRowId))
                        throw new ImportPackageException("DuplicateSourceRowId", schema.Name, nextRow);
                    if (source.Text("學年度") != scope.Year.ToString(CultureInfo.InvariantCulture) ||
                        source.Text("學期") != scope.Semester.ToString(CultureInfo.InvariantCulture) ||
                        source.Text("匯入版本") != scope.Section || source.Text("匯入批次") != scope.BatchId)
                        throw new ImportPackageException("RowScopeMismatch", schema.Name, nextRow);
                    semantic.Add(schema.Name, 's');
                    for (var column = 0; column < schema.Headers.Count; column++)
                        if (schema.Headers[column] != "匯入批次")
                            semantic.Add(values[column], schema.CellTypes[column] switch { "integer" => 'i', "decimal" => 'd', _ => 's' });
                    rows.Add(source);
                }
                nextRow++;
            }
            if (nextRow == 1) throw new ImportPackageException("MissingHeader", schema.Name);
            tables.Add(new(schema, rows.AsReadOnly()));
        }
        return (tables.AsReadOnly(), semantic.Finish());
    }

    private static string?[] ReadCells(Row row, StandardSheetSchema schema, string[] strings, bool header)
    {
        var values = new string?[schema.Headers.Count];
        var seen = new HashSet<int>();
        foreach (var cell in row.Elements<Cell>())
        {
            var reference = cell.CellReference?.Value ?? "";
            var split = 0;
            var column = 0;
            while (split < reference.Length && char.IsAsciiLetterUpper(reference[split]))
                column = checked(column * 26 + reference[split++] - 'A' + 1);
            if (column < 1 || column > schema.Headers.Count ||
                !uint.TryParse(reference.AsSpan(split), NumberStyles.None, CultureInfo.InvariantCulture, out var rowIndex) || rowIndex != row.RowIndex!.Value)
                throw new ImportPackageException("InvalidCellReference", schema.Name, checked((int)(row.RowIndex?.Value ?? 0)));
            column--;
            if (!seen.Add(column)) throw new ImportPackageException("DuplicateCell", schema.Name, (int)row.RowIndex.Value);
            if (cell.CellFormula is not null) throw new ImportPackageException("FormulaNotAllowed", schema.Name, (int)row.RowIndex.Value);
            var kind = header ? "text" : schema.CellTypes[column];
            var type = cell.DataType?.Value;
            string? value;
            if (type == CellValues.InlineString) value = cell.InlineString?.InnerText;
            else if (type == CellValues.SharedString)
            {
                if (!int.TryParse(cell.CellValue?.Text, NumberStyles.None, CultureInfo.InvariantCulture, out var shared) || shared < 0 || shared >= strings.Length)
                    throw new ImportPackageException("InvalidSharedString", schema.Name, (int)row.RowIndex.Value);
                value = strings[shared];
            }
            else if (type is null || type == CellValues.Number)
            {
                value = cell.CellValue?.Text;
                if (value is not null && (kind != "integer" || !int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out _)))
                    throw new ImportPackageException("CellEncodingMismatch", schema.Name, (int)row.RowIndex.Value);
            }
            else if (type == CellValues.String) value = cell.CellValue?.Text;
            else throw new ImportPackageException("UnsupportedCellType", schema.Name, (int)row.RowIndex.Value);
            // Decimal text (including the explicit '-' missing marker) is kept
            // intact; primitive parsing later decides row rejection/quality.
            values[column] = value;
        }
        return values;
    }
}
