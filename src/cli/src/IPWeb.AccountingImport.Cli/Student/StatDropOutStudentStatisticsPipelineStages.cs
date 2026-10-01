using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StatDropOutStudentStatisticsReadSourceStage(
    StatDropOutStudentStatisticsWorksheetReader reader,
    StatDropOutStudentStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<StatDropOutStudentStatisticsImportRequest, StatDropOutStudentStatisticsSourceWorkbook>
{
    public StatDropOutStudentStatisticsSourceWorkbook Execute(StatDropOutStudentStatisticsImportRequest input)
        => reader.Read(input);

    ErrorCollection<StatDropOutStudentStatisticsSourceWorkbook> IStage<StatDropOutStudentStatisticsImportRequest, ErrorCollection<StatDropOutStudentStatisticsSourceWorkbook>>.Execute(StatDropOutStudentStatisticsImportRequest input)
        => StatDropOutStudentStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private StatDropOutStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class StatDropOutStudentStatisticsValidateStage(
    StatDropOutStudentStatisticsSeedPipelineContext? context = null)
    : IValidateStage<StatDropOutStudentStatisticsSourceWorkbook, StatDropOutStudentStatisticsValidatedSourceWorkbook>
{
    public StatDropOutStudentStatisticsValidatedSourceWorkbook Execute(StatDropOutStudentStatisticsSourceWorkbook input)
    {
        var issues = new List<StatDropOutStudentStatisticsValidationIssue>();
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
            throw new StatDropOutStudentStatisticsImportException(issues);
        }

        return new StatDropOutStudentStatisticsValidatedSourceWorkbook(
            input,
            StatDropOutStudentStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<StatDropOutStudentStatisticsValidatedSourceWorkbook> IStage<StatDropOutStudentStatisticsSourceWorkbook, ErrorCollection<StatDropOutStudentStatisticsValidatedSourceWorkbook>>.Execute(StatDropOutStudentStatisticsSourceWorkbook input)
        => StatDropOutStudentStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private StatDropOutStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StatDropOutStudentStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IStatDropOutStudentStatisticsPeriodKeyResolver periodKeyResolver,
    StatDropOutStudentStatisticsSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<StatDropOutStudentStatisticsValidatedSourceWorkbook, StatDropOutStudentStatisticsBusinessRulesResult>
{
    private static readonly MeasureSpec[] PersistedMeasures =
    [
        new(StatDropOutStudentStatisticsField.StudentTotal, StatDropOutStudentStatisticsValueParser.NormalIdentityStatus, StatDropOutStudentStatisticsValueParser.DefaultDropoutStatus, StatDropOutStudentStatisticsValueParser.DefaultFactor),
        new(StatDropOutStudentStatisticsField.SelfExpectation, StatDropOutStudentStatisticsValueParser.DropOutIdentityStatus, StatDropOutStudentStatisticsValueParser.StudentInitiatedDropoutStatus, "L001"),
        new(StatDropOutStudentStatisticsField.SelfPregnant, StatDropOutStudentStatisticsValueParser.DropOutIdentityStatus, StatDropOutStudentStatisticsValueParser.StudentInitiatedDropoutStatus, "L002"),
        new(StatDropOutStudentStatisticsField.SelfParental, StatDropOutStudentStatisticsValueParser.DropOutIdentityStatus, StatDropOutStudentStatisticsValueParser.StudentInitiatedDropoutStatus, "L003"),
        new(StatDropOutStudentStatisticsField.SelfInjuries, StatDropOutStudentStatisticsValueParser.DropOutIdentityStatus, StatDropOutStudentStatisticsValueParser.StudentInitiatedDropoutStatus, "L004"),
        new(StatDropOutStudentStatisticsField.SelfEconomy, StatDropOutStudentStatisticsValueParser.DropOutIdentityStatus, StatDropOutStudentStatisticsValueParser.StudentInitiatedDropoutStatus, "L005"),
        new(StatDropOutStudentStatisticsField.SelfWork, StatDropOutStudentStatisticsValueParser.DropOutIdentityStatus, StatDropOutStudentStatisticsValueParser.StudentInitiatedDropoutStatus, "L006"),
        new(StatDropOutStudentStatisticsField.SelfOther, StatDropOutStudentStatisticsValueParser.DropOutIdentityStatus, StatDropOutStudentStatisticsValueParser.StudentInitiatedDropoutStatus, "L007"),
        new(StatDropOutStudentStatisticsField.OrderedStudies, StatDropOutStudentStatisticsValueParser.DropOutIdentityStatus, StatDropOutStudentStatisticsValueParser.UniversityOrderedDropoutStatus, "L008"),
        new(StatDropOutStudentStatisticsField.OrderedConduct, StatDropOutStudentStatisticsValueParser.DropOutIdentityStatus, StatDropOutStudentStatisticsValueParser.UniversityOrderedDropoutStatus, "L009"),
        new(StatDropOutStudentStatisticsField.OrderedOverdue, StatDropOutStudentStatisticsValueParser.DropOutIdentityStatus, StatDropOutStudentStatisticsValueParser.UniversityOrderedDropoutStatus, "L010"),
        new(StatDropOutStudentStatisticsField.OrderedResumed, StatDropOutStudentStatisticsValueParser.DropOutIdentityStatus, StatDropOutStudentStatisticsValueParser.UniversityOrderedDropoutStatus, "L011"),
        new(StatDropOutStudentStatisticsField.OrderedOther, StatDropOutStudentStatisticsValueParser.DropOutIdentityStatus, StatDropOutStudentStatisticsValueParser.UniversityOrderedDropoutStatus, "L012"),
    ];

    private static readonly StatDropOutStudentStatisticsField[] StudentInitiatedReasonFields =
    [
        StatDropOutStudentStatisticsField.SelfExpectation,
        StatDropOutStudentStatisticsField.SelfPregnant,
        StatDropOutStudentStatisticsField.SelfParental,
        StatDropOutStudentStatisticsField.SelfInjuries,
        StatDropOutStudentStatisticsField.SelfEconomy,
        StatDropOutStudentStatisticsField.SelfWork,
        StatDropOutStudentStatisticsField.SelfOther,
    ];

    private static readonly StatDropOutStudentStatisticsField[] UniversityOrderedReasonFields =
    [
        StatDropOutStudentStatisticsField.OrderedStudies,
        StatDropOutStudentStatisticsField.OrderedConduct,
        StatDropOutStudentStatisticsField.OrderedOverdue,
        StatDropOutStudentStatisticsField.OrderedResumed,
        StatDropOutStudentStatisticsField.OrderedOther,
    ];

    public StatDropOutStudentStatisticsBusinessRulesResult Execute(StatDropOutStudentStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<StatDropOutStudentStatisticsRow>();
        var issues = new List<StatDropOutStudentStatisticsValidationIssue>();

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = StatDropOutStudentStatisticsValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var semester = StatDropOutStudentStatisticsValueParser.ParseSemester(raw.Semester, raw.SourceRowNumber);
                var universityId = StatDropOutStudentStatisticsValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    continue;
                }

                var measureCounts = ParseMeasures(raw);
                StatDropOutStudentStatisticsValueParser.EnsureDropOutTotalMatches(
                    measureCounts[StatDropOutStudentStatisticsField.DropOutTotal],
                    measureCounts[StatDropOutStudentStatisticsField.StudentInitiatedSubtotal],
                    measureCounts[StatDropOutStudentStatisticsField.UniversityOrderedSubtotal],
                    raw.SourceRowNumber);
                StatDropOutStudentStatisticsValueParser.EnsureStudentInitiatedSubtotalMatches(
                    measureCounts[StatDropOutStudentStatisticsField.StudentInitiatedSubtotal],
                    StudentInitiatedReasonFields.Select(field => measureCounts[field]).ToArray(),
                    raw.SourceRowNumber);
                StatDropOutStudentStatisticsValueParser.EnsureUniversityOrderedSubtotalMatches(
                    measureCounts[StatDropOutStudentStatisticsField.UniversityOrderedSubtotal],
                    UniversityOrderedReasonFields.Select(field => measureCounts[field]).ToArray(),
                    raw.SourceRowNumber);

                var periodKey = periodKeyResolver.Resolve(year, semester, raw.SourceRowNumber);
                var departmentId = StatDropOutStudentStatisticsValueParser.NormalizeDepartmentId(raw.DepartmentId, raw.SourceRowNumber);
                var departmentName = StatDropOutStudentStatisticsValueParser.NormalizeDepartmentName(raw.DepartmentName, raw.SourceRowNumber);
                var dns = StatDropOutStudentStatisticsValueParser.NormalizeDns(raw.Dns, raw.SourceRowNumber);
                var level = StatDropOutStudentStatisticsValueParser.NormalizeLevel(raw.Level, raw.SourceRowNumber);
                var @class = StatDropOutStudentStatisticsValueParser.NormalizeClass(raw.Class, raw.SourceRowNumber);
                var gender = StatDropOutStudentStatisticsValueParser.ParseGender(raw.Gender, raw.SourceRowNumber);

                foreach (var measure in PersistedMeasures)
                {
                    rows.Add(new StatDropOutStudentStatisticsRow(
                        raw.SourceRowNumber,
                        year,
                        semester,
                        StatDropOutStudentStatisticsValueParser.DefaultDataSource,
                        universityId,
                        universityKey,
                        departmentId,
                        departmentName,
                        level,
                        dns,
                        gender,
                        @class,
                        periodKey,
                        measure.Factor,
                        measure.IdentityStatus,
                        measure.DropoutStatus,
                        measureCounts[measure.Field]));
                }
            }
            catch (StatDropOutStudentStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new StatDropOutStudentStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new StatDropOutStudentStatisticsImportException(issues);
        }

        return new StatDropOutStudentStatisticsBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static Dictionary<StatDropOutStudentStatisticsField, int> ParseMeasures(StatDropOutStudentStatisticsRawRow raw)
        => new()
        {
            [StatDropOutStudentStatisticsField.StudentTotal] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.StudentTotal, raw.SourceRowNumber, StatDropOutStudentStatisticsField.StudentTotal),
            [StatDropOutStudentStatisticsField.DropOutTotal] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.DropOutTotal, raw.SourceRowNumber, StatDropOutStudentStatisticsField.DropOutTotal),
            [StatDropOutStudentStatisticsField.StudentInitiatedSubtotal] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.StudentInitiatedSubtotal, raw.SourceRowNumber, StatDropOutStudentStatisticsField.StudentInitiatedSubtotal),
            [StatDropOutStudentStatisticsField.SelfExpectation] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.SelfExpectation, raw.SourceRowNumber, StatDropOutStudentStatisticsField.SelfExpectation),
            [StatDropOutStudentStatisticsField.SelfPregnant] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.SelfPregnant, raw.SourceRowNumber, StatDropOutStudentStatisticsField.SelfPregnant),
            [StatDropOutStudentStatisticsField.SelfParental] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.SelfParental, raw.SourceRowNumber, StatDropOutStudentStatisticsField.SelfParental),
            [StatDropOutStudentStatisticsField.SelfInjuries] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.SelfInjuries, raw.SourceRowNumber, StatDropOutStudentStatisticsField.SelfInjuries),
            [StatDropOutStudentStatisticsField.SelfEconomy] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.SelfEconomy, raw.SourceRowNumber, StatDropOutStudentStatisticsField.SelfEconomy),
            [StatDropOutStudentStatisticsField.SelfWork] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.SelfWork, raw.SourceRowNumber, StatDropOutStudentStatisticsField.SelfWork),
            [StatDropOutStudentStatisticsField.SelfOther] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.SelfOther, raw.SourceRowNumber, StatDropOutStudentStatisticsField.SelfOther),
            [StatDropOutStudentStatisticsField.UniversityOrderedSubtotal] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.UniversityOrderedSubtotal, raw.SourceRowNumber, StatDropOutStudentStatisticsField.UniversityOrderedSubtotal),
            [StatDropOutStudentStatisticsField.OrderedStudies] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.OrderedStudies, raw.SourceRowNumber, StatDropOutStudentStatisticsField.OrderedStudies),
            [StatDropOutStudentStatisticsField.OrderedConduct] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.OrderedConduct, raw.SourceRowNumber, StatDropOutStudentStatisticsField.OrderedConduct),
            [StatDropOutStudentStatisticsField.OrderedOverdue] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.OrderedOverdue, raw.SourceRowNumber, StatDropOutStudentStatisticsField.OrderedOverdue),
            [StatDropOutStudentStatisticsField.OrderedResumed] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.OrderedResumed, raw.SourceRowNumber, StatDropOutStudentStatisticsField.OrderedResumed),
            [StatDropOutStudentStatisticsField.OrderedOther] = StatDropOutStudentStatisticsValueParser.ParseCount(raw.OrderedOther, raw.SourceRowNumber, StatDropOutStudentStatisticsField.OrderedOther),
        };

    private static StatDropOutStudentStatisticsRawRow ReadRawRow(
        StatDropOutStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatDropOutStudentStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, StatDropOutStudentStatisticsField.Year),
            GetRequired(row, map, StatDropOutStudentStatisticsField.Semester),
            GetRequired(row, map, StatDropOutStudentStatisticsField.UniversityId),
            GetRequired(row, map, StatDropOutStudentStatisticsField.DepartmentId),
            GetRequired(row, map, StatDropOutStudentStatisticsField.DepartmentName),
            GetRequired(row, map, StatDropOutStudentStatisticsField.Dns),
            GetRequired(row, map, StatDropOutStudentStatisticsField.Level),
            GetOptional(row, map, StatDropOutStudentStatisticsField.Class),
            GetRequired(row, map, StatDropOutStudentStatisticsField.Gender),
            GetRequired(row, map, StatDropOutStudentStatisticsField.StudentTotal),
            GetRequired(row, map, StatDropOutStudentStatisticsField.DropOutTotal),
            GetRequired(row, map, StatDropOutStudentStatisticsField.StudentInitiatedSubtotal),
            GetRequired(row, map, StatDropOutStudentStatisticsField.SelfExpectation),
            GetRequired(row, map, StatDropOutStudentStatisticsField.SelfPregnant),
            GetRequired(row, map, StatDropOutStudentStatisticsField.SelfParental),
            GetRequired(row, map, StatDropOutStudentStatisticsField.SelfInjuries),
            GetRequired(row, map, StatDropOutStudentStatisticsField.SelfEconomy),
            GetRequired(row, map, StatDropOutStudentStatisticsField.SelfWork),
            GetRequired(row, map, StatDropOutStudentStatisticsField.SelfOther),
            GetRequired(row, map, StatDropOutStudentStatisticsField.UniversityOrderedSubtotal),
            GetRequired(row, map, StatDropOutStudentStatisticsField.OrderedStudies),
            GetRequired(row, map, StatDropOutStudentStatisticsField.OrderedConduct),
            GetRequired(row, map, StatDropOutStudentStatisticsField.OrderedOverdue),
            GetRequired(row, map, StatDropOutStudentStatisticsField.OrderedResumed),
            GetRequired(row, map, StatDropOutStudentStatisticsField.OrderedOther));

    private static string GetRequired(
        StatDropOutStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatDropOutStudentStatisticsField, int> map,
        StatDropOutStudentStatisticsField field)
    {
        var value = map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new StatDropOutStudentStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string? GetOptional(
        StatDropOutStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatDropOutStudentStatisticsField, int> map,
        StatDropOutStudentStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    ErrorCollection<StatDropOutStudentStatisticsBusinessRulesResult> IStage<StatDropOutStudentStatisticsValidatedSourceWorkbook, ErrorCollection<StatDropOutStudentStatisticsBusinessRulesResult>>.Execute(StatDropOutStudentStatisticsValidatedSourceWorkbook input)
        => StatDropOutStudentStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private StatDropOutStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");

    private sealed record MeasureSpec(
        StatDropOutStudentStatisticsField Field,
        string IdentityStatus,
        string DropoutStatus,
        string Factor);
}

[Stage("ShapeTarget")]
public sealed class StatDropOutStudentStatisticsShapeTargetStage(
    StatDropOutStudentStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<StatDropOutStudentStatisticsBusinessRulesResult, StatDropOutStudentStatisticsBatch>
{
    public StatDropOutStudentStatisticsBatch Execute(StatDropOutStudentStatisticsBusinessRulesResult input)
        => new(input.Rows, input.UniversityResolutionMode);

    ErrorCollection<StatDropOutStudentStatisticsBatch> IStage<StatDropOutStudentStatisticsBusinessRulesResult, ErrorCollection<StatDropOutStudentStatisticsBatch>>.Execute(StatDropOutStudentStatisticsBusinessRulesResult input)
        => StatDropOutStudentStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private StatDropOutStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class StatDropOutStudentStatisticsPrepareWriteStage(
    StatDropOutStudentStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<StatDropOutStudentStatisticsBatch, StatDropOutStudentStatisticsWritePlan>
{
    private const string DetailTableName = "STAT_DROP_OUT_STUDENT_STATISTICS";
    private const string UniversityTableName = "STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS";

    public StatDropOutStudentStatisticsWritePlan Execute(StatDropOutStudentStatisticsPrepareWriteInput input)
    {
        var detailRows = input.Batch.Rows.Select((row, index) => new StatDropOutStudentStatisticsWritePlanDetailRow(
            RptSeq: index,
            TemporaryDropOutKey: $"DRYRUN-STAT-DROPOUT-DETAIL-{index + 1:000000}",
            DropOutSerialKey: 1,
            RptMstKey: row.PeriodKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            Level: row.Level,
            Dns: row.Dns,
            Factor: row.Factor,
            Gender: row.Gender,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1,
            Class: row.Class,
            IdentityStatus: row.IdentityStatus,
            DropoutStatus: row.DropoutStatus)).ToArray();

        var universityRows = detailRows
            .GroupBy(static row => new
            {
                row.RptMstKey,
                row.DataSource,
                row.UniversityKey,
                row.Level,
                row.Dns,
                row.Factor,
                row.IdentityStatus,
                row.Gender,
                row.DropoutStatus,
            })
            .OrderBy(static group => group.Key.RptMstKey, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.DataSource, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.UniversityKey, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Level, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Dns, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Factor, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.IdentityStatus, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Gender, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.DropoutStatus, StringComparer.Ordinal)
            .Select((group, index) => new StatDropOutStudentStatisticsWritePlanUniversityRow(
                RptSeq: index,
                TemporaryDropOutKey: $"DRYRUN-STAT-DROPOUT-UNIVERSITY-{index + 1:000000}",
                DropOutSerialKey: 1,
                RptMstKey: group.Key.RptMstKey,
                DataSource: group.Key.DataSource,
                UniversityKey: group.Key.UniversityKey,
                Level: group.Key.Level,
                Dns: group.Key.Dns,
                Factor: group.Key.Factor,
                IdentityStatus: group.Key.IdentityStatus,
                Gender: group.Key.Gender,
                Count: group.Sum(static row => row.Count),
                HaveData: "Y",
                Active: "N",
                TransactionUserKey: "Robot",
                TransactionUserSerialKey: 1,
                DropoutStatus: group.Key.DropoutStatus))
            .ToArray();

        return new StatDropOutStudentStatisticsWritePlan(
            DetailTableName,
            UniversityTableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            detailRows,
            universityRows);
    }

    ErrorCollection<StatDropOutStudentStatisticsWritePlan> IStage<StatDropOutStudentStatisticsBatch, ErrorCollection<StatDropOutStudentStatisticsWritePlan>>.Execute(StatDropOutStudentStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return StatDropOutStudentStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new StatDropOutStudentStatisticsPrepareWriteInput(
                input,
                pipelineContext.Request.Target == StatDropOutStudentStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.DetailRows.Count + output.UniversityRows.Count);
    }

    private StatDropOutStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatDropOutStudentStatisticsCommitStage(
    IStatDropOutStudentStatisticsPersistence persistence,
    StatDropOutStudentStatisticsSeedPipelineContext? context = null)
    : ICommitStage<StatDropOutStudentStatisticsWritePlan, StatDropOutStudentStatisticsCommitResult>
{
    public StatDropOutStudentStatisticsCommitResult Execute(StatDropOutStudentStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<StatDropOutStudentStatisticsCommitResult> IStage<StatDropOutStudentStatisticsWritePlan, ErrorCollection<StatDropOutStudentStatisticsCommitResult>>.Execute(StatDropOutStudentStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return StatDropOutStudentStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new StatDropOutStudentStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.DetailRows.Count + source.WritePlan.UniversityRows.Count,
            static output => output.WritePlan.DetailRows.Count + output.WritePlan.UniversityRows.Count);
    }

    private StatDropOutStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class StatDropOutStudentStatisticsProjectResultStage(
    StatDropOutStudentStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<StatDropOutStudentStatisticsCommitResult, StatDropOutStudentStatisticsImportOutcome>
{
    public StatDropOutStudentStatisticsImportOutcome Execute(StatDropOutStudentStatisticsProjectResultInput input)
        => Project(input);

    private static StatDropOutStudentStatisticsImportOutcome Project(
        StatDropOutStudentStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.DetailTableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    StatDropOutStudentStatisticsImportOutcome IStage<StatDropOutStudentStatisticsCommitResult, StatDropOutStudentStatisticsImportOutcome>.Execute(StatDropOutStudentStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new StatDropOutStudentStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess(
            "ProjectResult",
            input.WritePlan.DetailRows.Count + input.WritePlan.UniversityRows.Count,
            outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private StatDropOutStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record StatDropOutStudentStatisticsBusinessRulesResult(
    IReadOnlyList<StatDropOutStudentStatisticsRow> Rows,
    string UniversityResolutionMode);

public sealed record StatDropOutStudentStatisticsPrepareWriteInput(
    StatDropOutStudentStatisticsBatch Batch,
    bool DryRun);

public sealed record StatDropOutStudentStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StatDropOutStudentStatisticsStageTrace> StageTraces,
    StatDropOutStudentStatisticsCommitResult CommitResult);
