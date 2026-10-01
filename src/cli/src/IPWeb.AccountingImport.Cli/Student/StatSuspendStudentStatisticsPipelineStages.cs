using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StatSuspendStudentStatisticsReadSourceStage(
    StatSuspendStudentStatisticsWorksheetReader reader,
    StatSuspendStudentStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<StatSuspendStudentStatisticsImportRequest, StatSuspendStudentStatisticsSourceWorkbook>
{
    public StatSuspendStudentStatisticsSourceWorkbook Execute(StatSuspendStudentStatisticsImportRequest input)
        => reader.Read(input);

    ErrorCollection<StatSuspendStudentStatisticsSourceWorkbook> IStage<StatSuspendStudentStatisticsImportRequest, ErrorCollection<StatSuspendStudentStatisticsSourceWorkbook>>.Execute(StatSuspendStudentStatisticsImportRequest input)
        => StatSuspendStudentStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private StatSuspendStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class StatSuspendStudentStatisticsValidateStage(
    StatSuspendStudentStatisticsSeedPipelineContext? context = null)
    : IValidateStage<StatSuspendStudentStatisticsSourceWorkbook, StatSuspendStudentStatisticsValidatedSourceWorkbook>
{
    public StatSuspendStudentStatisticsValidatedSourceWorkbook Execute(StatSuspendStudentStatisticsSourceWorkbook input)
    {
        var issues = new List<StatSuspendStudentStatisticsValidationIssue>();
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
            throw new StatSuspendStudentStatisticsImportException(issues);
        }

        return new StatSuspendStudentStatisticsValidatedSourceWorkbook(
            input,
            StatSuspendStudentStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<StatSuspendStudentStatisticsValidatedSourceWorkbook> IStage<StatSuspendStudentStatisticsSourceWorkbook, ErrorCollection<StatSuspendStudentStatisticsValidatedSourceWorkbook>>.Execute(StatSuspendStudentStatisticsSourceWorkbook input)
        => StatSuspendStudentStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private StatSuspendStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StatSuspendStudentStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IStatSuspendStudentStatisticsPeriodKeyResolver periodKeyResolver,
    StatSuspendStudentStatisticsSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<StatSuspendStudentStatisticsValidatedSourceWorkbook, StatSuspendStudentStatisticsBusinessRulesResult>
{
    private static readonly MeasureSpec[] PersistedMeasures =
    [
        new(StatSuspendStudentStatisticsField.StudentTotal, StatSuspendStudentStatisticsValueParser.NormalIdentityStatus, StatSuspendStudentStatisticsValueParser.DefaultSuspendStatus, StatSuspendStudentStatisticsValueParser.DefaultTerm, StatSuspendStudentStatisticsValueParser.DefaultFactor),
        new(StatSuspendStudentStatisticsField.SelfInjuries, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.StudentInitiatedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N001"),
        new(StatSuspendStudentStatisticsField.SelfEconomy, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.StudentInitiatedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N002"),
        new(StatSuspendStudentStatisticsField.SelfExpectation, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.StudentInitiatedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N003"),
        new(StatSuspendStudentStatisticsField.SelfStudies, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.StudentInitiatedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N004"),
        new(StatSuspendStudentStatisticsField.SelfWork, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.StudentInitiatedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N005"),
        new(StatSuspendStudentStatisticsField.SelfPregnant, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.StudentInitiatedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N006"),
        new(StatSuspendStudentStatisticsField.SelfParental, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.StudentInitiatedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N007"),
        new(StatSuspendStudentStatisticsField.SelfConscript, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.StudentInitiatedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N008"),
        new(StatSuspendStudentStatisticsField.SelfAbroad, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.StudentInitiatedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N009"),
        new(StatSuspendStudentStatisticsField.SelfDissertation, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.StudentInitiatedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N010"),
        new(StatSuspendStudentStatisticsField.SelfEnvironment, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.StudentInitiatedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N011"),
        new(StatSuspendStudentStatisticsField.SelfFamily, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.StudentInitiatedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N012"),
        new(StatSuspendStudentStatisticsField.SelfExam, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.StudentInitiatedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N013"),
        new(StatSuspendStudentStatisticsField.SelfOther, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.StudentInitiatedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N014"),
        new(StatSuspendStudentStatisticsField.OrderedViolate, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.UniversityOrderedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N015"),
        new(StatSuspendStudentStatisticsField.OrderedOther, StatSuspendStudentStatisticsValueParser.SuspendIdentityStatus, StatSuspendStudentStatisticsValueParser.UniversityOrderedSuspendStatus, StatSuspendStudentStatisticsValueParser.TotalTerm, "N014"),
    ];

    private static readonly StatSuspendStudentStatisticsField[] SuspendReasonFields =
    [
        StatSuspendStudentStatisticsField.SelfInjuries,
        StatSuspendStudentStatisticsField.SelfEconomy,
        StatSuspendStudentStatisticsField.SelfExpectation,
        StatSuspendStudentStatisticsField.SelfStudies,
        StatSuspendStudentStatisticsField.SelfWork,
        StatSuspendStudentStatisticsField.SelfPregnant,
        StatSuspendStudentStatisticsField.SelfParental,
        StatSuspendStudentStatisticsField.SelfConscript,
        StatSuspendStudentStatisticsField.SelfAbroad,
        StatSuspendStudentStatisticsField.SelfDissertation,
        StatSuspendStudentStatisticsField.SelfEnvironment,
        StatSuspendStudentStatisticsField.SelfFamily,
        StatSuspendStudentStatisticsField.SelfExam,
        StatSuspendStudentStatisticsField.SelfOther,
        StatSuspendStudentStatisticsField.OrderedViolate,
        StatSuspendStudentStatisticsField.OrderedOther,
    ];

    public StatSuspendStudentStatisticsBusinessRulesResult Execute(StatSuspendStudentStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<StatSuspendStudentStatisticsRow>();
        var issues = new List<StatSuspendStudentStatisticsValidationIssue>();

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = StatSuspendStudentStatisticsValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var semester = StatSuspendStudentStatisticsValueParser.ParseSemester(raw.Semester, raw.SourceRowNumber);
                var universityId = StatSuspendStudentStatisticsValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    continue;
                }

                var measureCounts = ParseMeasures(raw);
                StatSuspendStudentStatisticsValueParser.EnsureSuspendTotalMatches(
                    measureCounts[StatSuspendStudentStatisticsField.SuspendTotal],
                    SuspendReasonFields.Select(field => measureCounts[field]).ToArray(),
                    raw.SourceRowNumber);

                var periodKey = periodKeyResolver.Resolve(year, semester, raw.SourceRowNumber);
                var departmentId = StatSuspendStudentStatisticsValueParser.NormalizeDepartmentId(raw.DepartmentId, raw.SourceRowNumber);
                var departmentName = StatSuspendStudentStatisticsValueParser.NormalizeDepartmentName(raw.DepartmentName, raw.SourceRowNumber);
                var dns = StatSuspendStudentStatisticsValueParser.NormalizeDns(raw.Dns, raw.SourceRowNumber);
                var level = StatSuspendStudentStatisticsValueParser.NormalizeLevel(raw.Level, raw.SourceRowNumber);
                var gender = StatSuspendStudentStatisticsValueParser.ParseGender(raw.Gender, raw.SourceRowNumber);

                foreach (var measure in PersistedMeasures)
                {
                    rows.Add(new StatSuspendStudentStatisticsRow(
                        raw.SourceRowNumber,
                        year,
                        semester,
                        StatSuspendStudentStatisticsValueParser.DefaultDataSource,
                        universityId,
                        universityKey,
                        departmentId,
                        departmentName,
                        level,
                        dns,
                        gender,
                        null,
                        periodKey,
                        measure.Term,
                        measure.Factor,
                        measure.IdentityStatus,
                        measure.SuspendStatus,
                        measureCounts[measure.Field]));
                }
            }
            catch (StatSuspendStudentStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new StatSuspendStudentStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new StatSuspendStudentStatisticsImportException(issues);
        }

        return new StatSuspendStudentStatisticsBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static Dictionary<StatSuspendStudentStatisticsField, int> ParseMeasures(StatSuspendStudentStatisticsRawRow raw)
        => new()
        {
            [StatSuspendStudentStatisticsField.StudentTotal] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.StudentTotal, raw.SourceRowNumber, StatSuspendStudentStatisticsField.StudentTotal),
            [StatSuspendStudentStatisticsField.SuspendTotal] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.SuspendTotal, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SuspendTotal),
            [StatSuspendStudentStatisticsField.SelfInjuries] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.SelfInjuries, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfInjuries),
            [StatSuspendStudentStatisticsField.SelfEconomy] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.SelfEconomy, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfEconomy),
            [StatSuspendStudentStatisticsField.SelfExpectation] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.SelfExpectation, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfExpectation),
            [StatSuspendStudentStatisticsField.SelfStudies] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.SelfStudies, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfStudies),
            [StatSuspendStudentStatisticsField.SelfWork] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.SelfWork, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfWork),
            [StatSuspendStudentStatisticsField.SelfPregnant] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.SelfPregnant, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfPregnant),
            [StatSuspendStudentStatisticsField.SelfParental] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.SelfParental, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfParental),
            [StatSuspendStudentStatisticsField.SelfConscript] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.SelfConscript, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfConscript),
            [StatSuspendStudentStatisticsField.SelfAbroad] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.SelfAbroad, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfAbroad),
            [StatSuspendStudentStatisticsField.SelfDissertation] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.SelfDissertation, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfDissertation),
            [StatSuspendStudentStatisticsField.SelfEnvironment] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.SelfEnvironment, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfEnvironment),
            [StatSuspendStudentStatisticsField.SelfFamily] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.SelfFamily, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfFamily),
            [StatSuspendStudentStatisticsField.SelfExam] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.SelfExam, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfExam),
            [StatSuspendStudentStatisticsField.SelfOther] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.SelfOther, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfOther),
            [StatSuspendStudentStatisticsField.OrderedViolate] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.OrderedViolate, raw.SourceRowNumber, StatSuspendStudentStatisticsField.OrderedViolate),
            [StatSuspendStudentStatisticsField.OrderedOther] = StatSuspendStudentStatisticsValueParser.ParseCount(raw.OrderedOther, raw.SourceRowNumber, StatSuspendStudentStatisticsField.OrderedOther),
        };

    private static StatSuspendStudentStatisticsRawRow ReadRawRow(
        StatSuspendStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatSuspendStudentStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, StatSuspendStudentStatisticsField.Year),
            GetOptional(row, map, StatSuspendStudentStatisticsField.Semester),
            GetRequired(row, map, StatSuspendStudentStatisticsField.UniversityId),
            GetRequired(row, map, StatSuspendStudentStatisticsField.DepartmentId),
            GetRequired(row, map, StatSuspendStudentStatisticsField.DepartmentName),
            GetRequired(row, map, StatSuspendStudentStatisticsField.Dns),
            GetRequired(row, map, StatSuspendStudentStatisticsField.Level),
            GetRequired(row, map, StatSuspendStudentStatisticsField.Gender),
            GetRequired(row, map, StatSuspendStudentStatisticsField.StudentTotal),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SuspendTotal),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfInjuries),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfEconomy),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfExpectation),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfStudies),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfWork),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfPregnant),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfParental),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfConscript),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfAbroad),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfDissertation),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfEnvironment),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfFamily),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfExam),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfOther),
            GetRequired(row, map, StatSuspendStudentStatisticsField.OrderedViolate),
            GetRequired(row, map, StatSuspendStudentStatisticsField.OrderedOther));

    private static string GetRequired(
        StatSuspendStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatSuspendStudentStatisticsField, int> map,
        StatSuspendStudentStatisticsField field)
    {
        var value = map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new StatSuspendStudentStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string? GetOptional(
        StatSuspendStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatSuspendStudentStatisticsField, int> map,
        StatSuspendStudentStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    ErrorCollection<StatSuspendStudentStatisticsBusinessRulesResult> IStage<StatSuspendStudentStatisticsValidatedSourceWorkbook, ErrorCollection<StatSuspendStudentStatisticsBusinessRulesResult>>.Execute(StatSuspendStudentStatisticsValidatedSourceWorkbook input)
        => StatSuspendStudentStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private StatSuspendStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");

    private sealed record MeasureSpec(
        StatSuspendStudentStatisticsField Field,
        string IdentityStatus,
        string SuspendStatus,
        string Term,
        string Factor);
}

[Stage("ShapeTarget")]
public sealed class StatSuspendStudentStatisticsShapeTargetStage(
    StatSuspendStudentStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<StatSuspendStudentStatisticsBusinessRulesResult, StatSuspendStudentStatisticsBatch>
{
    public StatSuspendStudentStatisticsBatch Execute(StatSuspendStudentStatisticsBusinessRulesResult input)
        => new(input.Rows, input.UniversityResolutionMode);

    ErrorCollection<StatSuspendStudentStatisticsBatch> IStage<StatSuspendStudentStatisticsBusinessRulesResult, ErrorCollection<StatSuspendStudentStatisticsBatch>>.Execute(StatSuspendStudentStatisticsBusinessRulesResult input)
        => StatSuspendStudentStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private StatSuspendStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class StatSuspendStudentStatisticsPrepareWriteStage(
    StatSuspendStudentStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<StatSuspendStudentStatisticsBatch, StatSuspendStudentStatisticsWritePlan>
{
    private const string DetailTableName = "STAT_SUSPEND_STUDENT_STATISTICS";
    private const string UniversityTableName = "STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS";

    public StatSuspendStudentStatisticsWritePlan Execute(StatSuspendStudentStatisticsPrepareWriteInput input)
    {
        var detailRows = input.Batch.Rows.Select((row, index) => new StatSuspendStudentStatisticsWritePlanDetailRow(
            RptSeq: index,
            TemporarySuspendKey: $"DRYRUN-STAT-SUSPEND-DETAIL-{index + 1:000000}",
            SuspendSerialKey: 1,
            RptMstKey: row.PeriodKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            Level: row.Level,
            Dns: row.Dns,
            Term: row.Term,
            Factor: row.Factor,
            Gender: row.Gender,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1,
            Class: row.Class,
            IdentityStatus: row.IdentityStatus,
            SuspendStatus: row.SuspendStatus)).ToArray();

        var universityRows = detailRows
            .GroupBy(static row => new
            {
                row.RptMstKey,
                row.DataSource,
                row.UniversityKey,
                row.Level,
                row.Dns,
                row.Term,
                row.Factor,
                row.IdentityStatus,
                row.Gender,
                row.SuspendStatus,
            })
            .OrderBy(static group => group.Key.RptMstKey, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.DataSource, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.UniversityKey, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Level, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Dns, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Term, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Factor, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.IdentityStatus, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Gender, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.SuspendStatus, StringComparer.Ordinal)
            .Select((group, index) => new StatSuspendStudentStatisticsWritePlanUniversityRow(
                RptSeq: index,
                TemporarySuspendKey: $"DRYRUN-STAT-SUSPEND-UNIVERSITY-{index + 1:000000}",
                SuspendSerialKey: 1,
                RptMstKey: group.Key.RptMstKey,
                DataSource: group.Key.DataSource,
                UniversityKey: group.Key.UniversityKey,
                Level: group.Key.Level,
                Dns: group.Key.Dns,
                Term: group.Key.Term,
                Factor: group.Key.Factor,
                IdentityStatus: group.Key.IdentityStatus,
                Gender: group.Key.Gender,
                Count: group.Sum(static row => row.Count),
                HaveData: "Y",
                Active: "N",
                TransactionUserKey: "Robot",
                TransactionUserSerialKey: 1,
                SuspendStatus: group.Key.SuspendStatus))
            .ToArray();

        return new StatSuspendStudentStatisticsWritePlan(
            DetailTableName,
            UniversityTableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            detailRows,
            universityRows);
    }

    ErrorCollection<StatSuspendStudentStatisticsWritePlan> IStage<StatSuspendStudentStatisticsBatch, ErrorCollection<StatSuspendStudentStatisticsWritePlan>>.Execute(StatSuspendStudentStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return StatSuspendStudentStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new StatSuspendStudentStatisticsPrepareWriteInput(
                input,
                pipelineContext.Request.Target == StatSuspendStudentStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.DetailRows.Count + output.UniversityRows.Count);
    }

    private StatSuspendStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatSuspendStudentStatisticsCommitStage(
    IStatSuspendStudentStatisticsPersistence persistence,
    StatSuspendStudentStatisticsSeedPipelineContext? context = null)
    : ICommitStage<StatSuspendStudentStatisticsWritePlan, StatSuspendStudentStatisticsCommitResult>
{
    public StatSuspendStudentStatisticsCommitResult Execute(StatSuspendStudentStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<StatSuspendStudentStatisticsCommitResult> IStage<StatSuspendStudentStatisticsWritePlan, ErrorCollection<StatSuspendStudentStatisticsCommitResult>>.Execute(StatSuspendStudentStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return StatSuspendStudentStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new StatSuspendStudentStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.DetailRows.Count + source.WritePlan.UniversityRows.Count,
            static output => output.WritePlan.DetailRows.Count + output.WritePlan.UniversityRows.Count);
    }

    private StatSuspendStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class StatSuspendStudentStatisticsProjectResultStage(
    StatSuspendStudentStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<StatSuspendStudentStatisticsCommitResult, StatSuspendStudentStatisticsImportOutcome>
{
    public StatSuspendStudentStatisticsImportOutcome Execute(StatSuspendStudentStatisticsProjectResultInput input)
        => Project(input);

    private static StatSuspendStudentStatisticsImportOutcome Project(
        StatSuspendStudentStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.DetailTableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    StatSuspendStudentStatisticsImportOutcome IStage<StatSuspendStudentStatisticsCommitResult, StatSuspendStudentStatisticsImportOutcome>.Execute(StatSuspendStudentStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new StatSuspendStudentStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess(
            "ProjectResult",
            input.WritePlan.DetailRows.Count + input.WritePlan.UniversityRows.Count,
            outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private StatSuspendStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record StatSuspendStudentStatisticsBusinessRulesResult(
    IReadOnlyList<StatSuspendStudentStatisticsRow> Rows,
    string UniversityResolutionMode);

public sealed record StatSuspendStudentStatisticsPrepareWriteInput(
    StatSuspendStudentStatisticsBatch Batch,
    bool DryRun);

public sealed record StatSuspendStudentStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StatSuspendStudentStatisticsStageTrace> StageTraces,
    StatSuspendStudentStatisticsCommitResult CommitResult);
