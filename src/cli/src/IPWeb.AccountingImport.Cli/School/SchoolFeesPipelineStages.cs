using System.Globalization;
using System.Text;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.School;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class SchoolFeesReadSourceStage(SchoolFeesWorksheetReader reader, IUniversityQueryService universities, ISchoolFeesSystemQueryService systems, AccountingSeedPipelineContext? context = null)
    : IReadSourceStage<ImportRequest, SchoolFeesSource>
{
    public SchoolFeesSource Execute(ImportRequest input)
    {
        var workbook = reader.Read(input);
        var universityCache = new Dictionary<string, string>(StringComparer.Ordinal);
        var codeCache = new Dictionary<string, string>(StringComparer.Ordinal);
        var nameCache = new Dictionary<string, string>(StringComparer.Ordinal);
        var rows = new List<SchoolFeesResolvedRow>();
        foreach (var row in workbook.Rows)
        {
            string Get(string name) => workbook.Headers.Select((h, i) => (h, i))
                .Where(p => p.h == name).Select(p => p.i < row.Cells.Count ? row.Cells[p.i] : "").LastOrDefault() ?? "";
            var id = Get("學校代碼").PadLeft(4, '0');
            if (!universityCache.TryGetValue(id, out var universityKey))
                universityCache[id] = universityKey = universities.GetUniversityKey(id)?.UNIVERSITY_KEY?.Trim() ?? "";
            var systemKey = "";
            for (var i = 0; i < workbook.Headers.Count; i++)
            {
                var value = i < row.Cells.Count ? row.Cells[i] : "";
                if (workbook.Headers[i] == "學制代碼")
                {
                    if (!codeCache.TryGetValue(value, out systemKey))
                        codeCache[value] = systemKey = systems.ByCode(value)?.SYSTEM_DET_KEY?.Trim() ?? "";
                }
                if (workbook.Headers[i] == "學制名稱")
                {
                    if (!nameCache.TryGetValue(value, out systemKey))
                        nameCache[value] = systemKey = systems.ByName(value)?.SYSTEM_DET_KEY?.Trim() ?? "";
                }
            }
            rows.Add(new(row.RowNumber, Get("學年度"), id, universityKey, Get("學系代碼"),
                Get("學系名稱"), systemKey, Get("學費收費基準"), Get("雜費收費基準"), Get("備註")));
        }
        return new(workbook, rows);
    }

    ErrorCollection<SchoolFeesSource> IStage<ImportRequest, ErrorCollection<SchoolFeesSource>>.Execute(ImportRequest input)
        => AccountingSeedStageExecution.Execute("ReadSource", Execute, input, Required(),
            static _ => 1, static o => o.Rows.Count, o => Required().SetSourceRowCount(o.Rows.Count));

    private AccountingSeedPipelineContext Required() => context ?? throw new InvalidOperationException("Seed context required.");
}

[Stage("Validate")]
public sealed class SchoolFeesValidateStage(AccountingSeedPipelineContext? context = null)
    : IValidateStage<SchoolFeesSource, SchoolFeesValidatedSource>
{
    public SchoolFeesValidatedSource Execute(SchoolFeesSource input)
    {
        string[] required = ["學年度", "學校代碼", "學系代碼", "學系名稱", "學費收費基準", "雜費收費基準"];
        var missing = required.Where(h => !input.Workbook.Headers.Contains(h)).ToArray();
        if (missing.Length > 0 || !input.Workbook.Headers.Any(h => h is "學制代碼" or "學制名稱"))
            throw new AccountingImportException([new("MissingHeader", "Required school fee header is missing.", null, null)]);
        return new(input.Workbook.FilePath, input.Rows, input.Workbook.AuditDate);
    }

    ErrorCollection<SchoolFeesValidatedSource> IStage<SchoolFeesSource, ErrorCollection<SchoolFeesValidatedSource>>.Execute(SchoolFeesSource input)
        => AccountingSeedStageExecution.Execute("Validate", Execute, input, Required(),
            static i => i.Rows.Count, static o => o.Rows.Count);

    private AccountingSeedPipelineContext Required() => context ?? throw new InvalidOperationException("Seed context required.");
}

[Stage("ApplyBusinessRules")]
public sealed class SchoolFeesApplyBusinessRulesStage(AccountingSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<SchoolFeesValidatedSource, SchoolFeesRuledBatch>
{
    public SchoolFeesRuledBatch Execute(SchoolFeesValidatedSource input)
    {
        var source = "";
        if (input.FilePath.Contains("高教", StringComparison.Ordinal)) source = "HEDB";
        if (input.FilePath.Contains("技專", StringComparison.Ordinal)) source = "TVEDB";
        if (input.FilePath.Contains("統計處", StringComparison.Ordinal)) source = "STAT";
        var seen = new HashSet<(string, string, string, string, string)>();
        var rows = new List<SchoolFeesBusinessRow>();
        foreach (var row in input.Rows)
        {
            if (!seen.Add((row.RawYear, row.UniversityKey, row.IscedId, row.DepartmentName, row.SystemKey))) continue;
            var year = int.Parse(row.RawYear, NumberStyles.Integer, CultureInfo.InvariantCulture);
            rows.Add(new(year, row.UniversityKey, row.IscedId, row.DepartmentName, row.SystemKey,
                row.SchoolFees, row.MiscellaneousFees, row.Remark, source));
        }
        return new(rows, input.AuditDate);
    }

    ErrorCollection<SchoolFeesRuledBatch> IStage<SchoolFeesValidatedSource, ErrorCollection<SchoolFeesRuledBatch>>.Execute(SchoolFeesValidatedSource input)
        => AccountingSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, Required(),
            static i => i.Rows.Count, static o => o.Rows.Count);

    private AccountingSeedPipelineContext Required() => context ?? throw new InvalidOperationException("Seed context required.");
}

