using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StatSystemRegistrationRateStatisticsReadSourceStage(
    StatSystemRegistrationRateStatisticsWorksheetReader reader,
    StatSystemRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<StatSystemRegistrationRateStatisticsImportRequest, StatSystemRegistrationRateStatisticsSourceWorkbook>
{
    public StatSystemRegistrationRateStatisticsSourceWorkbook Execute(StatSystemRegistrationRateStatisticsImportRequest input)
        => reader.Read(input);

    ErrorCollection<StatSystemRegistrationRateStatisticsSourceWorkbook> IStage<StatSystemRegistrationRateStatisticsImportRequest, ErrorCollection<StatSystemRegistrationRateStatisticsSourceWorkbook>>.Execute(StatSystemRegistrationRateStatisticsImportRequest input)
        => StatSystemRegistrationRateStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private StatSystemRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class StatSystemRegistrationRateStatisticsValidateStage(
    StatSystemRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IValidateStage<StatSystemRegistrationRateStatisticsSourceWorkbook, StatSystemRegistrationRateStatisticsValidatedSourceWorkbook>
{
    public StatSystemRegistrationRateStatisticsValidatedSourceWorkbook Execute(StatSystemRegistrationRateStatisticsSourceWorkbook input)
    {
        var issues = new List<StatSystemRegistrationRateStatisticsValidationIssue>();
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
            throw new StatSystemRegistrationRateStatisticsImportException(issues);
        }

        return new StatSystemRegistrationRateStatisticsValidatedSourceWorkbook(
            input,
            StatSystemRegistrationRateStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<StatSystemRegistrationRateStatisticsValidatedSourceWorkbook> IStage<StatSystemRegistrationRateStatisticsSourceWorkbook, ErrorCollection<StatSystemRegistrationRateStatisticsValidatedSourceWorkbook>>.Execute(StatSystemRegistrationRateStatisticsSourceWorkbook input)
        => StatSystemRegistrationRateStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private StatSystemRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StatSystemRegistrationRateStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IStatSystemRegistrationRateStatisticsPeriodKeyResolver periodKeyResolver,
    StatSystemRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<StatSystemRegistrationRateStatisticsValidatedSourceWorkbook, StatSystemRegistrationRateStatisticsBusinessRulesResult>
{
    public StatSystemRegistrationRateStatisticsBusinessRulesResult Execute(StatSystemRegistrationRateStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<StatSystemRegistrationRateStatisticsRow>();
        var issues = new List<StatSystemRegistrationRateStatisticsValidationIssue>();

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = StatSystemRegistrationRateStatisticsValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var semester = StatSystemRegistrationRateStatisticsValueParser.ParseSemester(raw.Semester, raw.SourceRowNumber);
                var universityId = StatSystemRegistrationRateStatisticsValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    continue;
                }

                var periodKey = periodKeyResolver.Resolve(year, semester, raw.SourceRowNumber);
                var dns = StatSystemRegistrationRateStatisticsValueParser.NormalizeRequiredText(
                    raw.Dns,
                    raw.SourceRowNumber,
                    StatSystemRegistrationRateStatisticsField.Dns,
                    maxLength: 12);
                var level = StatSystemRegistrationRateStatisticsValueParser.NormalizeRequiredText(
                    raw.Level,
                    raw.SourceRowNumber,
                    StatSystemRegistrationRateStatisticsField.Level,
                    maxLength: 12);
                var features = StatSystemRegistrationRateStatisticsValueParser.NormalizeLegacyFeatures(raw.Features, raw.SourceRowNumber);
                var website = StatSystemRegistrationRateStatisticsValueParser.BuildDefaultWebsite();
                var allowedStudent = StatSystemRegistrationRateStatisticsValueParser.ParseCount(
                    raw.AllowedStudent,
                    raw.SourceRowNumber,
                    StatSystemRegistrationRateStatisticsField.AllowedStudent);
                var keepQualification = StatSystemRegistrationRateStatisticsValueParser.ParseCount(
                    raw.KeepQualification,
                    raw.SourceRowNumber,
                    StatSystemRegistrationRateStatisticsField.KeepQualification);
                var registerCount = StatSystemRegistrationRateStatisticsValueParser.ParseCount(
                    raw.RegisterCount,
                    raw.SourceRowNumber,
                    StatSystemRegistrationRateStatisticsField.RegisterCount);
                var foreignRegisterCount = StatSystemRegistrationRateStatisticsValueParser.ParseCount(
                    raw.ForeignRegisterCount,
                    raw.SourceRowNumber,
                    StatSystemRegistrationRateStatisticsField.ForeignRegisterCount);
                var registerPercent = StatSystemRegistrationRateStatisticsValueParser.ParseRegisterPercent(
                    raw.RegisterPercent,
                    raw.SourceRowNumber);

                rows.Add(new StatSystemRegistrationRateStatisticsRow(
                    raw.SourceRowNumber,
                    year,
                    semester,
                    StatSystemRegistrationRateStatisticsValueParser.DefaultDataSource,
                    universityId,
                    universityKey,
                    periodKey,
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
            catch (StatSystemRegistrationRateStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new StatSystemRegistrationRateStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new StatSystemRegistrationRateStatisticsImportException(issues);
        }

        return new StatSystemRegistrationRateStatisticsBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static StatSystemRegistrationRateStatisticsRawRow ReadRawRow(
        StatSystemRegistrationRateStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatSystemRegistrationRateStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, StatSystemRegistrationRateStatisticsField.Year),
            GetOptional(row, map, StatSystemRegistrationRateStatisticsField.Semester),
            GetRequired(row, map, StatSystemRegistrationRateStatisticsField.UniversityId),
            GetRequired(row, map, StatSystemRegistrationRateStatisticsField.Dns),
            GetRequired(row, map, StatSystemRegistrationRateStatisticsField.Level),
            GetOptional(row, map, StatSystemRegistrationRateStatisticsField.RegisterPercent),
            GetOptional(row, map, StatSystemRegistrationRateStatisticsField.Features),
            GetOptional(row, map, StatSystemRegistrationRateStatisticsField.AllowedStudent),
            GetOptional(row, map, StatSystemRegistrationRateStatisticsField.KeepQualification),
            GetOptional(row, map, StatSystemRegistrationRateStatisticsField.RegisterCount),
            GetOptional(row, map, StatSystemRegistrationRateStatisticsField.ForeignRegisterCount));

    private static string GetRequired(
        StatSystemRegistrationRateStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatSystemRegistrationRateStatisticsField, int> map,
        StatSystemRegistrationRateStatisticsField field)
    {
        var value = map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new StatSystemRegistrationRateStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string? GetOptional(
        StatSystemRegistrationRateStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatSystemRegistrationRateStatisticsField, int> map,
        StatSystemRegistrationRateStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : string.Empty;

    ErrorCollection<StatSystemRegistrationRateStatisticsBusinessRulesResult> IStage<StatSystemRegistrationRateStatisticsValidatedSourceWorkbook, ErrorCollection<StatSystemRegistrationRateStatisticsBusinessRulesResult>>.Execute(StatSystemRegistrationRateStatisticsValidatedSourceWorkbook input)
        => StatSystemRegistrationRateStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private StatSystemRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class StatSystemRegistrationRateStatisticsShapeTargetStage(
    StatSystemRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<StatSystemRegistrationRateStatisticsBusinessRulesResult, StatSystemRegistrationRateStatisticsBatch>
{
    public StatSystemRegistrationRateStatisticsBatch Execute(StatSystemRegistrationRateStatisticsBusinessRulesResult input)
        => new(input.Rows, input.UniversityResolutionMode);

    ErrorCollection<StatSystemRegistrationRateStatisticsBatch> IStage<StatSystemRegistrationRateStatisticsBusinessRulesResult, ErrorCollection<StatSystemRegistrationRateStatisticsBatch>>.Execute(StatSystemRegistrationRateStatisticsBusinessRulesResult input)
        => StatSystemRegistrationRateStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private StatSystemRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class StatSystemRegistrationRateStatisticsPrepareWriteStage(
    StatSystemRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<StatSystemRegistrationRateStatisticsBatch, StatSystemRegistrationRateStatisticsWritePlan>
{
    private const string TableName = "STAT_SYSTEM_REGISTRATION_RATE_STATISTICS";

    public StatSystemRegistrationRateStatisticsWritePlan Execute(StatSystemRegistrationRateStatisticsPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new StatSystemRegistrationRateStatisticsWritePlanRow(
            RptSeq: index,
            TemporarySystemRegistrationKey: $"DRYRUN-STAT-SYSTEM-REGISTRATION-{index + 1:000000}",
            SystemRegistrationSerialKey: 1,
            RptMstKey: row.PeriodKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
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

        return new StatSystemRegistrationRateStatisticsWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<StatSystemRegistrationRateStatisticsWritePlan> IStage<StatSystemRegistrationRateStatisticsBatch, ErrorCollection<StatSystemRegistrationRateStatisticsWritePlan>>.Execute(StatSystemRegistrationRateStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return StatSystemRegistrationRateStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new StatSystemRegistrationRateStatisticsPrepareWriteInput(
                input,
                pipelineContext.Request.Target == StatSystemRegistrationRateStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private StatSystemRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatSystemRegistrationRateStatisticsCommitStage(
    IStatSystemRegistrationRateStatisticsPersistence persistence,
    StatSystemRegistrationRateStatisticsSeedPipelineContext? context = null)
    : ICommitStage<StatSystemRegistrationRateStatisticsWritePlan, StatSystemRegistrationRateStatisticsCommitResult>
{
    public StatSystemRegistrationRateStatisticsCommitResult Execute(StatSystemRegistrationRateStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<StatSystemRegistrationRateStatisticsCommitResult> IStage<StatSystemRegistrationRateStatisticsWritePlan, ErrorCollection<StatSystemRegistrationRateStatisticsCommitResult>>.Execute(StatSystemRegistrationRateStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return StatSystemRegistrationRateStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new StatSystemRegistrationRateStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private StatSystemRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class StatSystemRegistrationRateStatisticsProjectResultStage(
    StatSystemRegistrationRateStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<StatSystemRegistrationRateStatisticsCommitResult, StatSystemRegistrationRateStatisticsImportOutcome>
{
    public StatSystemRegistrationRateStatisticsImportOutcome Execute(StatSystemRegistrationRateStatisticsProjectResultInput input)
        => Project(input);

    private static StatSystemRegistrationRateStatisticsImportOutcome Project(
        StatSystemRegistrationRateStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    StatSystemRegistrationRateStatisticsImportOutcome IStage<StatSystemRegistrationRateStatisticsCommitResult, StatSystemRegistrationRateStatisticsImportOutcome>.Execute(StatSystemRegistrationRateStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new StatSystemRegistrationRateStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private StatSystemRegistrationRateStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record StatSystemRegistrationRateStatisticsBusinessRulesResult(
    IReadOnlyList<StatSystemRegistrationRateStatisticsRow> Rows,
    string UniversityResolutionMode);

public sealed record StatSystemRegistrationRateStatisticsPrepareWriteInput(
    StatSystemRegistrationRateStatisticsBatch Batch,
    bool DryRun);

public sealed record StatSystemRegistrationRateStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StatSystemRegistrationRateStatisticsStageTrace> StageTraces,
    StatSystemRegistrationRateStatisticsCommitResult CommitResult);
