using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantReadSourceStage(
    MoePartTimeStudentAssistantWorksheetReader reader,
    MoePartTimeStudentAssistantSeedPipelineContext? context = null)
    : IReadSourceStage<MoePartTimeStudentAssistantImportRequest, MoePartTimeStudentAssistantSourceWorkbook>
{
    public MoePartTimeStudentAssistantSourceWorkbook Execute(MoePartTimeStudentAssistantImportRequest input) => reader.Read(input);

    ErrorCollection<MoePartTimeStudentAssistantSourceWorkbook> IStage<MoePartTimeStudentAssistantImportRequest, ErrorCollection<MoePartTimeStudentAssistantSourceWorkbook>>.Execute(MoePartTimeStudentAssistantImportRequest input)
        => MoePartTimeStudentAssistantSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private MoePartTimeStudentAssistantSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class MoePartTimeStudentAssistantValidateStage(MoePartTimeStudentAssistantSeedPipelineContext? context = null)
    : IValidateStage<MoePartTimeStudentAssistantSourceWorkbook, MoePartTimeStudentAssistantValidatedSourceWorkbook>
{
    public MoePartTimeStudentAssistantValidatedSourceWorkbook Execute(MoePartTimeStudentAssistantSourceWorkbook input)
    {
        var issues = new List<MoePartTimeStudentAssistantValidationIssue>();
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
            throw new MoePartTimeStudentAssistantImportException(issues);
        }

        return new MoePartTimeStudentAssistantValidatedSourceWorkbook(
            input,
            MoePartTimeStudentAssistantHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<MoePartTimeStudentAssistantValidatedSourceWorkbook> IStage<MoePartTimeStudentAssistantSourceWorkbook, ErrorCollection<MoePartTimeStudentAssistantValidatedSourceWorkbook>>.Execute(MoePartTimeStudentAssistantSourceWorkbook input)
        => MoePartTimeStudentAssistantSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private MoePartTimeStudentAssistantSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    MoePartTimeStudentAssistantSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<MoePartTimeStudentAssistantValidatedSourceWorkbook, MoePartTimeStudentAssistantBusinessRulesResult>
{
    public MoePartTimeStudentAssistantBusinessRulesResult Execute(MoePartTimeStudentAssistantValidatedSourceWorkbook input)
    {
        var rows = new List<MoePartTimeStudentAssistantRow>();
        var issues = new List<MoePartTimeStudentAssistantValidationIssue>();
        var dataSource = MoePartTimeStudentAssistantValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = MoePartTimeStudentAssistantValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var universityId = MoePartTimeStudentAssistantValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new MoePartTimeStudentAssistantImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, MoePartTimeStudentAssistantField.UniversityId.ToString()),
                    ]);
                }

                var awardCount = MoePartTimeStudentAssistantValueParser.ParseCount(raw.AwardCount, raw.SourceRowNumber, MoePartTimeStudentAssistantField.AwardCount);
                var laborCount = MoePartTimeStudentAssistantValueParser.ParseCount(raw.LaborCount, raw.SourceRowNumber, MoePartTimeStudentAssistantField.LaborCount);

                rows.Add(new MoePartTimeStudentAssistantRow(
                    raw.SourceRowNumber,
                    year,
                    dataSource,
                    universityId,
                    universityKey,
                    MoePartTimeStudentAssistantValueParser.AwardAssistantType,
                    awardCount));
                rows.Add(new MoePartTimeStudentAssistantRow(
                    raw.SourceRowNumber,
                    year,
                    dataSource,
                    universityId,
                    universityKey,
                    MoePartTimeStudentAssistantValueParser.LaborAssistantType,
                    laborCount));
            }
            catch (MoePartTimeStudentAssistantImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new MoePartTimeStudentAssistantValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new MoePartTimeStudentAssistantImportException(issues);
        }

        return new MoePartTimeStudentAssistantBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static MoePartTimeStudentAssistantRawRow ReadRawRow(
        MoePartTimeStudentAssistantWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, MoePartTimeStudentAssistantField.Year),
            GetRequired(row, map, MoePartTimeStudentAssistantField.UniversityId),
            GetRequired(row, map, MoePartTimeStudentAssistantField.AwardCount),
            GetRequired(row, map, MoePartTimeStudentAssistantField.LaborCount));

    private static string GetRequired(
        MoePartTimeStudentAssistantWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantField, int> map,
        MoePartTimeStudentAssistantField field)
    {
        var value = map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new MoePartTimeStudentAssistantImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    ErrorCollection<MoePartTimeStudentAssistantBusinessRulesResult> IStage<MoePartTimeStudentAssistantValidatedSourceWorkbook, ErrorCollection<MoePartTimeStudentAssistantBusinessRulesResult>>.Execute(MoePartTimeStudentAssistantValidatedSourceWorkbook input)
        => MoePartTimeStudentAssistantSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private MoePartTimeStudentAssistantSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class MoePartTimeStudentAssistantShapeTargetStage(MoePartTimeStudentAssistantSeedPipelineContext? context = null)
    : IShapeTargetStage<MoePartTimeStudentAssistantBusinessRulesResult, MoePartTimeStudentAssistantBatch>
{
    public MoePartTimeStudentAssistantBatch Execute(MoePartTimeStudentAssistantBusinessRulesResult input)
        => new(input.Rows, input.UniversityResolutionMode);

    ErrorCollection<MoePartTimeStudentAssistantBatch> IStage<MoePartTimeStudentAssistantBusinessRulesResult, ErrorCollection<MoePartTimeStudentAssistantBatch>>.Execute(MoePartTimeStudentAssistantBusinessRulesResult input)
        => MoePartTimeStudentAssistantSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private MoePartTimeStudentAssistantSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class MoePartTimeStudentAssistantPrepareWriteStage(MoePartTimeStudentAssistantSeedPipelineContext? context = null)
    : IPrepareWriteStage<MoePartTimeStudentAssistantBatch, MoePartTimeStudentAssistantWritePlan>
{
    private const string TableName = "MOE_PART_TIME_STUDENT_ASSISTANT";

    public MoePartTimeStudentAssistantWritePlan Execute(MoePartTimeStudentAssistantPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new MoePartTimeStudentAssistantWritePlanRow(
            RptSeq: index,
            TemporaryStudentAssistantKey: $"DRYRUN-MOE-PART-TIME-STUDENT-ASSISTANT-{index + 1:000000}",
            StudentAssistantSerialKey: 1,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            AssistantType: row.AssistantType,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new MoePartTimeStudentAssistantWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<MoePartTimeStudentAssistantWritePlan> IStage<MoePartTimeStudentAssistantBatch, ErrorCollection<MoePartTimeStudentAssistantWritePlan>>.Execute(MoePartTimeStudentAssistantBatch input)
    {
        var pipelineContext = RequiredContext();
        return MoePartTimeStudentAssistantSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new MoePartTimeStudentAssistantPrepareWriteInput(input, pipelineContext.Request.Target == MoePartTimeStudentAssistantPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private MoePartTimeStudentAssistantSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantCommitStage(
    IMoePartTimeStudentAssistantPersistence persistence,
    MoePartTimeStudentAssistantSeedPipelineContext? context = null)
    : ICommitStage<MoePartTimeStudentAssistantWritePlan, MoePartTimeStudentAssistantCommitResult>
{
    public MoePartTimeStudentAssistantCommitResult Execute(MoePartTimeStudentAssistantCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<MoePartTimeStudentAssistantCommitResult> IStage<MoePartTimeStudentAssistantWritePlan, ErrorCollection<MoePartTimeStudentAssistantCommitResult>>.Execute(MoePartTimeStudentAssistantWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return MoePartTimeStudentAssistantSeedStageExecution.Execute(
            "Commit",
            Execute,
            new MoePartTimeStudentAssistantCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private MoePartTimeStudentAssistantSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class MoePartTimeStudentAssistantProjectResultStage(MoePartTimeStudentAssistantSeedPipelineContext? context = null)
    : IProjectResultStage<MoePartTimeStudentAssistantCommitResult, MoePartTimeStudentAssistantImportOutcome>
{
    public MoePartTimeStudentAssistantImportOutcome Execute(MoePartTimeStudentAssistantProjectResultInput input)
        => Project(input);

    private static MoePartTimeStudentAssistantImportOutcome Project(MoePartTimeStudentAssistantProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    MoePartTimeStudentAssistantImportOutcome IStage<MoePartTimeStudentAssistantCommitResult, MoePartTimeStudentAssistantImportOutcome>.Execute(MoePartTimeStudentAssistantCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new MoePartTimeStudentAssistantProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private MoePartTimeStudentAssistantSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record MoePartTimeStudentAssistantBusinessRulesResult(
    IReadOnlyList<MoePartTimeStudentAssistantRow> Rows,
    string UniversityResolutionMode);

public sealed record MoePartTimeStudentAssistantPrepareWriteInput(
    MoePartTimeStudentAssistantBatch Batch,
    bool DryRun);

public sealed record MoePartTimeStudentAssistantProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<MoePartTimeStudentAssistantStageTrace> StageTraces,
    MoePartTimeStudentAssistantCommitResult CommitResult);