[Stage("ShapeTarget")]
public sealed class SchoolFeesShapeTargetStage(AccountingSeedPipelineContext? context = null)
    : IShapeTargetStage<SchoolFeesRuledBatch, SchoolFeesBatch>
{
    public SchoolFeesBatch Execute(SchoolFeesRuledBatch input)
    {
        var encoding = CodePagesEncodingProvider.Instance.GetEncoding(950, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback)
            ?? throw new InvalidOperationException("CP950 encoding provider is unavailable.");
        var rows = new List<SchoolFeesTargetRow>();
        foreach (var sourceRow in input.Rows)
        {
            var row = sourceRow with {
                UniversityKey = sourceRow.UniversityKey.Replace('\u00a0', ' '),
                IscedId = sourceRow.IscedId.Replace('\u00a0', ' '),
                DepartmentName = sourceRow.DepartmentName.Replace('\u00a0', ' '),
                SystemKey = sourceRow.SystemKey.Replace('\u00a0', ' '),
                SchoolFees = sourceRow.SchoolFees.Replace('\u00a0', ' '),
                MiscellaneousFees = sourceRow.MiscellaneousFees.Replace('\u00a0', ' '),
                Remark = sourceRow.Remark.Replace('\u00a0', ' '),
                DataSource = sourceRow.DataSource.Replace('\u00a0', ' ')
            };
            var year = row.Year.ToString(CultureInfo.InvariantCulture);
            foreach (var (name, value, limit) in new[] {
                ("YEAR", year, 12), ("UNIVERSITY_KEY", row.UniversityKey, 12), ("ISCED_ID", row.IscedId, 12),
                ("DEPARTMENT_NAME", row.DepartmentName, 100), ("SYSTEM_ID", row.SystemKey, 12),
                ("SCHOOL_FEES", row.SchoolFees, 100), ("MISCELLANEOUS_FEES", row.MiscellaneousFees, 100),
                ("REMARK", row.Remark, 450), ("DATA_SOURCE", row.DataSource, 12) })
                // Measure the two verified CP950 storage conversions without rewriting the plan value.
                if (encoding.GetByteCount(value.Replace('\uf9e4', '\u7406').Replace('\uf969', '\u6578')) > limit) throw new AccountingImportException(
                    [new("TargetCapacityExceeded", name + " exceeds target VARCHAR capacity.", null, name)]);
            rows.Add(new(year, row.UniversityKey, row.IscedId, row.DepartmentName, row.SystemKey,
                row.SchoolFees, row.MiscellaneousFees, row.Remark, row.DataSource));
        }
        return new(rows, input.AuditDate);
    }

    ErrorCollection<SchoolFeesBatch> IStage<SchoolFeesRuledBatch, ErrorCollection<SchoolFeesBatch>>.Execute(SchoolFeesRuledBatch input)
        => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, Required(),
            static i => i.Rows.Count, static o => o.Rows.Count);

    private AccountingSeedPipelineContext Required() => context ?? throw new InvalidOperationException("Seed context required.");
}

[Stage("PrepareWrite")]
public sealed class SchoolFeesPrepareWriteStage(AccountingSeedPipelineContext? context = null)
    : IPrepareWriteStage<SchoolFeesBatch, SchoolFeesWritePlan>
{
    public SchoolFeesWritePlan Execute(SchoolFeesBatch input)
    {
        return new("SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS",
            Required().Request.Target == ReportPersistenceTarget.Json,
            input.Rows.Select((r, i) => new SchoolFeesPlanRow(i, "", 1, r.Year, r.DataSource, r.UniversityKey,
                r.IscedId, r.DepartmentName, r.SystemKey, r.SchoolFees, r.MiscellaneousFees, r.Remark,
                "Y", "N", input.AuditDate, "Robot", 1)).ToArray());
    }

    ErrorCollection<SchoolFeesWritePlan> IStage<SchoolFeesBatch, ErrorCollection<SchoolFeesWritePlan>>.Execute(SchoolFeesBatch input)
        => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, Required(),
            static i => i.Rows.Count, static o => o.Rows.Count);

    private AccountingSeedPipelineContext Required() => context ?? throw new InvalidOperationException("Seed context required.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SchoolFeesCommitStage(ISchoolFeesPersistence persistence, AccountingSeedPipelineContext? context = null)
    : ICommitStage<SchoolFeesWritePlan, SchoolFeesCommitResult>
{
    public SchoolFeesCommitResult Execute(SchoolFeesWritePlan input)
    {
        return new(persistence.Commit(input, Required().Request), input);
    }

    ErrorCollection<SchoolFeesCommitResult> IStage<SchoolFeesWritePlan, ErrorCollection<SchoolFeesCommitResult>>.Execute(SchoolFeesWritePlan input)
        => AccountingSeedStageExecution.Execute("Commit", Execute, input, Required(),
            static i => i.Rows.Count, static o => o.Plan.Rows.Count);

    private AccountingSeedPipelineContext Required() => context ?? throw new InvalidOperationException("Seed context required.");
}

[Stage("ProjectResult")]
public sealed class SchoolFeesProjectResultStage(AccountingSeedPipelineContext context)
    : IProjectResultStage<SchoolFeesCommitResult, SchoolFeesOutcome>
{
    public SchoolFeesOutcome Execute(SchoolFeesCommitResult input)
    {
        context.RecordSuccess("ProjectResult", input.Plan.Rows.Count, input.Persistence.PreparedRowCount);
        return new(true, input.Plan.TableName, context.SourceRowCount, input.Persistence.PreparedRowCount,
            context.SnapshotStageTraces(), [], input.Persistence);
    }
}
