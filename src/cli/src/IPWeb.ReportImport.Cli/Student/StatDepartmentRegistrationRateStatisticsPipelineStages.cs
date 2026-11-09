using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using IP.Report.Domain.Shared;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StatDepartmentRegistrationRateStatisticsReadSourceStage(
    StatDepartmentRegistrationRateStatisticsWorksheetReader reader,
    StatDepartmentRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<StatDepartmentRegistrationRateStatisticsImportRequest, StatDepartmentRegistrationRateStatisticsSourceWorkbook>
{
    public StatDepartmentRegistrationRateStatisticsSourceWorkbook Execute(StatDepartmentRegistrationRateStatisticsImportRequest input)
        => reader.Read(input);

    ErrorCollection<StatDepartmentRegistrationRateStatisticsSourceWorkbook> IStage<StatDepartmentRegistrationRateStatisticsImportRequest, ErrorCollection<StatDepartmentRegistrationRateStatisticsSourceWorkbook>>.Execute(StatDepartmentRegistrationRateStatisticsImportRequest input)
        => StatDepartmentRegistrationRateStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private StatDepartmentRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class StatDepartmentRegistrationRateStatisticsValidateStage(
    StatDepartmentRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IValidateStage<StatDepartmentRegistrationRateStatisticsSourceWorkbook, StatDepartmentRegistrationRateStatisticsValidatedSourceWorkbook>
{
    public StatDepartmentRegistrationRateStatisticsValidatedSourceWorkbook Execute(StatDepartmentRegistrationRateStatisticsSourceWorkbook input)
    {
        var issues = new List<StatDepartmentRegistrationRateStatisticsValidationIssue>();
        if (input.Headers.Count == 0)
        {
            issues.Add(new("MissingHeaderRow", "Header row is required.", null, null));
        }

        if (input.Rows.Count == 0)
        {
            issues.Add(new("MissingDataRows", "At least one data row is required.", null, null));
        }

        if (issues.Count > 0)
        {
            throw new StatDepartmentRegistrationRateStatisticsImportException(issues);
        }

        return new StatDepartmentRegistrationRateStatisticsValidatedSourceWorkbook(
            input,
            StatDepartmentRegistrationRateStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<StatDepartmentRegistrationRateStatisticsValidatedSourceWorkbook> IStage<StatDepartmentRegistrationRateStatisticsSourceWorkbook, ErrorCollection<StatDepartmentRegistrationRateStatisticsValidatedSourceWorkbook>>.Execute(StatDepartmentRegistrationRateStatisticsSourceWorkbook input)
        => StatDepartmentRegistrationRateStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private StatDepartmentRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StatDepartmentRegistrationRateStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IStatDepartmentRegistrationRateStatisticsPeriodKeyResolver periodKeyResolver,
    StatDepartmentRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<StatDepartmentRegistrationRateStatisticsValidatedSourceWorkbook, StatDepartmentRegistrationRateStatisticsBusinessRulesResult>
{
    public StatDepartmentRegistrationRateStatisticsBusinessRulesResult Execute(StatDepartmentRegistrationRateStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<StatDepartmentRegistrationRateStatisticsRow>();
        var issues = new List<StatDepartmentRegistrationRateStatisticsValidationIssue>();
        var diagnostics = new List<StatDepartmentRegistrationRateStatisticsDiagnostic>();

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                if (!IsPublished(raw.Published))
                {
                    continue;
                }

                var year = ParseYear(raw.Year, raw.SourceRowNumber);
                var semester = ParseSemester(raw.Semester, raw.SourceRowNumber);
                var universityId = NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    diagnostics.Add(new("UniversityNotFoundSkipped", raw.SourceRowNumber, "UniversityId",
                        $"學校代碼 {universityId} 查無有效學校（ACTIVE 且非舊校），本列未匯入。"));
                    continue;
                }

                var periodKey = periodKeyResolver.Resolve(year, semester, raw.SourceRowNumber);
                var departmentId = NormalizeRequiredText(
                    raw.DepartmentId,
                    raw.SourceRowNumber,
                    StatDepartmentRegistrationRateStatisticsField.DepartmentId,
                    maxLength: 12);
                var departmentName = NormalizeRequiredText(
                    raw.DepartmentName,
                    raw.SourceRowNumber,
                    StatDepartmentRegistrationRateStatisticsField.DepartmentName,
                    maxLength: 100);
                var dns = NormalizeRequiredText(
                    raw.Dns,
                    raw.SourceRowNumber,
                    StatDepartmentRegistrationRateStatisticsField.Dns,
                    maxLength: 12);
                var level = NormalizeRequiredText(
                    raw.Level,
                    raw.SourceRowNumber,
                    StatDepartmentRegistrationRateStatisticsField.Level,
                    maxLength: 12);
                var features = NormalizeLegacyFeatures(raw.Features, raw.SourceRowNumber);
                var website = NormalizeWebsite(raw.Website, raw.SourceRowNumber);
                var allowedStudent = ParseCount(
                    raw.AllowedStudent,
                    raw.SourceRowNumber,
                    StatDepartmentRegistrationRateStatisticsField.AllowedStudent);
                var keepQualification = ParseCount(
                    raw.KeepQualification,
                    raw.SourceRowNumber,
                    StatDepartmentRegistrationRateStatisticsField.KeepQualification);
                var registerCount = ParseCount(
                    raw.RegisterCount,
                    raw.SourceRowNumber,
                    StatDepartmentRegistrationRateStatisticsField.RegisterCount);
                var foreignRegisterCount = ParseCount(
                    raw.ForeignRegisterCount,
                    raw.SourceRowNumber,
                    StatDepartmentRegistrationRateStatisticsField.ForeignRegisterCount);
                var registerPercent = ParseRegisterPercent(
                    raw.RegisterPercent,
                    raw.SourceRowNumber);

                rows.Add(new StatDepartmentRegistrationRateStatisticsRow(
                    raw.SourceRowNumber,
                    year,
                    semester,
                    DefaultDataSource,
                    universityId,
                    universityKey,
                    periodKey,
                    departmentId,
                    departmentName,
                    level,
                    dns,
                    features,
                    website,
                    allowedStudent,
                    keepQualification,
                    registerCount,
                    registerPercent,
                    foreignRegisterCount));
            }
            catch (StatDepartmentRegistrationRateStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new StatDepartmentRegistrationRateStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new StatDepartmentRegistrationRateStatisticsImportException(issues);
        }

        return new StatDepartmentRegistrationRateStatisticsBusinessRulesResult(rows, universityKeyResolver.Mode,
            Diagnostics: diagnostics);
    }

    private static StatDepartmentRegistrationRateStatisticsRawRow ReadRawRow(
        StatDepartmentRegistrationRateStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatDepartmentRegistrationRateStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, StatDepartmentRegistrationRateStatisticsField.Year),
            GetOptional(row, map, StatDepartmentRegistrationRateStatisticsField.Semester),
            GetRequired(row, map, StatDepartmentRegistrationRateStatisticsField.UniversityId),
            GetRequired(row, map, StatDepartmentRegistrationRateStatisticsField.DepartmentId),
            GetRequired(row, map, StatDepartmentRegistrationRateStatisticsField.DepartmentName),
            GetRequired(row, map, StatDepartmentRegistrationRateStatisticsField.Dns),
            GetRequired(row, map, StatDepartmentRegistrationRateStatisticsField.Level),
            GetOptional(row, map, StatDepartmentRegistrationRateStatisticsField.RegisterPercent),
            GetOptional(row, map, StatDepartmentRegistrationRateStatisticsField.Features),
            GetOptional(row, map, StatDepartmentRegistrationRateStatisticsField.Website),
            GetOptional(row, map, StatDepartmentRegistrationRateStatisticsField.AllowedStudent),
            GetOptional(row, map, StatDepartmentRegistrationRateStatisticsField.KeepQualification),
            GetOptional(row, map, StatDepartmentRegistrationRateStatisticsField.RegisterCount),
            GetOptional(row, map, StatDepartmentRegistrationRateStatisticsField.Published),
            GetOptional(row, map, StatDepartmentRegistrationRateStatisticsField.ForeignRegisterCount));

    private static string GetRequired(
        StatDepartmentRegistrationRateStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatDepartmentRegistrationRateStatisticsField, int> map,
        StatDepartmentRegistrationRateStatisticsField field)
    {
        var value = map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new StatDepartmentRegistrationRateStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string? GetOptional(
        StatDepartmentRegistrationRateStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatDepartmentRegistrationRateStatisticsField, int> map,
        StatDepartmentRegistrationRateStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : string.Empty;

    ErrorCollection<StatDepartmentRegistrationRateStatisticsBusinessRulesResult> IStage<StatDepartmentRegistrationRateStatisticsValidatedSourceWorkbook, ErrorCollection<StatDepartmentRegistrationRateStatisticsBusinessRulesResult>>.Execute(StatDepartmentRegistrationRateStatisticsValidatedSourceWorkbook input)
        => StatDepartmentRegistrationRateStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private StatDepartmentRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");

    private static readonly Regex NumericHtmlEntityPattern = new(@"&#\w+;", RegexOptions.Compiled);

    private const string DefaultDataSource = "STAT";
    private const string DefaultSemester = "1";
    private const int LegacyStoredRegisterPercentScale = 2;

    private static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new StatDepartmentRegistrationRateStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, StatDepartmentRegistrationRateStatisticsField.Year.ToString()),
        ]);
    }

    private static string ParseSemester(string? rawValue, int rowNumber)
    {
        var normalized = rawValue?.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return DefaultSemester;
        }

        return normalized switch
        {
            "上" => "1",
            "下" => "2",
            "1" => "1",
            "2" => "2",
            _ => throw new StatDepartmentRegistrationRateStatisticsImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'.", rowNumber, StatDepartmentRegistrationRateStatisticsField.Semester.ToString()),
            ]),
        };
    }

    private static bool IsPublished(string? rawValue)
        => string.Equals(NormalizeNumericText(rawValue), "1", StringComparison.Ordinal);

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatDepartmentRegistrationRateStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, StatDepartmentRegistrationRateStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        StatDepartmentRegistrationRateStatisticsField field,
        int? maxLength = null)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatDepartmentRegistrationRateStatisticsImportException(
            [
                new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
            ]);
        }

        if (maxLength is not null && normalized.Length > maxLength.Value)
        {
            throw new StatDepartmentRegistrationRateStatisticsImportException(
            [
                new("FieldTooLong", $"Value '{normalized}' exceeds max length {maxLength.Value}.", rowNumber, field.ToString()),
            ]);
        }

        return normalized;
    }

    private static string? NormalizeOptionalText(
        string? rawValue,
        int rowNumber,
        StatDepartmentRegistrationRateStatisticsField field,
        int? maxLength = null)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return null;
        }

        return NormalizeRequiredText(rawValue, rowNumber, field, maxLength);
    }

    private static string? NormalizeLegacyFeatures(string? rawValue, int rowNumber)
    {
        var normalized = NormalizeOptionalText(rawValue, rowNumber, StatDepartmentRegistrationRateStatisticsField.Features, maxLength: 800);
        if (normalized is null)
        {
            return null;
        }

        var decoded = NumericHtmlEntityPattern.Replace(normalized, match => WebUtility.HtmlDecode(match.Value));
        var persisted = decoded.Replace("'", "''", StringComparison.Ordinal);
        if (persisted.Length > 800)
        {
            throw new StatDepartmentRegistrationRateStatisticsImportException(
            [
                new("FieldTooLong", "Converted features exceed persisted length 800.", rowNumber, StatDepartmentRegistrationRateStatisticsField.Features.ToString()),
            ]);
        }
        return persisted;
    }

    private static string? NormalizeWebsite(string? rawValue, int rowNumber)
        => NormalizeOptionalText(
            rawValue,
            rowNumber,
            StatDepartmentRegistrationRateStatisticsField.Website,
            maxLength: 800);

    private static int ParseCount(string? rawValue, int rowNumber, StatDepartmentRegistrationRateStatisticsField field)
    {
        var normalized = NormalizeNumericText(rawValue);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return 0;
        }

        if (int.TryParse(
                normalized,
                NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign | NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var value) &&
            value >= 0)
        {
            return value;
        }

        if (decimal.TryParse(
                normalized,
                NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign | NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var decimalValue) &&
            decimalValue >= 0 &&
            decimalValue <= int.MaxValue &&
            decimal.Truncate(decimalValue) == decimalValue)
        {
            return decimal.ToInt32(decimalValue);
        }

        throw new StatDepartmentRegistrationRateStatisticsImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static decimal ParseRegisterPercent(string? rawValue, int rowNumber)
    {
        var normalized = NormalizeNumericText(rawValue);
        if (decimal.TryParse(
                normalized,
                NumberStyles.Float | NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture,
                out var value) &&
            value >= 0)
        {
            var rounded = Math.Round(value, LegacyStoredRegisterPercentScale, MidpointRounding.AwayFromZero);
            if (rounded <= 999999.9999m)
            {
                return rounded;
            }
        }

        throw new StatDepartmentRegistrationRateStatisticsImportException(
        [
            new("InvalidPercent", $"Invalid percent '{rawValue}'.", rowNumber, StatDepartmentRegistrationRateStatisticsField.RegisterPercent.ToString()),
        ]);
    }

    private static string NormalizeNumericText(string? rawValue)
        => rawValue?
               .Replace(",", string.Empty, StringComparison.Ordinal)
               .Replace("%", string.Empty, StringComparison.Ordinal)
               .Trim()
           ?? string.Empty;

}

