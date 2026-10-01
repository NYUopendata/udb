using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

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
        var rows = new List<StatStudentRetentionRateStatisticsRow>();
        var issues = new List<StatStudentRetentionRateStatisticsValidationIssue>();

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = StatStudentRetentionRateStatisticsValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var semester = StatStudentRetentionRateStatisticsValueParser.ParseSemester(null, raw.SourceRowNumber);
                var universityId = StatStudentRetentionRateStatisticsValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    continue;
                }

                var periodKey = periodKeyResolver.Resolve(year, semester, raw.SourceRowNumber);
                TryAddSystemRow(raw.RetentionRateBachelorDay, raw.ExFreshmanBachelorDay, raw.CurrentSophomoreBachelorDay, "D", "B", "4R", StatStudentRetentionRateStatisticsField.RetentionRateBachelorDay, StatStudentRetentionRateStatisticsField.ExFreshmanBachelorDay, StatStudentRetentionRateStatisticsField.CurrentSophomoreBachelorDay);
                TryAddSystemRow(raw.RetentionRateBachelorNight, raw.ExFreshmanBachelorNight, raw.CurrentSophomoreBachelorNight, "N", "B", "4T", StatStudentRetentionRateStatisticsField.RetentionRateBachelorNight, StatStudentRetentionRateStatisticsField.ExFreshmanBachelorNight, StatStudentRetentionRateStatisticsField.CurrentSophomoreBachelorNight);
                TryAddSystemRow(raw.RetentionRateAssociateDay, raw.ExFreshmanAssociateDay, raw.CurrentSophomoreAssociateDay, "D", "2", "2R", StatStudentRetentionRateStatisticsField.RetentionRateAssociateDay, StatStudentRetentionRateStatisticsField.ExFreshmanAssociateDay, StatStudentRetentionRateStatisticsField.CurrentSophomoreAssociateDay);
                TryAddSystemRow(raw.RetentionRateAssociateNight, raw.ExFreshmanAssociateNight, raw.CurrentSophomoreAssociateNight, "N", "2", "2T", StatStudentRetentionRateStatisticsField.RetentionRateAssociateNight, StatStudentRetentionRateStatisticsField.ExFreshmanAssociateNight, StatStudentRetentionRateStatisticsField.CurrentSophomoreAssociateNight);
                TryAddSystemRow(raw.RetentionRateFiveYear, raw.ExFreshmanFiveYear, raw.CurrentSophomoreFiveYear, "D", "5", "5", StatStudentRetentionRateStatisticsField.RetentionRateFiveYear, StatStudentRetentionRateStatisticsField.ExFreshmanFiveYear, StatStudentRetentionRateStatisticsField.CurrentSophomoreFiveYear);

                void TryAddSystemRow(
                    string? rawRetentionRate,
                    string? rawExFreshman,
                    string? rawCurrentSophomore,
                    string dns,
                    string level,
                    string systemId,
                    StatStudentRetentionRateStatisticsField retentionField,
                    StatStudentRetentionRateStatisticsField exFreshmanField,
                    StatStudentRetentionRateStatisticsField currentSophomoreField)
                {
                    if (!StatStudentRetentionRateStatisticsValueParser.HasMetric(rawRetentionRate))
                    {
                        return;
                    }

                    var exFreshman = StatStudentRetentionRateStatisticsValueParser.ParseRequiredCount(rawExFreshman, raw.SourceRowNumber, exFreshmanField);
                    var currentSophomore = StatStudentRetentionRateStatisticsValueParser.ParseRequiredCount(rawCurrentSophomore, raw.SourceRowNumber, currentSophomoreField);
                    var retentionRate = StatStudentRetentionRateStatisticsValueParser.ParseRetentionRate(rawRetentionRate, raw.SourceRowNumber, retentionField);

                    rows.Add(new StatStudentRetentionRateStatisticsRow(
                        raw.SourceRowNumber,
                        year,
                        semester,
                        StatStudentRetentionRateStatisticsValueParser.DefaultDataSource,
                        universityId,
                        universityKey,
                        periodKey,
                        dns,
                        level,
                        systemId,
                        exFreshman,
                        currentSophomore,
                        retentionRate));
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

        return new StatStudentRetentionRateStatisticsBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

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
        => new(input.Rows, input.UniversityResolutionMode);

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
            rows);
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
            Persistence: input.CommitResult.Persistence);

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
    IReadOnlyList<StatStudentRetentionRateStatisticsRow> Rows,
    string UniversityResolutionMode);

public sealed record StatStudentRetentionRateStatisticsPrepareWriteInput(
    StatStudentRetentionRateStatisticsBatch Batch,
    bool DryRun);

public sealed record StatStudentRetentionRateStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StatStudentRetentionRateStatisticsStageTrace> StageTraces,
    StatStudentRetentionRateStatisticsCommitResult CommitResult);
