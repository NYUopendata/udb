using System.Collections.ObjectModel;

namespace IPWeb.Ulist.Application;

public sealed record ImportScope(int Year, int Semester, string Section, string BatchId);
public sealed record SourceOrigin(string SourceRowId, string Provider, string SourceId,
    string SourceSheet, int SourceRow, string StandardSheet, int? StandardRow,
    string Disposition, IReadOnlyList<SourceRepresentationIssue> Issues);
public sealed record SourceRepresentationIssue(int Column, string? Target, string Code);

/// <summary>標準表的欄名、欄序及宣告型別；空值不代表欄位不存在。</summary>
public sealed class StandardSheetSchema
{
    public string Name { get; }
    public IReadOnlyList<string> Headers { get; }
    public IReadOnlyList<string> CellTypes { get; }
    private readonly IReadOnlyDictionary<string, int> columns;
    public StandardSheetSchema(string name, IEnumerable<string> headers, IEnumerable<string> cellTypes)
    {
        Name = name;
        Headers = Array.AsReadOnly(headers.ToArray());
        CellTypes = Array.AsReadOnly(cellTypes.ToArray());
        if (Headers.Count != CellTypes.Count || Headers.Distinct(StringComparer.Ordinal).Count() != Headers.Count)
            throw new ArgumentException("InvalidSheetSchema");
        columns = new ReadOnlyDictionary<string, int>(Headers.Select((h, i) => (h, i)).ToDictionary(p => p.h, p => p.i, StringComparer.Ordinal));
    }
    public int Column(string header) => columns[header];
}

/// <summary>一筆來源列獨立保留；值相同或外部教師ID相同不會使列合併。</summary>
public sealed class StandardSourceRow
{
    public StandardSheetSchema Schema { get; }
    public int RowNumber { get; }
    public IReadOnlyList<string?> Values { get; }
    public string SourceRowId => Text("來源列識別碼");
    public string Provider => Text("來源單位");
    public StandardSourceRow(StandardSheetSchema schema, int rowNumber, IEnumerable<string?> values)
    {
        Schema = schema;
        RowNumber = rowNumber;
        Values = Array.AsReadOnly(values.ToArray());
        if (Values.Count != schema.Headers.Count) throw new ArgumentException("InvalidRowWidth");
    }
    public string? this[string header] => Values[Schema.Column(header)];
    public string Text(string header) => this[header] ?? "";
}

public sealed record StandardSourceTable(StandardSheetSchema Schema, IReadOnlyList<StandardSourceRow> Rows);
public sealed record VerifiedImportPackage(ImportScope Scope, string ManifestSha256, string ContentFingerprint,
    string SemanticSha256, IReadOnlyList<StandardSourceTable> Tables,
    IReadOnlyDictionary<string, SourceOrigin> Origins, IReadOnlyDictionary<string, string> ArtifactHashes);

public interface IStandardImportPackageReader
{
    VerifiedImportPackage Read(string workbookPath, string manifestPath, ImportScope expectedScope);
}
