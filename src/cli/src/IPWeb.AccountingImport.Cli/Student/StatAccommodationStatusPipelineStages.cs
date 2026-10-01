using System.Globalization;
using System.Text.RegularExpressions;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Student;
using IPWeb.AccountingImport.Contracts.Governance;
using IP.Report.Domain.Shared;
namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StatAccommodationStatusReadSourceStage(OpenXmlWorksheetReader reader, StatAccommodationStatusSeedPipelineContext? context = null)
    : IReadSourceStage<StatAccommodationStatusImportRequest, IReadOnlyList<StatAccommodationStatusSourceWorkbook>>
{
    public IReadOnlyList<StatAccommodationStatusSourceWorkbook> Execute(StatAccommodationStatusImportRequest input)
        => input.Files.Select(file => new StatAccommodationStatusSourceWorkbook(
            reader.Read(new ImportRequest(file.FilePath, file.SheetName, input.Target == ReportPersistenceTarget.Json,
                "json", null, input.Target, input.OutputPath)), file.Grade, file.Semester)).ToArray();
    ErrorCollection<IReadOnlyList<StatAccommodationStatusSourceWorkbook>> IStage<StatAccommodationStatusImportRequest, ErrorCollection<IReadOnlyList<StatAccommodationStatusSourceWorkbook>>>.Execute(StatAccommodationStatusImportRequest input)
        => StatAccommodationStatusSeedStageExecution.Execute("ReadSource", Execute, input, RequiredContext(),
            static input => input.Files.Count, static output => output.Sum(s => s.Source.Rows.Count), output => RequiredContext().SetSourceRowCount(output.Sum(s => s.Source.Rows.Count)));
    private StatAccommodationStatusSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("Validate")]
