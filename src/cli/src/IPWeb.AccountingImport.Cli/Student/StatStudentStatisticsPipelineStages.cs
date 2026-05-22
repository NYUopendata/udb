using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StatStudentStatisticsReadSourceStage(
    StatStudentStatisticsWorksheetReader reader,
    StatStudentStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<StatStudentStatisticsImportRequest, StatStudentStatisticsSourceWorkbook>
{
    public StatStudentStatisticsSourceWorkbook Execute(StatStudentStatisticsImportRequest input) => reader.Read(input);

    ErrorCollection<StatStudentStatisticsSourceWorkbook> IStage<StatStudentStatisticsImportRequest, ErrorCollection<StatStudentStatisticsSourceWorkbook>>.Execute(StatStudentStatisticsImportRequest input)
        => StatStudentStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private StatStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class StatStudentStatisticsValidateStage(StatStudentStatisticsSeedPipelineContext? context = null)
    : IValidateStage<StatStudentStatisticsSourceWorkbook, StatStudentStatisticsValidatedSourceWorkbook>
{
    public StatStudentStatisticsValidatedSourceWorkbook Execute(StatStudentStatisticsSourceWorkbook input)
    {
        var issues = new List<StatStudentStatisticsValidationIssue>();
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
            throw new StatStudentStatisticsImportException(issues);
        }

        return new StatStudentStatisticsValidatedSourceWorkbook(input, StatStudentStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<StatStudentStatisticsValidatedSourceWorkbook> IStage<StatStudentStatisticsSourceWorkbook, ErrorCollection<StatStudentStatisticsValidatedSourceWorkbook>>.Execute(StatStudentStatisticsSourceWorkbook input)
        => StatStudentStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private StatStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules")]
public sealed class StatStudentStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IStatStudentStatisticsPeriodKeyResolver periodKeyResolver,
    StatStudentStatisticsSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<StatStudentStatisticsValidatedSourceWorkbook, StatStudentStatisticsBusinessRulesResult>
{
    public StatStudentStatisticsBusinessRulesResult Execute(StatStudentStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<StatStudentStatisticsRow>();
        var issues = new List<StatStudentStatisticsValidationIssue>();

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = StatStudentStatisticsValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var semester = StatStudentStatisticsValueParser.ParseSemester(raw.Semester, raw.SourceRowNumber);
                var universityId = StatStudentStatisticsValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    continue;
                }

                var periodKey = periodKeyResolver.Resolve(year, semester, raw.SourceRowNumber);
                var departmentId = StatStudentStatisticsValueParser.NormalizeRequiredText(raw.DepartmentId, raw.SourceRowNumber, StatStudentStatisticsField.DepartmentId);
                var departmentName = StatStudentStatisticsValueParser.NormalizeRequiredText(raw.DepartmentName, raw.SourceRowNumber, StatStudentStatisticsField.DepartmentName);
                var dns = StatStudentStatisticsValueParser.NormalizeRequiredText(raw.Dns, raw.SourceRowNumber, StatStudentStatisticsField.Dns);
                var level = StatStudentStatisticsValueParser.NormalizeRequiredText(raw.Level, raw.SourceRowNumber, StatStudentStatisticsField.Level);
                var male = StatStudentStatisticsValueParser.ParseCount(raw.Male, raw.SourceRowNumber, StatStudentStatisticsField.Male);
                var female = StatStudentStatisticsValueParser.ParseCount(raw.Female, raw.SourceRowNumber, StatStudentStatisticsField.Female);
                var total = string.IsNullOrWhiteSpace(raw.Total)
                    ? (int?)null
                    : StatStudentStatisticsValueParser.ParseCount(raw.Total, raw.SourceRowNumber, StatStudentStatisticsField.Total);
                StatStudentStatisticsValueParser.EnsureTotalMatches(total, male, female, raw.SourceRowNumber);

                rows.Add(CreateRow(raw, year, semester, universityId, universityKey, periodKey, departmentId, departmentName, level, dns, "Male", male));
                rows.Add(CreateRow(raw, year, semester, universityId, universityKey, periodKey, departmentId, departmentName, level, dns, "Female", female));
            }
            catch (StatStudentStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new StatStudentStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new StatStudentStatisticsImportException(issues);
        }

        return new StatStudentStatisticsBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static StatStudentStatisticsRow CreateRow(
        StatStudentStatisticsRawRow raw,
        string year,
        string semester,
        string universityId,
        string universityKey,
        string periodKey,
        string departmentId,
        string departmentName,
        string level,
        string dns,
        string gender,
        int count)
        => new(
            raw.SourceRowNumber,
            year,
            semester,
            StatStudentStatisticsValueParser.DefaultDataSource,
            universityId,
            universityKey,
            periodKey,
            departmentId,
            departmentName,
            level,
            dns,
            StatStudentStatisticsValueParser.DefaultStudentStatus,
            StatStudentStatisticsValueParser.LegacyStoredGrade,
            gender,
            StatStudentStatisticsValueParser.DefaultCountyId,
            count,
            string.IsNullOrWhiteSpace(raw.Class) ? null : raw.Class.Trim());

    private static StatStudentStatisticsRawRow ReadRawRow(
        StatStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatStudentStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, StatStudentStatisticsField.Year),
            GetOptional(row, map, StatStudentStatisticsField.Semester),
            GetRequired(row, map, StatStudentStatisticsField.UniversityId),
            GetRequired(row, map, StatStudentStatisticsField.DepartmentId),
            GetRequired(row, map, StatStudentStatisticsField.DepartmentName),
            GetRequired(row, map, StatStudentStatisticsField.Dns),
            GetRequired(row, map, StatStudentStatisticsField.Level),
            GetOptional(row, map, StatStudentStatisticsField.Class),
            GetOptional(row, map, StatStudentStatisticsField.CountyName),
            GetOptional(row, map, StatStudentStatisticsField.Total),
            GetRequired(row, map, StatStudentStatisticsField.Male),
            GetRequired(row, map, StatStudentStatisticsField.Female));

    private static string GetRequired(
        StatStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatStudentStatisticsField, int> map,
        StatStudentStatisticsField field)
    {
        var value = map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new StatStudentStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string GetOptional(
        StatStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatStudentStatisticsField, int> map,
        StatStudentStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : string.Empty;

    ErrorCollection<StatStudentStatisticsBusinessRulesResult> IStage<StatStudentStatisticsValidatedSourceWorkbook, ErrorCollection<StatStudentStatisticsBusinessRulesResult>>.Execute(StatStudentStatisticsValidatedSourceWorkbook input)
        => StatStudentStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private StatStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class StatStudentStatisticsShapeTargetStage(StatStudentStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<StatStudentStatisticsBusinessRulesResult, StatStudentStatisticsBatch>
{
    public StatStudentStatisticsBatch Execute(StatStudentStatisticsBusinessRulesResult input)
        => new(input.Rows, input.UniversityResolutionMode);

    ErrorCollection<StatStudentStatisticsBatch> IStage<StatStudentStatisticsBusinessRulesResult, ErrorCollection<StatStudentStatisticsBatch>>.Execute(StatStudentStatisticsBusinessRulesResult input)
        => StatStudentStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private StatStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class StatStudentStatisticsPrepareWriteStage(StatStudentStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<StatStudentStatisticsBatch, StatStudentStatisticsWritePlan>
{
    private const string TableName = "STAT_STUDENT_STATISTICS";

    public StatStudentStatisticsWritePlan Execute(StatStudentStatisticsPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new StatStudentStatisticsWritePlanRow(
            RptSeq: index,
            TemporaryStatStudentKey: $"DRYRUN-STAT-STUDENT-{index + 1:000000}",
            StatStudentSerialKey: 1,
            RptMstKey: row.PeriodKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            Level: row.Level,
            Dns: row.Dns,
            Status: row.Status,
            Grade: row.Grade,
            Gender: row.Gender,
            CountyId: row.CountyId,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1,
            Class: row.Class)).ToArray();

        return new StatStudentStatisticsWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<StatStudentStatisticsWritePlan> IStage<StatStudentStatisticsBatch, ErrorCollection<StatStudentStatisticsWritePlan>>.Execute(StatStudentStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return StatStudentStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new StatStudentStatisticsPrepareWriteInput(input, pipelineContext.Request.Target == StatStudentStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private StatStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatStudentStatisticsCommitStage(
    IStatStudentStatisticsPersistence persistence,
    StatStudentStatisticsSeedPipelineContext? context = null)
    : ICommitStage<StatStudentStatisticsWritePlan, StatStudentStatisticsCommitResult>
{
    public StatStudentStatisticsCommitResult Execute(StatStudentStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<StatStudentStatisticsCommitResult> IStage<StatStudentStatisticsWritePlan, ErrorCollection<StatStudentStatisticsCommitResult>>.Execute(StatStudentStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return StatStudentStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new StatStudentStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private StatStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class StatStudentStatisticsProjectResultStage(StatStudentStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<StatStudentStatisticsCommitResult, StatStudentStatisticsImportOutcome>
{
    public StatStudentStatisticsImportOutcome Execute(StatStudentStatisticsProjectResultInput input)
        => Project(input);

    private static StatStudentStatisticsImportOutcome Project(StatStudentStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    StatStudentStatisticsImportOutcome IStage<StatStudentStatisticsCommitResult, StatStudentStatisticsImportOutcome>.Execute(StatStudentStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new StatStudentStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private StatStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record StatStudentStatisticsBusinessRulesResult(
    IReadOnlyList<StatStudentStatisticsRow> Rows,
    string UniversityResolutionMode);

public sealed record StatStudentStatisticsPrepareWriteInput(
    StatStudentStatisticsBatch Batch,
    bool DryRun);

public sealed record StatStudentStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StatStudentStatisticsStageTrace> StageTraces,
    StatStudentStatisticsCommitResult CommitResult);
