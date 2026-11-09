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
public sealed class StatUniversityRegistrationRateStatisticsReadSourceStage(
    StatUniversityRegistrationRateStatisticsWorksheetReader reader,
    StatUniversityRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<StatUniversityRegistrationRateStatisticsImportRequest, StatUniversityRegistrationRateStatisticsSourceWorkbook>
{
    public StatUniversityRegistrationRateStatisticsSourceWorkbook Execute(StatUniversityRegistrationRateStatisticsImportRequest input)
        => reader.Read(input);

    ErrorCollection<StatUniversityRegistrationRateStatisticsSourceWorkbook> IStage<StatUniversityRegistrationRateStatisticsImportRequest, ErrorCollection<StatUniversityRegistrationRateStatisticsSourceWorkbook>>.Execute(StatUniversityRegistrationRateStatisticsImportRequest input)
        => StatUniversityRegistrationRateStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private StatUniversityRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class StatUniversityRegistrationRateStatisticsValidateStage(
    StatUniversityRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IValidateStage<StatUniversityRegistrationRateStatisticsSourceWorkbook, StatUniversityRegistrationRateStatisticsValidatedSourceWorkbook>
{
    public StatUniversityRegistrationRateStatisticsValidatedSourceWorkbook Execute(StatUniversityRegistrationRateStatisticsSourceWorkbook input)
    {
        var issues = new List<StatUniversityRegistrationRateStatisticsValidationIssue>();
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
            throw new StatUniversityRegistrationRateStatisticsImportException(issues);
        }

        return new StatUniversityRegistrationRateStatisticsValidatedSourceWorkbook(
            input,
            StatUniversityRegistrationRateStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<StatUniversityRegistrationRateStatisticsValidatedSourceWorkbook> IStage<StatUniversityRegistrationRateStatisticsSourceWorkbook, ErrorCollection<StatUniversityRegistrationRateStatisticsValidatedSourceWorkbook>>.Execute(StatUniversityRegistrationRateStatisticsSourceWorkbook input)
        => StatUniversityRegistrationRateStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private StatUniversityRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StatUniversityRegistrationRateStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IStatUniversityRegistrationRateStatisticsPeriodKeyResolver periodKeyResolver,
    StatUniversityRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<StatUniversityRegistrationRateStatisticsValidatedSourceWorkbook, StatUniversityRegistrationRateStatisticsBusinessRulesResult>
{
    public StatUniversityRegistrationRateStatisticsBusinessRulesResult Execute(StatUniversityRegistrationRateStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<StatUniversityRegistrationRateStatisticsRow>();
        var issues = new List<StatUniversityRegistrationRateStatisticsValidationIssue>();
        var diagnostics = new List<StatUniversityRegistrationRateStatisticsDiagnostic>();

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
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
                var features = NormalizeLegacyFeatures(raw.Features, raw.SourceRowNumber);
                var allowedStudent = ParseCount(
                    raw.AllowedStudent,
                    raw.SourceRowNumber,
                    StatUniversityRegistrationRateStatisticsField.AllowedStudent);
                var keepQualification = ParseCount(
                    raw.KeepQualification,
                    raw.SourceRowNumber,
                    StatUniversityRegistrationRateStatisticsField.KeepQualification);
                var registerCount = ParseCount(
                    raw.RegisterCount,
                    raw.SourceRowNumber,
                    StatUniversityRegistrationRateStatisticsField.RegisterCount);
                var foreignRegisterCount = ParseOptionalCount(
                    raw.ForeignRegisterCount,
                    raw.SourceRowNumber,
                    StatUniversityRegistrationRateStatisticsField.ForeignRegisterCount);
                var registerPercent = ParseRegisterPercent(
                    raw.RegisterPercent,
                    raw.SourceRowNumber);

                rows.Add(new StatUniversityRegistrationRateStatisticsRow(
                    raw.SourceRowNumber,
                    year,
                    semester,
                    DefaultDataSource,
                    universityId,
                    universityKey,
                    periodKey,
                    features,
                    allowedStudent,
                    keepQualification,
                    registerCount,
                    registerPercent,
                    foreignRegisterCount));
            }
            catch (StatUniversityRegistrationRateStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new StatUniversityRegistrationRateStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new StatUniversityRegistrationRateStatisticsImportException(issues);
        }

        return new StatUniversityRegistrationRateStatisticsBusinessRulesResult(rows, universityKeyResolver.Mode,
            Diagnostics: diagnostics);
    }

    private static StatUniversityRegistrationRateStatisticsRawRow ReadRawRow(
        StatUniversityRegistrationRateStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatUniversityRegistrationRateStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, StatUniversityRegistrationRateStatisticsField.Year),
            GetOptional(row, map, StatUniversityRegistrationRateStatisticsField.Semester),
            GetRequired(row, map, StatUniversityRegistrationRateStatisticsField.UniversityId),
            GetOptional(row, map, StatUniversityRegistrationRateStatisticsField.RegisterPercent),
            GetOptional(row, map, StatUniversityRegistrationRateStatisticsField.Features),
            GetOptional(row, map, StatUniversityRegistrationRateStatisticsField.AllowedStudent),
            GetOptional(row, map, StatUniversityRegistrationRateStatisticsField.KeepQualification),
            GetOptional(row, map, StatUniversityRegistrationRateStatisticsField.RegisterCount),
            GetOptional(row, map, StatUniversityRegistrationRateStatisticsField.ForeignRegisterCount));

    private static string GetRequired(
        StatUniversityRegistrationRateStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatUniversityRegistrationRateStatisticsField, int> map,
        StatUniversityRegistrationRateStatisticsField field)
    {
        var value = map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new StatUniversityRegistrationRateStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string? GetOptional(
        StatUniversityRegistrationRateStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatUniversityRegistrationRateStatisticsField, int> map,
        StatUniversityRegistrationRateStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    ErrorCollection<StatUniversityRegistrationRateStatisticsBusinessRulesResult> IStage<StatUniversityRegistrationRateStatisticsValidatedSourceWorkbook, ErrorCollection<StatUniversityRegistrationRateStatisticsBusinessRulesResult>>.Execute(StatUniversityRegistrationRateStatisticsValidatedSourceWorkbook input)
        => StatUniversityRegistrationRateStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private StatUniversityRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");

    private static readonly Regex NumericHtmlEntityPattern = new(@"&#\w+;", RegexOptions.Compiled);

    private const string DefaultDataSource = "STAT";
    private const string DefaultSemester = "1";
    private const int FeaturesMaxLength = 800;
    private const int LegacyStoredRegisterPercentScale = 4;

    private static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new StatUniversityRegistrationRateStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, StatUniversityRegistrationRateStatisticsField.Year.ToString()),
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
            _ => throw new StatUniversityRegistrationRateStatisticsImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'.", rowNumber, StatUniversityRegistrationRateStatisticsField.Semester.ToString()),
            ]),
        };
    }

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatUniversityRegistrationRateStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, StatUniversityRegistrationRateStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        StatUniversityRegistrationRateStatisticsField field,
        int? maxLength = null)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatUniversityRegistrationRateStatisticsImportException(
            [
                new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
            ]);
        }

        if (maxLength is not null && normalized.Length > maxLength.Value)
        {
            throw new StatUniversityRegistrationRateStatisticsImportException(
            [
                new("FieldTooLong", $"Value '{normalized}' exceeds max length {maxLength.Value}.", rowNumber, field.ToString()),
            ]);
        }

        return normalized;
    }

    private static string? NormalizeOptionalText(
        string? rawValue,
        int rowNumber,
        StatUniversityRegistrationRateStatisticsField field,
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
        var normalized = NormalizeOptionalText(rawValue, rowNumber, StatUniversityRegistrationRateStatisticsField.Features, maxLength: 800);
        if (normalized is null)
        {
            return null;
        }

        var decoded = NumericHtmlEntityPattern.Replace(normalized, match => WebUtility.HtmlDecode(match.Value));
        var persisted = decoded.Replace("'", "''", StringComparison.Ordinal);
        if (persisted.Length > 800)
        {
            throw new StatUniversityRegistrationRateStatisticsImportException(
            [
                new("FieldTooLong", "Converted features exceed persisted length 800.", rowNumber, StatUniversityRegistrationRateStatisticsField.Features.ToString()),
            ]);
        }
        return persisted;
    }

    private static int ParseCount(string? rawValue, int rowNumber, StatUniversityRegistrationRateStatisticsField field)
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

        throw new StatUniversityRegistrationRateStatisticsImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static int? ParseOptionalCount(string? rawValue, int rowNumber, StatUniversityRegistrationRateStatisticsField field)
    {
        var normalized = NormalizeNumericText(rawValue);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return null;
        }

        return ParseCount(normalized, rowNumber, field);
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

        throw new StatUniversityRegistrationRateStatisticsImportException(
        [
            new("InvalidPercent", $"Invalid percent '{rawValue}'.", rowNumber, StatUniversityRegistrationRateStatisticsField.RegisterPercent.ToString()),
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
public sealed class StatUniversityRegistrationRateStatisticsShapeTargetStage(
    StatUniversityRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<StatUniversityRegistrationRateStatisticsBusinessRulesResult, StatUniversityRegistrationRateStatisticsBatch>
{
    public StatUniversityRegistrationRateStatisticsBatch Execute(StatUniversityRegistrationRateStatisticsBusinessRulesResult input)
        => new(input.Rows, input.UniversityResolutionMode, input.Diagnostics);

    ErrorCollection<StatUniversityRegistrationRateStatisticsBatch> IStage<StatUniversityRegistrationRateStatisticsBusinessRulesResult, ErrorCollection<StatUniversityRegistrationRateStatisticsBatch>>.Execute(StatUniversityRegistrationRateStatisticsBusinessRulesResult input)
        => StatUniversityRegistrationRateStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private StatUniversityRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class StatUniversityRegistrationRateStatisticsPrepareWriteStage(
    StatUniversityRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<StatUniversityRegistrationRateStatisticsBatch, StatUniversityRegistrationRateStatisticsWritePlan>
{
    private const string TableName = "STAT_UNIVERSITY_REGISTRATION_RATE_STATISTICS";

    public StatUniversityRegistrationRateStatisticsWritePlan Execute(StatUniversityRegistrationRateStatisticsPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new StatUniversityRegistrationRateStatisticsWritePlanRow(
            RptSeq: index,
            TemporaryUniversityRegistrationKey: $"DRYRUN-STAT-UNIVERSITY-REGISTRATION-{index + 1:000000}",
            UniversityRegistrationSerialKey: 1,
            RptMstKey: row.PeriodKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            Features: row.Features,
            NewStudentAllowedCount: row.NewStudentAllowedCount,
            KeepQualificationCount: row.KeepQualificationCount,
            RegisterCount: row.RegisterCount,
            RegisterPercent: row.RegisterPercent,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1,
            ForeignRegisterCount: row.ForeignRegisterCount)).ToArray();

        return new StatUniversityRegistrationRateStatisticsWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            rows,
            input.Batch.Diagnostics);
    }

    ErrorCollection<StatUniversityRegistrationRateStatisticsWritePlan> IStage<StatUniversityRegistrationRateStatisticsBatch, ErrorCollection<StatUniversityRegistrationRateStatisticsWritePlan>>.Execute(StatUniversityRegistrationRateStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return StatUniversityRegistrationRateStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new StatUniversityRegistrationRateStatisticsPrepareWriteInput(
                input,
                pipelineContext.Request.Target == StatUniversityRegistrationRateStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private StatUniversityRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatUniversityRegistrationRateStatisticsCommitStage(
    IStatUniversityRegistrationRateStatisticsPersistence persistence,
    StatUniversityRegistrationRateStatisticsSeedPipelineContext? context = null)
    : ICommitStage<StatUniversityRegistrationRateStatisticsWritePlan, StatUniversityRegistrationRateStatisticsCommitResult>
{
    public StatUniversityRegistrationRateStatisticsCommitResult Execute(StatUniversityRegistrationRateStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<StatUniversityRegistrationRateStatisticsCommitResult> IStage<StatUniversityRegistrationRateStatisticsWritePlan, ErrorCollection<StatUniversityRegistrationRateStatisticsCommitResult>>.Execute(StatUniversityRegistrationRateStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return StatUniversityRegistrationRateStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new StatUniversityRegistrationRateStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private StatUniversityRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class StatUniversityRegistrationRateStatisticsProjectResultStage(
    StatUniversityRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<StatUniversityRegistrationRateStatisticsCommitResult, StatUniversityRegistrationRateStatisticsImportOutcome>
{
    public StatUniversityRegistrationRateStatisticsImportOutcome Execute(StatUniversityRegistrationRateStatisticsProjectResultInput input)
        => Project(input);

    private static StatUniversityRegistrationRateStatisticsImportOutcome Project(
        StatUniversityRegistrationRateStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence,
            Diagnostics: input.CommitResult.WritePlan.Diagnostics ?? []);

    StatUniversityRegistrationRateStatisticsImportOutcome IStage<StatUniversityRegistrationRateStatisticsCommitResult, StatUniversityRegistrationRateStatisticsImportOutcome>.Execute(StatUniversityRegistrationRateStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new StatUniversityRegistrationRateStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private StatUniversityRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record StatUniversityRegistrationRateStatisticsBusinessRulesResult(
    IReadOnlyList<StatUniversityRegistrationRateStatisticsRow> Rows,
    string UniversityResolutionMode,
    IReadOnlyList<StatUniversityRegistrationRateStatisticsDiagnostic>? Diagnostics = null);

public sealed record StatUniversityRegistrationRateStatisticsPrepareWriteInput(
    StatUniversityRegistrationRateStatisticsBatch Batch,
    bool DryRun);

public sealed record StatUniversityRegistrationRateStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StatUniversityRegistrationRateStatisticsStageTrace> StageTraces,
    StatUniversityRegistrationRateStatisticsCommitResult CommitResult);
