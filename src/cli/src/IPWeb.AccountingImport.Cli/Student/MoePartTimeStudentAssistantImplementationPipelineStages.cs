using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantImplementationReadSourceStage(
    MoePartTimeStudentAssistantImplementationWorksheetReader reader,
    MoePartTimeStudentAssistantImplementationSeedPipelineContext? context = null)
    : IReadSourceStage<MoePartTimeStudentAssistantImplementationImportRequest, MoePartTimeStudentAssistantImplementationSourceWorkbook>
{
    public MoePartTimeStudentAssistantImplementationSourceWorkbook Execute(MoePartTimeStudentAssistantImplementationImportRequest input) => reader.Read(input);

    ErrorCollection<MoePartTimeStudentAssistantImplementationSourceWorkbook> IStage<MoePartTimeStudentAssistantImplementationImportRequest, ErrorCollection<MoePartTimeStudentAssistantImplementationSourceWorkbook>>.Execute(MoePartTimeStudentAssistantImplementationImportRequest input)
        => MoePartTimeStudentAssistantImplementationSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private MoePartTimeStudentAssistantImplementationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class MoePartTimeStudentAssistantImplementationValidateStage(MoePartTimeStudentAssistantImplementationSeedPipelineContext? context = null)
    : IValidateStage<MoePartTimeStudentAssistantImplementationSourceWorkbook, MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook>
{
    public MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook Execute(MoePartTimeStudentAssistantImplementationSourceWorkbook input)
    {
        var issues = new List<MoePartTimeStudentAssistantImplementationValidationIssue>();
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
            throw new MoePartTimeStudentAssistantImplementationImportException(issues);
        }

        return new MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook(
            input,
            MoePartTimeStudentAssistantImplementationHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook> IStage<MoePartTimeStudentAssistantImplementationSourceWorkbook, ErrorCollection<MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook>>.Execute(MoePartTimeStudentAssistantImplementationSourceWorkbook input)
        => MoePartTimeStudentAssistantImplementationSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private MoePartTimeStudentAssistantImplementationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantImplementationApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    MoePartTimeStudentAssistantImplementationSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook, MoePartTimeStudentAssistantImplementationBusinessRulesResult>
{
    public MoePartTimeStudentAssistantImplementationBusinessRulesResult Execute(MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook input)
    {
        var rows = new List<MoePartTimeStudentAssistantImplementationRow>();
        var issues = new List<MoePartTimeStudentAssistantImplementationValidationIssue>();
        var dataSource = MoePartTimeStudentAssistantImplementationValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = MoePartTimeStudentAssistantImplementationValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var universityId = MoePartTimeStudentAssistantImplementationValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new MoePartTimeStudentAssistantImplementationImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, MoePartTimeStudentAssistantImplementationField.UniversityId.ToString()),
                    ]);
                }

                rows.AddRange(
                [
                    CreateRow(
                        raw,
                        year,
                        dataSource,
                        universityId,
                        universityKey,
                        MoePartTimeStudentAssistantImplementationValueParser.WorkStudyCategory,
                        MoePartTimeStudentAssistantImplementationValueParser.PureAssistanceType,
                        raw.WorkStudyPureAssistanceCount,
                        raw.WorkStudyPureAssistanceAmount,
                        raw.WorkStudyPureAssistanceHour,
                        MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceCount,
                        MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceAmount,
                        MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceHour),
                    CreateRow(
                        raw,
                        year,
                        dataSource,
                        universityId,
                        universityKey,
                        MoePartTimeStudentAssistantImplementationValueParser.WorkStudyCategory,
                        MoePartTimeStudentAssistantImplementationValueParser.LaborEmploymentType,
                        raw.WorkStudyLaborEmploymentCount,
                        raw.WorkStudyLaborEmploymentAmount,
                        raw.WorkStudyLaborEmploymentHour,
                        MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentCount,
                        MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentAmount,
                        MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentHour),
                    CreateRow(
                        raw,
                        year,
                        dataSource,
                        universityId,
                        universityKey,
                        MoePartTimeStudentAssistantImplementationValueParser.WorkStudyCategory,
                        MoePartTimeStudentAssistantImplementationValueParser.ServiceObligationType,
                        raw.WorkStudyServiceObligationCount,
                        raw.WorkStudyServiceObligationAmount,
                        raw.WorkStudyServiceObligationHour,
                        MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationCount,
                        MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationAmount,
                        MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationHour),
                    CreateRow(
                        raw,
                        year,
                        dataSource,
                        universityId,
                        universityKey,
                        MoePartTimeStudentAssistantImplementationValueParser.LivingCategory,
                        MoePartTimeStudentAssistantImplementationValueParser.PureAssistanceType,
                        raw.LivingPureAssistanceCount,
                        raw.LivingPureAssistanceAmount,
                        raw.LivingPureAssistanceHour,
                        MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceCount,
                        MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceAmount,
                        MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceHour),
                    CreateRow(
                        raw,
                        year,
                        dataSource,
                        universityId,
                        universityKey,
                        MoePartTimeStudentAssistantImplementationValueParser.LivingCategory,
                        MoePartTimeStudentAssistantImplementationValueParser.ServiceObligationType,
                        raw.LivingServiceObligationCount,
                        raw.LivingServiceObligationAmount,
                        raw.LivingServiceObligationHour,
                        MoePartTimeStudentAssistantImplementationField.LivingServiceObligationCount,
                        MoePartTimeStudentAssistantImplementationField.LivingServiceObligationAmount,
                        MoePartTimeStudentAssistantImplementationField.LivingServiceObligationHour),
                ]);
            }
            catch (MoePartTimeStudentAssistantImplementationImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new MoePartTimeStudentAssistantImplementationValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new MoePartTimeStudentAssistantImplementationImportException(issues);
        }

        return new MoePartTimeStudentAssistantImplementationBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static MoePartTimeStudentAssistantImplementationRow CreateRow(
        MoePartTimeStudentAssistantImplementationRawRow raw,
        int year,
        string dataSource,
        string universityId,
        string universityKey,
        string category,
        string type,
        string rawCount,
        string rawAmount,
        string rawHour,
        MoePartTimeStudentAssistantImplementationField countField,
        MoePartTimeStudentAssistantImplementationField amountField,
        MoePartTimeStudentAssistantImplementationField hourField)
        => new(
            raw.SourceRowNumber,
            year,
            dataSource,
            universityId,
            universityKey,
            category,
            type,
            MoePartTimeStudentAssistantImplementationValueParser.ParseCountOrZero(rawCount, raw.SourceRowNumber, countField),
            MoePartTimeStudentAssistantImplementationValueParser.ParseAmountOrZero(rawAmount, raw.SourceRowNumber, amountField),
            MoePartTimeStudentAssistantImplementationValueParser.ParseHourOrZero(rawHour, raw.SourceRowNumber, hourField));

    private static MoePartTimeStudentAssistantImplementationRawRow ReadRawRow(
        MoePartTimeStudentAssistantImplementationWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantImplementationField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, MoePartTimeStudentAssistantImplementationField.Year),
            GetRequired(row, map, MoePartTimeStudentAssistantImplementationField.UniversityId),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceCount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceAmount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyPureAssistanceHour),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentCount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentAmount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyLaborEmploymentHour),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationCount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationAmount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.WorkStudyServiceObligationHour),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceCount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceAmount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.LivingPureAssistanceHour),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.LivingServiceObligationCount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.LivingServiceObligationAmount),
            GetValue(row, map, MoePartTimeStudentAssistantImplementationField.LivingServiceObligationHour));

    private static string GetRequired(
        MoePartTimeStudentAssistantImplementationWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantImplementationField, int> map,
        MoePartTimeStudentAssistantImplementationField field)
    {
        var value = GetValue(row, map, field);
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new MoePartTimeStudentAssistantImplementationImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string GetValue(
        MoePartTimeStudentAssistantImplementationWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantImplementationField, int> map,
        MoePartTimeStudentAssistantImplementationField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index].Trim()
            : string.Empty;

    ErrorCollection<MoePartTimeStudentAssistantImplementationBusinessRulesResult> IStage<MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook, ErrorCollection<MoePartTimeStudentAssistantImplementationBusinessRulesResult>>.Execute(MoePartTimeStudentAssistantImplementationValidatedSourceWorkbook input)
        => MoePartTimeStudentAssistantImplementationSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private MoePartTimeStudentAssistantImplementationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class MoePartTimeStudentAssistantImplementationShapeTargetStage(MoePartTimeStudentAssistantImplementationSeedPipelineContext? context = null)
    : IShapeTargetStage<MoePartTimeStudentAssistantImplementationBusinessRulesResult, MoePartTimeStudentAssistantImplementationBatch>
{
    public MoePartTimeStudentAssistantImplementationBatch Execute(MoePartTimeStudentAssistantImplementationBusinessRulesResult input)
        => new(input.Rows, input.UniversityResolutionMode);

    ErrorCollection<MoePartTimeStudentAssistantImplementationBatch> IStage<MoePartTimeStudentAssistantImplementationBusinessRulesResult, ErrorCollection<MoePartTimeStudentAssistantImplementationBatch>>.Execute(MoePartTimeStudentAssistantImplementationBusinessRulesResult input)
        => MoePartTimeStudentAssistantImplementationSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private MoePartTimeStudentAssistantImplementationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class MoePartTimeStudentAssistantImplementationPrepareWriteStage(MoePartTimeStudentAssistantImplementationSeedPipelineContext? context = null)
    : IPrepareWriteStage<MoePartTimeStudentAssistantImplementationBatch, MoePartTimeStudentAssistantImplementationWritePlan>
{
    private const string TableName = "MOE_PART_TIME_STUDENT_ASSISTANT_IMPLEMENTATION";

    public MoePartTimeStudentAssistantImplementationWritePlan Execute(MoePartTimeStudentAssistantImplementationPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new MoePartTimeStudentAssistantImplementationWritePlanRow(
            RptSeq: index,
            TemporaryAssistantImplementationKey: $"DRYRUN-MOE-PART-TIME-STUDENT-ASSISTANT-IMPLEMENTATION-{index + 1:000000}",
            AssistantImplementationSerialKey: 1,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            Category: row.Category,
            Type: row.Type,
            Count: row.Count,
            NT: row.NT,
            Hour: row.Hour,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new MoePartTimeStudentAssistantImplementationWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            rows);
    }

    ErrorCollection<MoePartTimeStudentAssistantImplementationWritePlan> IStage<MoePartTimeStudentAssistantImplementationBatch, ErrorCollection<MoePartTimeStudentAssistantImplementationWritePlan>>.Execute(MoePartTimeStudentAssistantImplementationBatch input)
    {
        var pipelineContext = RequiredContext();
        return MoePartTimeStudentAssistantImplementationSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new MoePartTimeStudentAssistantImplementationPrepareWriteInput(input, pipelineContext.Request.Target == MoePartTimeStudentAssistantImplementationPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private MoePartTimeStudentAssistantImplementationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantImplementationCommitStage(
    IMoePartTimeStudentAssistantImplementationPersistence persistence,
    MoePartTimeStudentAssistantImplementationSeedPipelineContext? context = null)
    : ICommitStage<MoePartTimeStudentAssistantImplementationWritePlan, MoePartTimeStudentAssistantImplementationCommitResult>
{
    public MoePartTimeStudentAssistantImplementationCommitResult Execute(MoePartTimeStudentAssistantImplementationCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<MoePartTimeStudentAssistantImplementationCommitResult> IStage<MoePartTimeStudentAssistantImplementationWritePlan, ErrorCollection<MoePartTimeStudentAssistantImplementationCommitResult>>.Execute(MoePartTimeStudentAssistantImplementationWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return MoePartTimeStudentAssistantImplementationSeedStageExecution.Execute(
            "Commit",
            Execute,
            new MoePartTimeStudentAssistantImplementationCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private MoePartTimeStudentAssistantImplementationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class MoePartTimeStudentAssistantImplementationProjectResultStage(MoePartTimeStudentAssistantImplementationSeedPipelineContext? context = null)
    : IProjectResultStage<MoePartTimeStudentAssistantImplementationCommitResult, MoePartTimeStudentAssistantImplementationImportOutcome>
{
    public MoePartTimeStudentAssistantImplementationImportOutcome Execute(MoePartTimeStudentAssistantImplementationProjectResultInput input)
        => Project(input);

    private static MoePartTimeStudentAssistantImplementationImportOutcome Project(MoePartTimeStudentAssistantImplementationProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    MoePartTimeStudentAssistantImplementationImportOutcome IStage<MoePartTimeStudentAssistantImplementationCommitResult, MoePartTimeStudentAssistantImplementationImportOutcome>.Execute(MoePartTimeStudentAssistantImplementationCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new MoePartTimeStudentAssistantImplementationProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private MoePartTimeStudentAssistantImplementationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record MoePartTimeStudentAssistantImplementationBusinessRulesResult(
    IReadOnlyList<MoePartTimeStudentAssistantImplementationRow> Rows,
    string UniversityResolutionMode);

public sealed record MoePartTimeStudentAssistantImplementationPrepareWriteInput(
    MoePartTimeStudentAssistantImplementationBatch Batch,
    bool DryRun);

public sealed record MoePartTimeStudentAssistantImplementationProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<MoePartTimeStudentAssistantImplementationStageTrace> StageTraces,
    MoePartTimeStudentAssistantImplementationCommitResult CommitResult);
