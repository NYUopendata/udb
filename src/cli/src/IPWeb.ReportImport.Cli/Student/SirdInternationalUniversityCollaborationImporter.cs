using System.Globalization;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.ReportImport.Cli.Accounting;

namespace IPWeb.ReportImport.Cli.Student;

/// <summary>
/// 學11／研8 → SIRD_INTERNATIONAL_UNIVERSITY_COLLABORATION（D12）。
/// 讀檔、表頭與驗證沿用國際合作（COOPERATION）命令；業務規則依舊版 FrmSirdInternationalUniversityCollaboration：
/// 每列展開 3 項，金額原樣存 NT，空白為 null（不補 0），舊版配號 bug 不移植。
/// </summary>
public sealed class SirdInternationalUniversityCollaborationImporter(
    SirdInternationalUniversityCooperationWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    ISirdInternationalUniversityCollaborationPersistence persistence)
{
    public const string TableName = "SIRD_INTERNATIONAL_UNIVERSITY_COLLABORATION";
    public const int MaxAmountLength = 15;
    public const string PartnerItem = "PartnerUiveristy"; // 舊資料拼字，保留
    public const string DualDegreeItem = "JointDualDegree";
    public const string ExchangeItem = "AcademicExchange";

    public SirdInternationalUniversityCooperationImportOutcome Import(SirdInternationalUniversityCooperationImportRequest request)
    {
        var traces = new List<SirdInternationalUniversityCooperationStageTrace>();
        var sourceRowCount = 0;
        try
        {
            var source = reader.Read(request);
            sourceRowCount = source.Rows.Count;
            traces.Add(new("ReadSource", 1, source.Rows.Count));
            // 與國際合作命令 Validate 階段相同的檢查（分析器規定階段只能由管線執行，故不直接呼叫該階段）。
            var missing = new List<SirdInternationalUniversityCooperationValidationIssue>();
            if (source.Headers.Count == 0) missing.Add(new("MissingHeaderRow", "Header row is required.", null, null));
            if (source.Rows.Count == 0) missing.Add(new("MissingDataRows", "At least one data row is required.", null, null));
            if (missing.Count > 0) throw new SirdInternationalUniversityCooperationImportException(missing);
            var validated = new SirdInternationalUniversityCooperationValidatedSourceWorkbook(
                source, SirdInternationalUniversityCooperationHeaderMapBuilder.Build(source.Headers));
            traces.Add(new("Validate", source.Rows.Count, validated.Source.Rows.Count));
            var ruled = ApplyBusinessRules(validated, universityKeyResolver);
            traces.Add(new("ApplyBusinessRules", validated.Source.Rows.Count, ruled.Count));
            var plan = PrepareWrite(ruled, request.Target == SirdInternationalUniversityCooperationPersistenceTarget.Json, universityKeyResolver.Mode);
            traces.Add(new("ShapeTarget", ruled.Count, plan.Rows.Count));
            traces.Add(new("PrepareWrite", plan.Rows.Count, plan.Rows.Count));
            var result = persistence.Commit(plan, request);
            traces.Add(new("Commit", plan.Rows.Count, result.CommittedRowCount));
            traces.Add(new("ProjectResult", plan.Rows.Count, result.PreparedRowCount));
            return new(true, TableName, sourceRowCount, result.PreparedRowCount, traces, [], result);
        }
        catch (SirdInternationalUniversityCooperationImportException ex)
        {
            return new(false, TableName, sourceRowCount, 0, traces, ex.Issues, null);
        }
        catch (AccountingImportException ex)
        {
            return new(false, TableName, sourceRowCount, 0, traces,
                ex.Issues.Select(static i => new SirdInternationalUniversityCooperationValidationIssue(i.Code, i.Message, i.SourceRowNumber, i.Field)).ToArray(), null);
        }
    }

    public static IReadOnlyList<SirdInternationalUniversityCollaborationRuledRow> ApplyBusinessRules(
        SirdInternationalUniversityCooperationValidatedSourceWorkbook input, IUniversityKeyResolver resolver)
    {
        var rows = new List<SirdInternationalUniversityCollaborationRuledRow>();
        var issues = new List<SirdInternationalUniversityCooperationValidationIssue>();
        var dataSource = InferDataSource(input.Source.FilePath);
        foreach (var row in input.Source.Rows)
        {
            try
            {
                string Get(SirdInternationalUniversityCooperationField f) =>
                    input.HeaderMap.TryGetValue(f, out var i) && i < row.Cells.Count ? row.Cells[i].Trim() : string.Empty;
                var n = row.RowNumber;
                var year = ParseYear(Get(SirdInternationalUniversityCooperationField.Year), n);
                var universityId = Required(Get(SirdInternationalUniversityCooperationField.UniversityId), n, SirdInternationalUniversityCooperationField.UniversityId);
                universityId = UniversityCode.FromText(universityId);
                var universityKey = resolver.Resolve(universityId, n);
                if (string.IsNullOrWhiteSpace(universityKey))
                    throw Fail("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", n, SirdInternationalUniversityCooperationField.UniversityId);
                var nationId = Required(Get(SirdInternationalUniversityCooperationField.NationId), n, SirdInternationalUniversityCooperationField.NationId);
                var amount = Get(SirdInternationalUniversityCooperationField.ExchangeProgrammeAmount);
                if (amount.Length > MaxAmountLength)
                    throw Fail("AmountTooLong", $"Amount '{amount}' exceeds {MaxAmountLength} characters.", n, SirdInternationalUniversityCooperationField.ExchangeProgrammeAmount);
                rows.Add(new(n, year, dataSource, universityId, universityKey, nationId,
                    ParseCount(Get(SirdInternationalUniversityCooperationField.PartnerCount), n, SirdInternationalUniversityCooperationField.PartnerCount),
                    ParseCount(Get(SirdInternationalUniversityCooperationField.DualDegreeCount), n, SirdInternationalUniversityCooperationField.DualDegreeCount),
                    ParseCount(Get(SirdInternationalUniversityCooperationField.ExchangeProgrammeCount), n, SirdInternationalUniversityCooperationField.ExchangeProgrammeCount),
                    amount.Length == 0 ? null : amount));
            }
            catch (SirdInternationalUniversityCooperationImportException ex) { issues.AddRange(ex.Issues); }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static i => new SirdInternationalUniversityCooperationValidationIssue(i.Code, i.Message, i.SourceRowNumber, i.Field)));
            }
        }
        if (issues.Count > 0) throw new SirdInternationalUniversityCooperationImportException(issues);
        return rows;
    }

    /// <summary>每列固定展開 3 項（不依第一列推算項目數）。</summary>
    public static SirdInternationalUniversityCollaborationWritePlan PrepareWrite(
        IReadOnlyList<SirdInternationalUniversityCollaborationRuledRow> rows, bool dryRun, string universityResolutionMode)
    {
        var planRows = rows.SelectMany(static r => new (string Item, int? Count, string? Nt)[]
            {
                (PartnerItem, r.PartnerCount, "-"),
                (DualDegreeItem, r.DualDegreeCount, "-"),
                (ExchangeItem, r.ExchangeProgrammeCount, r.ExchangeProgrammeAmount),
            }.Select(x => (Row: r, x.Item, x.Count, x.Nt)))
            .Select((x, i) => new SirdInternationalUniversityCollaborationWritePlanRow(
                i, x.Row.SourceRowNumber, x.Row.Year, x.Row.DataSource, x.Row.UniversityKey, x.Row.NationId, x.Item, x.Count, x.Nt))
            .ToArray();
        return new(TableName, dryRun, universityResolutionMode, planRows);
    }

    private static int ParseYear(string raw, int row)
    {
        var s = raw.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) && v >= 0
            ? v : throw Fail("InvalidYear", $"Invalid year '{raw}'.", row, SirdInternationalUniversityCooperationField.Year);
    }

    private static string Required(string value, int row, SirdInternationalUniversityCooperationField field)
        => !string.IsNullOrWhiteSpace(value) ? value : throw Fail("MissingCellValue", $"Missing required value for {field}.", row, field);

    /// <summary>空白為 null（D12）；整數或小數字串（小數無條件捨去）；負數或非數字拒絕。</summary>
    public static int? ParseCount(string raw, int row, SirdInternationalUniversityCooperationField field)
    {
        var s = raw.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (s.Length == 0) return null;
        if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v) && v >= 0) return v;
        if (decimal.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var d) && d >= 0 && decimal.Truncate(d) <= int.MaxValue)
            return decimal.ToInt32(decimal.Truncate(d));
        throw Fail("InvalidCount", $"Invalid count '{raw}'.", row, field);
    }

    private static string InferDataSource(string filePath)
    {
        // 路徑同時含高教／校庫與技職／技專標記時無法判定，拒絕（審查 2026-11-24：避免技專檔被判成高教）。
        var p = Path.GetFullPath(filePath);
        var he = p.Contains("高教", StringComparison.Ordinal) || p.Contains("校庫", StringComparison.Ordinal);
        var tv = p.Contains("技職", StringComparison.Ordinal) || p.Contains("技專", StringComparison.Ordinal);
        if (he && tv) throw Fail("AmbiguousDataSource", $"Path '{filePath}' contains both HEDB and TVEDB markers.", null, null);
        if (he) return "HEDB";
        if (tv) return "TVEDB";
        throw Fail("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null);
    }

    private static SirdInternationalUniversityCooperationImportException Fail(string code, string message, int? row, SirdInternationalUniversityCooperationField? field)
        => new([new(code, message, row, field?.ToString())]);
}