[Stage("ShapeTarget")]
public sealed class StatDepartmentRegistrationRateStatisticsShapeTargetStage(
    StatDepartmentRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<StatDepartmentRegistrationRateStatisticsBusinessRulesResult, StatDepartmentRegistrationRateStatisticsBatch>
{
    public StatDepartmentRegistrationRateStatisticsBatch Execute(StatDepartmentRegistrationRateStatisticsBusinessRulesResult input)
        => new(input.Rows, input.UniversityResolutionMode, input.Diagnostics);

    ErrorCollection<StatDepartmentRegistrationRateStatisticsBatch> IStage<StatDepartmentRegistrationRateStatisticsBusinessRulesResult, ErrorCollection<StatDepartmentRegistrationRateStatisticsBatch>>.Execute(StatDepartmentRegistrationRateStatisticsBusinessRulesResult input)
        => StatDepartmentRegistrationRateStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private StatDepartmentRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class StatDepartmentRegistrationRateStatisticsPrepareWriteStage(
    StatDepartmentRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<StatDepartmentRegistrationRateStatisticsBatch, StatDepartmentRegistrationRateStatisticsWritePlan>
{
    private const string TableName = "STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS";

    public StatDepartmentRegistrationRateStatisticsWritePlan Execute(StatDepartmentRegistrationRateStatisticsPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new StatDepartmentRegistrationRateStatisticsWritePlanRow(
            RptSeq: index,
            TemporaryDepartmentRegistrationKey: $"DRYRUN-STAT-DEPARTMENT-REGISTRATION-{index + 1:000000}",
            DepartmentRegistrationSerialKey: 1,
            RptMstKey: row.PeriodKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            Level: row.Level,
            Dns: row.Dns,
            Features: row.Features,
            Website: row.Website,
            NewStudentAllowedCount: row.NewStudentAllowedCount,
            KeepQualificationCount: row.KeepQualificationCount,
            RegisterCount: row.RegisterCount,
            RegisterPercent: row.RegisterPercent,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1,
            ForeignRegisterCount: row.ForeignRegisterCount)).ToArray();

        return new StatDepartmentRegistrationRateStatisticsWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            rows,
            input.Batch.Diagnostics);
    }

    ErrorCollection<StatDepartmentRegistrationRateStatisticsWritePlan> IStage<StatDepartmentRegistrationRateStatisticsBatch, ErrorCollection<StatDepartmentRegistrationRateStatisticsWritePlan>>.Execute(StatDepartmentRegistrationRateStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return StatDepartmentRegistrationRateStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new StatDepartmentRegistrationRateStatisticsPrepareWriteInput(
                input,
                pipelineContext.Request.Target == StatDepartmentRegistrationRateStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private StatDepartmentRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatDepartmentRegistrationRateStatisticsCommitStage(
    IStatDepartmentRegistrationRateStatisticsPersistence persistence,
    StatDepartmentRegistrationRateStatisticsSeedPipelineContext? context = null)
    : ICommitStage<StatDepartmentRegistrationRateStatisticsWritePlan, StatDepartmentRegistrationRateStatisticsCommitResult>
{
    public StatDepartmentRegistrationRateStatisticsCommitResult Execute(StatDepartmentRegistrationRateStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<StatDepartmentRegistrationRateStatisticsCommitResult> IStage<StatDepartmentRegistrationRateStatisticsWritePlan, ErrorCollection<StatDepartmentRegistrationRateStatisticsCommitResult>>.Execute(StatDepartmentRegistrationRateStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return StatDepartmentRegistrationRateStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new StatDepartmentRegistrationRateStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private StatDepartmentRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class StatDepartmentRegistrationRateStatisticsProjectResultStage(
    StatDepartmentRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<StatDepartmentRegistrationRateStatisticsCommitResult, StatDepartmentRegistrationRateStatisticsImportOutcome>
{
    public StatDepartmentRegistrationRateStatisticsImportOutcome Execute(StatDepartmentRegistrationRateStatisticsProjectResultInput input)
        => Project(input);

    private static StatDepartmentRegistrationRateStatisticsImportOutcome Project(
        StatDepartmentRegistrationRateStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence,
            Diagnostics: input.CommitResult.WritePlan.Diagnostics ?? []);

    StatDepartmentRegistrationRateStatisticsImportOutcome IStage<StatDepartmentRegistrationRateStatisticsCommitResult, StatDepartmentRegistrationRateStatisticsImportOutcome>.Execute(StatDepartmentRegistrationRateStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new StatDepartmentRegistrationRateStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private StatDepartmentRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record StatDepartmentRegistrationRateStatisticsBusinessRulesResult(
    IReadOnlyList<StatDepartmentRegistrationRateStatisticsRow> Rows,
    string UniversityResolutionMode,
    IReadOnlyList<StatDepartmentRegistrationRateStatisticsDiagnostic>? Diagnostics = null);

public sealed record StatDepartmentRegistrationRateStatisticsPrepareWriteInput(
    StatDepartmentRegistrationRateStatisticsBatch Batch,
    bool DryRun);

public sealed record StatDepartmentRegistrationRateStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StatDepartmentRegistrationRateStatisticsStageTrace> StageTraces,
    StatDepartmentRegistrationRateStatisticsCommitResult CommitResult);
