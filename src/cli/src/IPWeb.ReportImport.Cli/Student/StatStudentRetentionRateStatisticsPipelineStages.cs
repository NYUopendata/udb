using System.Globalization;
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
public sealed class StatStudentRetentionRateStatisticsReadSourceStage(
    StatStudentRetentionRateStatisticsWorksheetReader reader,
    StatStudentRetentionRateStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<StatStudentRetentionRateStatisticsImportRequest, StatStudentRetentionRateStatisticsSourceWorkbook>
{
    public StatStudentRetentionRateStatisticsSourceWorkbook Execute(StatStudentRetentionRateStatisticsImportRequest input)
        => reader.Read(input);

    ErrorCollection<StatStudentRetentionRateStatisticsSourceWorkbook> IStage<StatStudentRetentionRateStatisticsImportRequest, ErrorCollection<StatStudentRetentionRateStatisticsSourceWorkbook>>.Execute(StatStudentRetentionRateStatisticsImportRequest input)
        => StatStudentRetentionRateStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private StatStudentRetentionRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class StatStudentRetentionRateStatisticsValidateStage(
    StatStudentRetentionRateStatisticsSeedPipelineContext? context = null)
    : IValidateStage<StatStudentRetentionRateStatisticsSourceWorkbook, StatStudentRetentionRateStatisticsValidatedSourceWorkbook>
{
    public StatStudentRetentionRateStatisticsValidatedSourceWorkbook Execute(StatStudentRetentionRateStatisticsSourceWorkbook input)
    {
        var issues = new List<StatStudentRetentionRateStatisticsValidationIssue>();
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
            throw new StatStudentRetentionRateStatisticsImportException(issues);
        }

        return new StatStudentRetentionRateStatisticsValidatedSourceWorkbook(
            input,
            StatStudentRetentionRateStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<StatStudentRetentionRateStatisticsValidatedSourceWorkbook> IStage<StatStudentRetentionRateStatisticsSourceWorkbook, ErrorCollection<StatStudentRetentionRateStatisticsValidatedSourceWorkbook>>.Execute(StatStudentRetentionRateStatisticsSourceWorkbook input)
        => StatStudentRetentionRateStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private StatStudentRetentionRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StatStudentRetentionRateStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IStatStudentRetentionRateStatisticsPeriodKeyResolver periodKeyResolver,
    StatStudentRetentionRateStatisticsSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<StatStudentRetentionRateStatisticsValidatedSourceWorkbook, StatStudentRetentionRateStatisticsBusinessRulesResult>
{
    public StatStudentRetentionRateStatisticsBusinessRulesResult Execute(StatStudentRetentionRateStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<StatStudentRetentionRateStatisticsRuledRow>();
        var issues = new List<StatStudentRetentionRateStatisticsValidationIssue>();
        var diagnostics = new List<StatStudentRetentionRateStatisticsDiagnostic>();

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = ParseYear(raw.Year, raw.SourceRowNumber);
                var semester = ParseSemester(null, raw.SourceRowNumber);
                var universityId = NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    diagnostics.Add(new("UniversityNotFoundSkipped", raw.SourceRowNumber, "UniversityId",
                        $"學校代碼 {universityId} 查無有效學校（ACTIVE 且非舊校），本列未匯入。"));
                    continue;
                }

                var periodKey = periodKeyResolver.Resolve(year, semester, raw.SourceRowNumber);
                var systems = new List<StatStudentRetentionSystemMetrics>();
                TryAddSystemMetrics(raw.RetentionRateBachelorDay, raw.ExFreshmanBachelorDay, raw.CurrentSophomoreBachelorDay, StatStudentRetentionSystemKind.BachelorDay, StatStudentRetentionRateStatisticsField.RetentionRateBachelorDay, StatStudentRetentionRateStatisticsField.ExFreshmanBachelorDay, StatStudentRetentionRateStatisticsField.CurrentSophomoreBachelorDay);
                TryAddSystemMetrics(raw.RetentionRateBachelorNight, raw.ExFreshmanBachelorNight, raw.CurrentSophomoreBachelorNight, StatStudentRetentionSystemKind.BachelorNight, StatStudentRetentionRateStatisticsField.RetentionRateBachelorNight, StatStudentRetentionRateStatisticsField.ExFreshmanBachelorNight, StatStudentRetentionRateStatisticsField.CurrentSophomoreBachelorNight);
                TryAddSystemMetrics(raw.RetentionRateAssociateDay, raw.ExFreshmanAssociateDay, raw.CurrentSophomoreAssociateDay, StatStudentRetentionSystemKind.AssociateDay, StatStudentRetentionRateStatisticsField.RetentionRateAssociateDay, StatStudentRetentionRateStatisticsField.ExFreshmanAssociateDay, StatStudentRetentionRateStatisticsField.CurrentSophomoreAssociateDay);
                TryAddSystemMetrics(raw.RetentionRateAssociateNight, raw.ExFreshmanAssociateNight, raw.CurrentSophomoreAssociateNight, StatStudentRetentionSystemKind.AssociateNight, StatStudentRetentionRateStatisticsField.RetentionRateAssociateNight, StatStudentRetentionRateStatisticsField.ExFreshmanAssociateNight, StatStudentRetentionRateStatisticsField.CurrentSophomoreAssociateNight);
                TryAddSystemMetrics(raw.RetentionRateFiveYear, raw.ExFreshmanFiveYear, raw.CurrentSophomoreFiveYear, StatStudentRetentionSystemKind.FiveYear, StatStudentRetentionRateStatisticsField.RetentionRateFiveYear, StatStudentRetentionRateStatisticsField.ExFreshmanFiveYear, StatStudentRetentionRateStatisticsField.CurrentSophomoreFiveYear);

                rows.Add(new StatStudentRetentionRateStatisticsRuledRow(raw.SourceRowNumber, year, semester,
                    universityId, universityKey, periodKey, systems));

                void TryAddSystemMetrics(
                    string? rawRetentionRate,
                    string? rawExFreshman,
                    string? rawCurrentSophomore,
                    StatStudentRetentionSystemKind kind,
                    StatStudentRetentionRateStatisticsField retentionField,
                    StatStudentRetentionRateStatisticsField exFreshmanField,
                    StatStudentRetentionRateStatisticsField currentSophomoreField)
                {
                    if (!HasMetric(rawRetentionRate))
                    {
                        // Legacy parity (FrmStatStudentRetentionRateStatistics): every school always gets all five systems;
                        // a blank rate/count means 0. Only a blank rate with retained sophomores (B > 0) contradicts C = B/A.
                        var blankRateFreshman = ParseCountOrZero(rawExFreshman, raw.SourceRowNumber, exFreshmanField);
                        var blankRateSophomore = ParseCountOrZero(rawCurrentSophomore, raw.SourceRowNumber, currentSophomoreField);
                        if (blankRateSophomore > 0)
                        {
                            diagnostics.Add(new("RetentionRateBlankWithSophomores", raw.SourceRowNumber, retentionField.ToString(),
                                $"學校代碼 {universityId} 穩定率空白（存 0），但當學年2年級人數為 {blankRateSophomore}（前一學年1年級 {blankRateFreshman}），與 C=B/A 不符；請確認來源。"));
                        }

                        systems.Add(new StatStudentRetentionSystemMetrics(kind, blankRateFreshman, blankRateSophomore, 0m));
                        return;
                    }

                    var exFreshman = ParseRequiredCount(rawExFreshman, raw.SourceRowNumber, exFreshmanField);
                    var currentSophomore = ParseRequiredCount(rawCurrentSophomore, raw.SourceRowNumber, currentSophomoreField);
                    var retentionRate = ParseRetentionRate(rawRetentionRate, raw.SourceRowNumber, retentionField);

                    systems.Add(new StatStudentRetentionSystemMetrics(kind, exFreshman, currentSophomore, retentionRate));
                }
            }
            catch (StatStudentRetentionRateStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new StatStudentRetentionRateStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new StatStudentRetentionRateStatisticsImportException(issues);
        }

        return new StatStudentRetentionRateStatisticsBusinessRulesResult(rows, universityKeyResolver.Mode,
            Diagnostics: diagnostics);
    }

    private const string DefaultSemester = "1";
    private const int LegacyStoredRetentionPercentScale = 2;

    private static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new StatStudentRetentionRateStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, StatStudentRetentionRateStatisticsField.Year.ToString()),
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
            _ => throw new StatStudentRetentionRateStatisticsImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'.", rowNumber, StatStudentRetentionRateStatisticsField.Semester.ToString()),
            ]),
        };
    }

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatStudentRetentionRateStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, StatStudentRetentionRateStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static bool HasMetric(string? rawValue)
        => !string.IsNullOrWhiteSpace(NormalizeNumericText(rawValue));

    /// <summary>Blank-rate systems only: legacy TryParse semantics, so blank or non-numeric counts become 0.</summary>
    private static int ParseCountOrZero(string? rawValue, int rowNumber, StatStudentRetentionRateStatisticsField field)
    {
        if (string.IsNullOrWhiteSpace(NormalizeNumericText(rawValue))) return 0;
        try { return ParseRequiredCount(rawValue, rowNumber, field); }
        catch (StatStudentRetentionRateStatisticsImportException) { return 0; }
    }

    private static int ParseRequiredCount(string? rawValue, int rowNumber, StatStudentRetentionRateStatisticsField field)
    {
        var normalized = NormalizeNumericText(rawValue);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatStudentRetentionRateStatisticsImportException(
            [
                new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
            ]);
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

        throw new StatStudentRetentionRateStatisticsImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static decimal ParseRetentionRate(string? rawValue, int rowNumber, StatStudentRetentionRateStatisticsField field)
    {
        var normalized = NormalizeNumericText(rawValue);
        if (!decimal.TryParse(
                normalized,
                NumberStyles.Float | NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture,
                out var value) ||
            value < 0)
        {
            throw new StatStudentRetentionRateStatisticsImportException(
            [
                new("InvalidPercent", $"Invalid retention rate '{rawValue}'.", rowNumber, field.ToString()),
            ]);
        }

        var scaled = rawValue is not null && rawValue.Contains('%', StringComparison.Ordinal)
            ? value
            : value <= 1m
                ? value * 100m
                : value;

        return Math.Round(scaled, LegacyStoredRetentionPercentScale, MidpointRounding.AwayFromZero);
    }

    private static string NormalizeNumericText(string? rawValue)
        => rawValue?
               .Replace(",", string.Empty, StringComparison.Ordinal)
               .Replace("%", string.Empty, StringComparison.Ordinal)
               .Trim()
            ?? string.Empty;

    private static StatStudentRetentionRateStatisticsRawRow ReadRawRow(
        StatStudentRetentionRateStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatStudentRetentionRateStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, StatStudentRetentionRateStatisticsField.Year),
            GetRequired(row, map, StatStudentRetentionRateStatisticsField.UniversityId),
            GetOptional(row, map, StatStudentRetentionRateStatisticsField.RetentionRateBachelorDay),
            GetOptional(row, map, StatStudentRetentionRateStatisticsField.RetentionRateBachelorNight),
            GetOptional(row, map, StatStudentRetentionRateStatisticsField.RetentionRateAssociateDay),
            GetOptional(row, map, StatStudentRetentionRateStatisticsField.RetentionRateAssociateNight),
            GetOptional(row, map, StatStudentRetentionRateStatisticsField.RetentionRateFiveYear),
            GetOptional(row, map, StatStudentRetentionRateStatisticsField.ExFreshmanBachelorDay),
            GetOptional(row, map, StatStudentRetentionRateStatisticsField.ExFreshmanBachelorNight),
            GetOptional(row, map, StatStudentRetentionRateStatisticsField.ExFreshmanAssociateDay),
            GetOptional(row, map, StatStudentRetentionRateStatisticsField.ExFreshmanAssociateNight),
            GetOptional(row, map, StatStudentRetentionRateStatisticsField.ExFreshmanFiveYear),
            GetOptional(row, map, StatStudentRetentionRateStatisticsField.CurrentSophomoreBachelorDay),
            GetOptional(row, map, StatStudentRetentionRateStatisticsField.CurrentSophomoreBachelorNight),
            GetOptional(row, map, StatStudentRetentionRateStatisticsField.CurrentSophomoreAssociateDay),
            GetOptional(row, map, StatStudentRetentionRateStatisticsField.CurrentSophomoreAssociateNight),
            GetOptional(row, map, StatStudentRetentionRateStatisticsField.CurrentSophomoreFiveYear));

    private static string GetRequired(
        StatStudentRetentionRateStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatStudentRetentionRateStatisticsField, int> map,
        StatStudentRetentionRateStatisticsField field)
    {
        var value = map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new StatStudentRetentionRateStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string? GetOptional(
        StatStudentRetentionRateStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatStudentRetentionRateStatisticsField, int> map,
        StatStudentRetentionRateStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : string.Empty;

    ErrorCollection<StatStudentRetentionRateStatisticsBusinessRulesResult> IStage<StatStudentRetentionRateStatisticsValidatedSourceWorkbook, ErrorCollection<StatStudentRetentionRateStatisticsBusinessRulesResult>>.Execute(StatStudentRetentionRateStatisticsValidatedSourceWorkbook input)
        => StatStudentRetentionRateStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private StatStudentRetentionRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class StatStudentRetentionRateStatisticsShapeTargetStage(
    StatStudentRetentionRateStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<StatStudentRetentionRateStatisticsBusinessRulesResult, StatStudentRetentionRateStatisticsBatch>
{
    public StatStudentRetentionRateStatisticsBatch Execute(StatStudentRetentionRateStatisticsBusinessRulesResult input)
    {
        var rows = new List<StatStudentRetentionRateStatisticsRow>();
        foreach (var source in input.Rows)
        {
            foreach (var metrics in source.Systems)
            {
                var (dns, level, systemId) = metrics.Kind switch
                {
                    StatStudentRetentionSystemKind.BachelorDay => ("D", "B", "4R"),
                    StatStudentRetentionSystemKind.BachelorNight => ("N", "B", "4T"),
                    StatStudentRetentionSystemKind.AssociateDay => ("D", "2", "2R"),
                    StatStudentRetentionSystemKind.AssociateNight => ("N", "2", "2T"),
                    StatStudentRetentionSystemKind.FiveYear => ("D", "5", "5"),
                    _ => throw new InvalidOperationException("Unsupported retention system kind."),
                };
                rows.Add(new StatStudentRetentionRateStatisticsRow(source.SourceRowNumber, source.Year, source.Semester,
                    "STUDB", source.UniversityId, source.UniversityKey, source.PeriodKey,
                    dns, level, systemId, metrics.ExFreshman, metrics.CurrentSophomore, metrics.RetentionPercent));
            }
        }
        return new(rows, input.UniversityResolutionMode, input.Diagnostics);
    }

    ErrorCollection<StatStudentRetentionRateStatisticsBatch> IStage<StatStudentRetentionRateStatisticsBusinessRulesResult, ErrorCollection<StatStudentRetentionRateStatisticsBatch>>.Execute(StatStudentRetentionRateStatisticsBusinessRulesResult input)
        => StatStudentRetentionRateStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private StatStudentRetentionRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class StatStudentRetentionRateStatisticsPrepareWriteStage(
    StatStudentRetentionRateStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<StatStudentRetentionRateStatisticsBatch, StatStudentRetentionRateStatisticsWritePlan>
{
    private const string TableName = "STAT_STUDENT_RETENTION_RATE_STATISTICS";

    public StatStudentRetentionRateStatisticsWritePlan Execute(StatStudentRetentionRateStatisticsPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new StatStudentRetentionRateStatisticsWritePlanRow(
            RptSeq: index,
            TemporaryStudentRetentionRateKey: $"DRYRUN-STAT-STUDENT-RETENTION-{index + 1:000000}",
            StudentRetentionRateSerialKey: 1,
            RptMstKey: row.PeriodKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            Dns: row.Dns,
            Level: row.Level,
            SystemId: row.SystemId,
            ExFreshman: row.ExFreshman,
            CurrentSophomore: row.CurrentSophomore,
            ExRetentionRate: row.ExRetentionRate,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new StatStudentRetentionRateStatisticsWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            rows,
            input.Batch.Diagnostics);
    }

    ErrorCollection<StatStudentRetentionRateStatisticsWritePlan> IStage<StatStudentRetentionRateStatisticsBatch, ErrorCollection<StatStudentRetentionRateStatisticsWritePlan>>.Execute(StatStudentRetentionRateStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return StatStudentRetentionRateStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new StatStudentRetentionRateStatisticsPrepareWriteInput(
                input,
                pipelineContext.Request.Target == StatStudentRetentionRateStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private StatStudentRetentionRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatStudentRetentionRateStatisticsCommitStage(
    IStatStudentRetentionRateStatisticsPersistence persistence,
    StatStudentRetentionRateStatisticsSeedPipelineContext? context = null)
    : ICommitStage<StatStudentRetentionRateStatisticsWritePlan, StatStudentRetentionRateStatisticsCommitResult>
{
    public StatStudentRetentionRateStatisticsCommitResult Execute(StatStudentRetentionRateStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<StatStudentRetentionRateStatisticsCommitResult> IStage<StatStudentRetentionRateStatisticsWritePlan, ErrorCollection<StatStudentRetentionRateStatisticsCommitResult>>.Execute(StatStudentRetentionRateStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return StatStudentRetentionRateStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new StatStudentRetentionRateStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private StatStudentRetentionRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class StatStudentRetentionRateStatisticsProjectResultStage(
    StatStudentRetentionRateStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<StatStudentRetentionRateStatisticsCommitResult, StatStudentRetentionRateStatisticsImportOutcome>
{
    public StatStudentRetentionRateStatisticsImportOutcome Execute(StatStudentRetentionRateStatisticsProjectResultInput input)
        => Project(input);

    private static StatStudentRetentionRateStatisticsImportOutcome Project(
        StatStudentRetentionRateStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence,
            Diagnostics: input.CommitResult.WritePlan.Diagnostics ?? []);

    StatStudentRetentionRateStatisticsImportOutcome IStage<StatStudentRetentionRateStatisticsCommitResult, StatStudentRetentionRateStatisticsImportOutcome>.Execute(StatStudentRetentionRateStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new StatStudentRetentionRateStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private StatStudentRetentionRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record StatStudentRetentionRateStatisticsBusinessRulesResult(
    IReadOnlyList<StatStudentRetentionRateStatisticsRuledRow> Rows,
    string UniversityResolutionMode,
    IReadOnlyList<StatStudentRetentionRateStatisticsDiagnostic>? Diagnostics = null);

public sealed record StatStudentRetentionRateStatisticsPrepareWriteInput(
    StatStudentRetentionRateStatisticsBatch Batch,
    bool DryRun);

public sealed record StatStudentRetentionRateStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StatStudentRetentionRateStatisticsStageTrace> StageTraces,
    StatStudentRetentionRateStatisticsCommitResult CommitResult);