public sealed class StatAccommodationStatusValidateStage(StatAccommodationStatusSeedPipelineContext? context = null)
    : IValidateStage<IReadOnlyList<StatAccommodationStatusSourceWorkbook>, IReadOnlyList<StatAccommodationStatusValidatedSource>>
{
    private static readonly string[] RequiredHeaders = ["學年度", "學校代碼", "縣市名稱", "申請學校宿舍人數",
        "自有宿舍住宿人數男", "自有宿舍住宿人數女", "學校租賃宿舍住宿人數男", "學校租賃宿舍住宿人數女",
        "學生校外租屋人數男", "學生校外租屋人數女", "學校提供住宿之比例"];
    public IReadOnlyList<StatAccommodationStatusValidatedSource> Execute(IReadOnlyList<StatAccommodationStatusSourceWorkbook> input)
    {
        var issues = new List<ValidationIssue>(); var result = new List<StatAccommodationStatusValidatedSource>();
        if (input.Count == 0) issues.Add(new("MissingSources", "At least one source is required.", null, null));
        foreach (var source in input)
        {
            if (source.Grade is not ("N" or "1")) issues.Add(new("InvalidGrade", "Grade must be N or 1.", null, "Grade"));
            if (source.Semester is not ("1" or "2")) issues.Add(new("InvalidSemester", "Semester must be 1 or 2.", null, "Semester"));
            if (source.Source.Rows.Count == 0) issues.Add(new("MissingDataRows", "At least one data row is required.", null, null));
            var headers = new Dictionary<string,int>(StringComparer.Ordinal);
            for (var i = 0; i < source.Source.Headers.Count; i++)
                if (!headers.TryAdd(source.Source.Headers[i].Trim(), i)) issues.Add(new("DuplicateHeader", "Duplicate header.", null, source.Source.Headers[i]));
            foreach (var header in RequiredHeaders)
                if (!headers.ContainsKey(header)) issues.Add(new("MissingRequiredHeader", $"Missing {header}.", null, header));
            if (!RequiredHeaders.All(headers.ContainsKey)) continue;
            foreach (var row in source.Source.Rows)
            {
                if (RequiredHeaders.Any(h => headers[h] >= row.Cells.Count))
                { issues.Add(new("MissingCell", "Required cell is missing.", row.RowNumber, null)); continue; }
            }
            result.Add(new(source, headers));
        }
        if (issues.Count > 0) throw new AccountingImportException(issues);
        return result;
    }
    ErrorCollection<IReadOnlyList<StatAccommodationStatusValidatedSource>> IStage<IReadOnlyList<StatAccommodationStatusSourceWorkbook>, ErrorCollection<IReadOnlyList<StatAccommodationStatusValidatedSource>>>.Execute(IReadOnlyList<StatAccommodationStatusSourceWorkbook> input)
        => StatAccommodationStatusSeedStageExecution.Execute("Validate", Execute, input, RequiredContext(),
            static input => input.Sum(s => s.Source.Rows.Count), static output => output.Sum(s => s.Source.Source.Rows.Count));
    private StatAccommodationStatusSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StatAccommodationStatusApplyBusinessRulesStage(IUniversityKeyResolver university, IStatAccommodationStatusReferenceQueryService references, StatAccommodationStatusSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<IReadOnlyList<StatAccommodationStatusValidatedSource>, IReadOnlyList<StatAccommodationStatusRuledRow>>
{
    private const NumberStyles NumericStyles = NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
    public IReadOnlyList<StatAccommodationStatusRuledRow> Execute(IReadOnlyList<StatAccommodationStatusValidatedSource> input)
    {
        ValidatePeriods(input);
        var result = new List<StatAccommodationStatusRuledRow>();
        foreach (var source in input)
        foreach (var row in source.Source.Source.Rows)
        {
            string Cell(string header) => row.Cells[source.Headers[header]].Trim();
            var year = Cell("學年度");
            string? master;
            try { master = references.GetReportMasterKey(year, source.Source.Semester)?.Key; }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw new AccountingImportException([new("ReferenceLookupUnavailable", ex.Message, row.RowNumber, "Year")]); }
            if (string.IsNullOrWhiteSpace(master)) throw new AccountingImportException([new("ReportMasterLookupNotFound", "Report master key is required.", row.RowNumber, "Year")]);
            var universityKey = university.Resolve(UniversityCode.FromText(Cell("學校代碼")).Value, row.RowNumber);
            if (string.IsNullOrWhiteSpace(universityKey)) throw new AccountingImportException([new("UniversityKeyNotFound", "University key is required.", row.RowNumber, "UniversityId")]);
            var countyName = Regex.Replace(Cell("縣市名稱"), @"[\d-]", string.Empty).Trim();
            string countyId;
            try { countyId = references.GetCountyId(countyName)?.Id ?? string.Empty; }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            { throw new AccountingImportException([new("ReferenceLookupUnavailable", ex.Message, row.RowNumber, "CountyName")]); }
            var values = new StatAccommodationStatusValues(ParseInt(Cell("申請學校宿舍人數")),
                ParseInt(Cell("自有宿舍住宿人數男")), ParseInt(Cell("自有宿舍住宿人數女")),
                ParseInt(Cell("學校租賃宿舍住宿人數男")), ParseInt(Cell("學校租賃宿舍住宿人數女")),
                ParseInt(Cell("學生校外租屋人數男")), ParseInt(Cell("學生校外租屋人數女")), ParseDecimal(Cell("學校提供住宿之比例")));
            result.Add(new(row.RowNumber, master.Trim(), "STAT", universityKey.Trim(), countyId, source.Source.Grade, values));
        }
        return result;
    }
    private static void ValidatePeriods(IReadOnlyList<StatAccommodationStatusValidatedSource> input)
    {
        var issues = new List<ValidationIssue>();
        string? period = null;
        foreach (var source in input)
        foreach (var row in source.Source.Source.Rows)
        {
            var year = row.Cells[source.Headers["學年度"]].Trim();
            if (!int.TryParse(year, out var value) || value <= 0)
                issues.Add(new("InvalidYear", "Year must be positive.", row.RowNumber, "Year"));
            var rowPeriod = year + "/" + source.Source.Semester;
            period ??= rowPeriod;
            if (rowPeriod != period)
                issues.Add(new("MixedPeriod", "All profiles must use the same period.", row.RowNumber, "Year"));
        }
        if (issues.Count > 0) throw new AccountingImportException(issues);
    }
    private static int ParseInt(string value) => int.TryParse(value, NumericStyles, CultureInfo.CurrentCulture, out var number) ? number : 0;
    private static decimal ParseDecimal(string value) => decimal.TryParse(value, NumericStyles, CultureInfo.CurrentCulture, out var number) ? number : 0m;
    ErrorCollection<IReadOnlyList<StatAccommodationStatusRuledRow>> IStage<IReadOnlyList<StatAccommodationStatusValidatedSource>, ErrorCollection<IReadOnlyList<StatAccommodationStatusRuledRow>>>.Execute(IReadOnlyList<StatAccommodationStatusValidatedSource> input)
        => StatAccommodationStatusSeedStageExecution.Execute("ApplyBusinessRules", Execute, input, RequiredContext(),
            static input => input.Sum(s => s.Source.Source.Rows.Count), static output => output.Count);
    private StatAccommodationStatusSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ShapeTarget")]
public sealed class StatAccommodationStatusShapeTargetStage(StatAccommodationStatusSeedPipelineContext? context = null)
    : IShapeTargetStage<IReadOnlyList<StatAccommodationStatusRuledRow>, IReadOnlyList<StatAccommodationStatusRow>>
{
    public IReadOnlyList<StatAccommodationStatusRow> Execute(IReadOnlyList<StatAccommodationStatusRuledRow> input)
    {
        var result = new List<StatAccommodationStatusRow>();
        foreach (var row in input)
            result.Add(new StatAccommodationStatusRow(row.SourceRowNumber, row.ReportMasterKey,
                row.DataSource, row.UniversityKey, row.CountyId, row.Grade, row.Values.NumberOfApplicants,
                row.Values.OwnersResidenceMale, row.Values.OwnersResidenceFemale, row.Values.RentResidenceMale,
                row.Values.RentResidenceFemale, row.Values.OutsideResidenceMale, row.Values.OutsideResidenceFemale,
                RoundTargetPercent(row.Values.ResidencePercent, row.SourceRowNumber)));
        return result;
    }
    private static decimal RoundTargetPercent(decimal value, int sourceRowNumber)
    {
        var rounded = decimal.Round(value, 4, MidpointRounding.AwayFromZero);
        if (rounded is < -999999.9999m or > 999999.9999m)
            throw new AccountingImportException([new("InvalidPercent", "Rounded percent exceeds decimal(10,4) capacity.", sourceRowNumber, "ResidencePercent")]);
        return rounded;
    }
    ErrorCollection<IReadOnlyList<StatAccommodationStatusRow>> IStage<IReadOnlyList<StatAccommodationStatusRuledRow>, ErrorCollection<IReadOnlyList<StatAccommodationStatusRow>>>.Execute(IReadOnlyList<StatAccommodationStatusRuledRow> input)
        => StatAccommodationStatusSeedStageExecution.Execute("ShapeTarget", Execute, input, RequiredContext(),
            static input => input.Count, static output => output.Count);
    private StatAccommodationStatusSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("PrepareWrite")]
public sealed class StatAccommodationStatusPrepareWriteStage(StatAccommodationStatusSeedPipelineContext? context = null)
    : IPrepareWriteStage<IReadOnlyList<StatAccommodationStatusRow>, StatAccommodationStatusWritePlan>
{
    public StatAccommodationStatusWritePlan Execute(IReadOnlyList<StatAccommodationStatusRow> input)
        => new("STAT_ACCOMMODATION_STATUS", context?.Request.Target != ReportPersistenceTarget.Mssql,
            input.Select((row, i) => new StatAccommodationStatusWriteRow(i, $"AC{i+1:0000000000}", 1,
                row.ReportMasterKey, row.DataSource, row.UniversityKey, row.CountyId, row.Grade,
                row.NumberOfApplicants, row.OwnersResidenceMale, row.OwnersResidenceFemale, row.RentResidenceMale,
                row.RentResidenceFemale, row.OutsideResidenceMale, row.OutsideResidenceFemale,
                row.ResidencePercent, "Y", "N", "Robot", 1)).ToArray());
    ErrorCollection<StatAccommodationStatusWritePlan> IStage<IReadOnlyList<StatAccommodationStatusRow>, ErrorCollection<StatAccommodationStatusWritePlan>>.Execute(IReadOnlyList<StatAccommodationStatusRow> input)
        => StatAccommodationStatusSeedStageExecution.Execute("PrepareWrite", Execute, input, RequiredContext(),
            static input => input.Count, static output => output.Rows.Count);
    private StatAccommodationStatusSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatAccommodationStatusCommitStage(IStatAccommodationStatusPersistence persistence, StatAccommodationStatusSeedPipelineContext? context = null)
    : ICommitStage<StatAccommodationStatusWritePlan, StatAccommodationStatusCommitResult>
{
    public StatAccommodationStatusCommitResult Execute(StatAccommodationStatusWritePlan input) => new(input, persistence.Commit(input, RequiredContext().Request));
    ErrorCollection<StatAccommodationStatusCommitResult> IStage<StatAccommodationStatusWritePlan, ErrorCollection<StatAccommodationStatusCommitResult>>.Execute(StatAccommodationStatusWritePlan input)
        => StatAccommodationStatusSeedStageExecution.Execute("Commit", Execute, input, RequiredContext(),
            static input => input.Rows.Count, static output => output.WritePlan.Rows.Count);
    private StatAccommodationStatusSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required.");
}

[Stage("ProjectResult")]
public sealed class StatAccommodationStatusProjectResultStage(StatAccommodationStatusSeedPipelineContext context)
    : IProjectResultStage<StatAccommodationStatusCommitResult, StatAccommodationStatusImportOutcome>
{
    public StatAccommodationStatusImportOutcome Execute(StatAccommodationStatusCommitResult input) => Project(input);
    private StatAccommodationStatusImportOutcome Project(StatAccommodationStatusCommitResult input)
        => new(true, input.WritePlan.TableName, context.SourceRowCount, input.Persistence.PreparedRowCount,
            context.SnapshotStageTraces(), [], input.Persistence);
    StatAccommodationStatusImportOutcome IStage<StatAccommodationStatusCommitResult, StatAccommodationStatusImportOutcome>.Execute(StatAccommodationStatusCommitResult input)
    {
        var result = Project(input);
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, result.PreparedRowCount);
        return result with { StageTraces = context.SnapshotStageTraces() };
    }
}
