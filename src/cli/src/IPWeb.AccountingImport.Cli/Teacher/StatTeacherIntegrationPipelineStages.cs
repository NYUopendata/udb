using IPWeb.AccountingImport.Contracts.Teacher;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Cli.Accounting;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;

namespace IPWeb.AccountingImport.Cli.Teacher;

[Stage("Validate")]
public sealed class StatTeacherIntegrationValidateStage(AccountingSeedPipelineContext? context = null) : IValidateStage<StatTeacherIntegrationSource, StatTeacherIntegrationValidatedSource>
{
    private static readonly string[] Headers = ["學年度", "設立別", "學校類別", "學校代碼", "學校名稱", "科系代號", "系所名稱", "專兼任", "國籍代碼", "國籍", "編制內外", "年齡組", "學歷別", "教師類別", "聘書職級", "性別", "人數"];
    public StatTeacherIntegrationValidatedSource Execute(StatTeacherIntegrationSource input)
    {
        if (!input.Workbook.Headers.SequenceEqual(Headers))
            throw new AccountingImportException([new("InvalidNormalizedHeaders", "Expected the approved 17 normalized headers in order.", null, null)]);
        var rows = new List<StatTeacherIntegrationSourceRow>();
        foreach (var row in input.Workbook.Rows)
        {
            if (row.Cells.Count != Headers.Length)
                throw new AccountingImportException([new("InvalidRowWidth", "Expected 17 source cells.", row.RowNumber, null)]);
            var c = row.Cells.Select(s => s.Trim()).ToArray();
            rows.Add(new(row.RowNumber, c[0], c[1], c[2], c[3], c[4], c[5], c[6], c[7], c[8], c[9], c[10], c[11], c[12], c[13], c[14], c[15], c[16]));
        }
        return new(rows.AsReadOnly(), input.OriginalSourcePath, input.UniversityKeys, input.Periods);
    }
    ErrorCollection<StatTeacherIntegrationValidatedSource> IStage<StatTeacherIntegrationSource, ErrorCollection<StatTeacherIntegrationValidatedSource>>.Execute(StatTeacherIntegrationSource input)
        => AccountingSeedStageExecution.Execute("Validate", Execute, input, context ?? throw new InvalidOperationException("Seed context required."), s => s.Workbook.Rows.Count, s => s.Rows.Count);
}

[Stage("ShapeTarget")]
public sealed class StatTeacherIntegrationShapeTargetStage(AccountingSeedPipelineContext? context = null) : IShapeTargetStage<IReadOnlyList<StatTeacherIntegrationBusinessRow>, IReadOnlyList<StatTeacherIntegrationTargetRow>>
{
    public IReadOnlyList<StatTeacherIntegrationTargetRow> Execute(IReadOnlyList<StatTeacherIntegrationBusinessRow> input)
        => input.Select(r => new StatTeacherIntegrationTargetRow(r.PeriodKey, r.DataSource, r.UniversityKey, r.DepartmentId, r.DepartmentName, r.NationId, r.Appointment, r.Age, r.Employment, r.Education, r.TeacherType, r.Rank, r.Gender, r.Count)).ToArray();
    ErrorCollection<IReadOnlyList<StatTeacherIntegrationTargetRow>> IStage<IReadOnlyList<StatTeacherIntegrationBusinessRow>, ErrorCollection<IReadOnlyList<StatTeacherIntegrationTargetRow>>>.Execute(IReadOnlyList<StatTeacherIntegrationBusinessRow> input)
        => AccountingSeedStageExecution.Execute("ShapeTarget", Execute, input, context ?? throw new InvalidOperationException("Seed context required."), s => s.Count, s => s.Count);
}

[Stage("PrepareWrite")]
public sealed class StatTeacherIntegrationPrepareWriteStage(AccountingSeedPipelineContext? context = null) : IPrepareWriteStage<IReadOnlyList<StatTeacherIntegrationTargetRow>, StatTeacherIntegrationWritePlan>
{
    public StatTeacherIntegrationWritePlan Execute(IReadOnlyList<StatTeacherIntegrationTargetRow> input)
        => new("STAT_TEACHER_INTEGATION_STATISTICS", context?.Request.Target != ReportPersistenceTarget.Mssql,
            input.Select((r, i) => new StatTeacherIntegrationWriteRow(i, (i + 1).ToString("X12"), 1, r, "Y", "N", "Robot", 1)).ToArray());
    ErrorCollection<StatTeacherIntegrationWritePlan> IStage<IReadOnlyList<StatTeacherIntegrationTargetRow>, ErrorCollection<StatTeacherIntegrationWritePlan>>.Execute(IReadOnlyList<StatTeacherIntegrationTargetRow> input)
        => AccountingSeedStageExecution.Execute("PrepareWrite", Execute, input, context ?? throw new InvalidOperationException("Seed context required."), s => s.Count, s => s.Rows.Count);
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatTeacherIntegrationCommitStage(IStatTeacherIntegrationPersistence persistence, AccountingSeedPipelineContext context) : ICommitStage<StatTeacherIntegrationWritePlan, StatTeacherIntegrationCommitResult>
{
    public StatTeacherIntegrationCommitResult Execute(StatTeacherIntegrationWritePlan input) => new(input, persistence.Commit(input, context.Request));
    ErrorCollection<StatTeacherIntegrationCommitResult> IStage<StatTeacherIntegrationWritePlan, ErrorCollection<StatTeacherIntegrationCommitResult>>.Execute(StatTeacherIntegrationWritePlan input)
        => AccountingSeedStageExecution.Execute("Commit", Execute, input, context, s => s.Rows.Count, s => s.WritePlan.Rows.Count);
}

[Stage("ProjectResult")]
public sealed class StatTeacherIntegrationProjectResultStage(AccountingSeedPipelineContext context) : IProjectResultStage<StatTeacherIntegrationCommitResult, StatTeacherIntegrationImportOutcome>
{
    public StatTeacherIntegrationImportOutcome Execute(StatTeacherIntegrationCommitResult input)
        => Project(input);
    private StatTeacherIntegrationImportOutcome Project(StatTeacherIntegrationCommitResult input)
        => new(true, input.WritePlan.TableName, context.SourceRowCount, input.WritePlan.Rows.Count, context.SnapshotStageTraces(), [], input.Persistence);
    StatTeacherIntegrationImportOutcome IStage<StatTeacherIntegrationCommitResult, StatTeacherIntegrationImportOutcome>.Execute(StatTeacherIntegrationCommitResult input)
    {
        context.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, input.WritePlan.Rows.Count);
        return Project(input);
    }
}
