using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Contracts.Evaluation;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.AccountingImport.Cli.Evaluation;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class InstitutionalEvaluationReadSourceStage(
    InstitutionalEvaluationWorksheetReader reader,
    InstitutionalEvaluationSeedPipelineContext? context = null)
    : IReadSourceStage<InstitutionalEvaluationImportRequest, InstitutionalEvaluationSourceWorkbook>
{
    public InstitutionalEvaluationSourceWorkbook Execute(InstitutionalEvaluationImportRequest input) => reader.Read(input);

    ErrorCollection<InstitutionalEvaluationSourceWorkbook> IStage<InstitutionalEvaluationImportRequest, ErrorCollection<InstitutionalEvaluationSourceWorkbook>>.Execute(InstitutionalEvaluationImportRequest input)
        => InstitutionalEvaluationSeedStageExecution.Execute(
            "ReadSource", Execute, input, RequiredContext(), static _ => 1, static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private InstitutionalEvaluationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class InstitutionalEvaluationValidateStage(InstitutionalEvaluationSeedPipelineContext? context = null)
    : IValidateStage<InstitutionalEvaluationSourceWorkbook, InstitutionalEvaluationValidatedSourceWorkbook>
{
    public InstitutionalEvaluationValidatedSourceWorkbook Execute(InstitutionalEvaluationSourceWorkbook input)
    {
        var issues = new List<InstitutionalEvaluationValidationIssue>();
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
            throw new InstitutionalEvaluationImportException(issues);
        }

        return new InstitutionalEvaluationValidatedSourceWorkbook(input, InstitutionalEvaluationHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<InstitutionalEvaluationValidatedSourceWorkbook> IStage<InstitutionalEvaluationSourceWorkbook, ErrorCollection<InstitutionalEvaluationValidatedSourceWorkbook>>.Execute(InstitutionalEvaluationSourceWorkbook input)
        => InstitutionalEvaluationSeedStageExecution.Execute(
            "Validate", Execute, input, RequiredContext(), static source => source.Rows.Count, static output => output.Source.Rows.Count);

    private InstitutionalEvaluationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules")]
public sealed class InstitutionalEvaluationApplyBusinessRulesStage(
    IInstitutionalEvaluationUniversityKeyResolver universityKeyResolver,
    InstitutionalEvaluationSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<InstitutionalEvaluationValidatedSourceWorkbook, InstitutionalEvaluationBusinessRulesResult>
{
    private static readonly HashSet<string> RequiredCategories = ["評鑑認可結果", "備註"];
    private static readonly HashSet<string> AllowedRecognitionResults = ["通過-效期六年", "通過-效期三年"];

    public InstitutionalEvaluationBusinessRulesResult Execute(InstitutionalEvaluationValidatedSourceWorkbook input)
    {
        var rows = new List<InstitutionalEvaluationRow>();
        var issues = new List<InstitutionalEvaluationValidationIssue>();
        foreach (var sourceRow in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(sourceRow, input.HeaderMap);
                var cycleSequence = InstitutionalEvaluationValueParser.ParseInteger(raw.CycleSequence, raw.SourceRowNumber, InstitutionalEvaluationField.CycleSequence);
                var cycleStart = InstitutionalEvaluationValueParser.ParseInteger(raw.CycleStart, raw.SourceRowNumber, InstitutionalEvaluationField.CycleStart);
                var cycleEnd = InstitutionalEvaluationValueParser.ParseInteger(raw.CycleEnd, raw.SourceRowNumber, InstitutionalEvaluationField.CycleEnd);
                InstitutionalEvaluationValueParser.RequireExpected(cycleSequence, 3, raw.SourceRowNumber, InstitutionalEvaluationField.CycleSequence);
                InstitutionalEvaluationValueParser.RequireExpected(cycleStart, 112, raw.SourceRowNumber, InstitutionalEvaluationField.CycleStart);
                InstitutionalEvaluationValueParser.RequireExpected(cycleEnd, 114, raw.SourceRowNumber, InstitutionalEvaluationField.CycleEnd);
                var universityId = InstitutionalEvaluationValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var category = InstitutionalEvaluationValueParser.Required(raw.Category, raw.SourceRowNumber, InstitutionalEvaluationField.Category);
                if (!RequiredCategories.Contains(category))
                {
                    throw new InstitutionalEvaluationImportException(
                    [
                        new InstitutionalEvaluationValidationIssue("InvalidCategory", $"Unsupported category '{category}'.", raw.SourceRowNumber, InstitutionalEvaluationField.Category.ToString()),
                    ]);
                }

                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new InstitutionalEvaluationImportException(
                    [
                        new InstitutionalEvaluationValidationIssue("UniversityKeyNotFound", $"University key was not found for '{universityId}'.", raw.SourceRowNumber, InstitutionalEvaluationField.UniversityId.ToString()),
                    ]);
                }

                var value = category == "評鑑認可結果"
                    ? InstitutionalEvaluationValueParser.Required(raw.Value, raw.SourceRowNumber, InstitutionalEvaluationField.Value)
                    : raw.Value.Trim();
                if (category == "評鑑認可結果" && !AllowedRecognitionResults.Contains(value))
                {
                    throw new InstitutionalEvaluationImportException(
                    [
                        new InstitutionalEvaluationValidationIssue("InvalidRecognitionResult", $"Unsupported recognition result '{value}'.", raw.SourceRowNumber, InstitutionalEvaluationField.Value.ToString()),
                    ]);
                }

                rows.Add(new InstitutionalEvaluationRow(
                    raw.SourceRowNumber, cycleSequence, cycleStart, cycleEnd, "HEDB", universityId, universityKey,
                    InstitutionalEvaluationValueParser.Required(raw.UniversityName, raw.SourceRowNumber, InstitutionalEvaluationField.UniversityName),
                    category,
                    value));
            }
            catch (InstitutionalEvaluationImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
        }

        if (issues.Count == 0)
        {
            ValidateBatch(rows, issues);
        }
        if (issues.Count > 0)
        {
            throw new InstitutionalEvaluationImportException(issues);
        }

        return new InstitutionalEvaluationBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static InstitutionalEvaluationRawRow ReadRawRow(
        InstitutionalEvaluationWorksheetRow row,
        IReadOnlyDictionary<InstitutionalEvaluationField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, InstitutionalEvaluationField.CycleSequence),
            GetRequired(row, map, InstitutionalEvaluationField.CycleStart),
            GetRequired(row, map, InstitutionalEvaluationField.CycleEnd),
            GetRequired(row, map, InstitutionalEvaluationField.UniversityId),
            GetRequired(row, map, InstitutionalEvaluationField.UniversityName),
            GetRequired(row, map, InstitutionalEvaluationField.Category),
            GetOptional(row, map, InstitutionalEvaluationField.Value));

    private static string GetRequired(InstitutionalEvaluationWorksheetRow row, IReadOnlyDictionary<InstitutionalEvaluationField, int> map, InstitutionalEvaluationField field)
        => InstitutionalEvaluationValueParser.Required(
            map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index] : null,
            row.RowNumber,
            field);

    private static string GetOptional(InstitutionalEvaluationWorksheetRow row, IReadOnlyDictionary<InstitutionalEvaluationField, int> map, InstitutionalEvaluationField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : string.Empty;

    private static void ValidateBatch(
        IReadOnlyList<InstitutionalEvaluationRow> rows,
        ICollection<InstitutionalEvaluationValidationIssue> issues)
    {
        if (rows.Count != 20)
        {
            issues.Add(new("UnexpectedRowCount", $"Expected 20 rows, but got {rows.Count}.", null, null));
        }

        var schools = rows.GroupBy(row => row.UniversityId).ToArray();
        if (schools.Length != 10)
        {
            issues.Add(new("UnexpectedUniversityCount", $"Expected 10 universities, but got {schools.Length}.", null, null));
        }

        foreach (var school in schools)
        {
            var categories = school.Select(row => row.Category).ToArray();
            if (school.Count() != 2 || !RequiredCategories.SetEquals(categories))
            {
                issues.Add(new("InvalidUniversityCategoryPair", "Each university must have exactly one 評鑑認可結果 and one 備註 row.", school.First().SourceRowNumber, InstitutionalEvaluationField.Category.ToString()));
            }
            if (school.Select(row => row.UniversityName).Distinct(StringComparer.Ordinal).Count() != 1)
            {
                issues.Add(new("InconsistentUniversityName", "Rows for the same university id must use the same university name.", school.First().SourceRowNumber, InstitutionalEvaluationField.UniversityName.ToString()));
            }
        }
    }

    ErrorCollection<InstitutionalEvaluationBusinessRulesResult> IStage<InstitutionalEvaluationValidatedSourceWorkbook, ErrorCollection<InstitutionalEvaluationBusinessRulesResult>>.Execute(InstitutionalEvaluationValidatedSourceWorkbook input)
        => InstitutionalEvaluationSeedStageExecution.Execute(
            "ApplyBusinessRules", Execute, input, RequiredContext(), static source => source.Source.Rows.Count, static output => output.Rows.Count);

    private InstitutionalEvaluationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class InstitutionalEvaluationShapeTargetStage(InstitutionalEvaluationSeedPipelineContext? context = null)
    : IShapeTargetStage<InstitutionalEvaluationBusinessRulesResult, InstitutionalEvaluationShapedBatch>
{
    public InstitutionalEvaluationShapedBatch Execute(InstitutionalEvaluationBusinessRulesResult input)
        => new(new InstitutionalEvaluationBatch(input.Rows), input.UniversityResolutionMode);

    ErrorCollection<InstitutionalEvaluationShapedBatch> IStage<InstitutionalEvaluationBusinessRulesResult, ErrorCollection<InstitutionalEvaluationShapedBatch>>.Execute(InstitutionalEvaluationBusinessRulesResult input)
        => InstitutionalEvaluationSeedStageExecution.Execute(
            "ShapeTarget", Execute, input, RequiredContext(), static source => source.Rows.Count, static output => output.Batch.Rows.Count);

    private InstitutionalEvaluationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class InstitutionalEvaluationPrepareWriteStage(InstitutionalEvaluationSeedPipelineContext? context = null)
    : IPrepareWriteStage<InstitutionalEvaluationShapedBatch, InstitutionalEvaluationWritePlan>
{
    public InstitutionalEvaluationWritePlan Execute(InstitutionalEvaluationPrepareWriteInput input)
        => new(
            "SIRD_INSTITUTIONAL_EVALUATION",
            input.DryRun,
            input.ShapedBatch.UniversityResolutionMode,
            input.ShapedBatch.Batch.Rows.Select((row, index) => new InstitutionalEvaluationWritePlanRow(
                index,
                $"DRYRUN-INSTITUTIONAL-EVALUATION-{index + 1:000000}",
                1,
                row.CycleSequence,
                row.CycleStart,
                row.CycleEnd,
                row.DataSource,
                row.UniversityKey,
                row.UniversityName,
                row.Category,
                row.Value,
                "Y",
                "N",
                "Robot",
                1)).ToArray());

    ErrorCollection<InstitutionalEvaluationWritePlan> IStage<InstitutionalEvaluationShapedBatch, ErrorCollection<InstitutionalEvaluationWritePlan>>.Execute(InstitutionalEvaluationShapedBatch input)
    {
        var pipelineContext = RequiredContext();
        return InstitutionalEvaluationSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new InstitutionalEvaluationPrepareWriteInput(input, pipelineContext.Request.Target == InstitutionalEvaluationPersistenceTarget.Json),
            pipelineContext,
            static source => source.ShapedBatch.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private InstitutionalEvaluationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class InstitutionalEvaluationCommitStage(
    IInstitutionalEvaluationPersistence persistence,
    InstitutionalEvaluationSeedPipelineContext? context = null)
    : ICommitStage<InstitutionalEvaluationWritePlan, InstitutionalEvaluationCommitResult>
{
    public InstitutionalEvaluationCommitResult Execute(InstitutionalEvaluationCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<InstitutionalEvaluationCommitResult> IStage<InstitutionalEvaluationWritePlan, ErrorCollection<InstitutionalEvaluationCommitResult>>.Execute(InstitutionalEvaluationWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return InstitutionalEvaluationSeedStageExecution.Execute(
            "Commit", Execute, new InstitutionalEvaluationCommitInput(input, pipelineContext.Request), pipelineContext,
            static source => source.WritePlan.Rows.Count, static output => output.WritePlan.Rows.Count);
    }

    private InstitutionalEvaluationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class InstitutionalEvaluationProjectResultStage(InstitutionalEvaluationSeedPipelineContext? context = null)
    : IProjectResultStage<InstitutionalEvaluationCommitResult, InstitutionalEvaluationImportOutcome>
{
    public InstitutionalEvaluationImportOutcome Execute(InstitutionalEvaluationProjectResultInput input)
        => Project(input);

    private static InstitutionalEvaluationImportOutcome Project(InstitutionalEvaluationProjectResultInput input)
        => new(true, input.CommitResult.WritePlan.TableName, input.SourceRowCount, input.CommitResult.Persistence.PreparedRowCount,
            input.StageTraces, [], input.CommitResult.Persistence);

    InstitutionalEvaluationImportOutcome IStage<InstitutionalEvaluationCommitResult, InstitutionalEvaluationImportOutcome>.Execute(InstitutionalEvaluationCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new InstitutionalEvaluationProjectResultInput(
            pipelineContext.SourceRowCount, pipelineContext.SnapshotStageTraces(), input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private InstitutionalEvaluationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record InstitutionalEvaluationBusinessRulesResult(IReadOnlyList<InstitutionalEvaluationRow> Rows, string UniversityResolutionMode);
public sealed record InstitutionalEvaluationShapedBatch(InstitutionalEvaluationBatch Batch, string UniversityResolutionMode);
public sealed record InstitutionalEvaluationPrepareWriteInput(InstitutionalEvaluationShapedBatch ShapedBatch, bool DryRun);
public sealed record InstitutionalEvaluationProjectResultInput(int SourceRowCount, IReadOnlyList<InstitutionalEvaluationStageTrace> StageTraces, InstitutionalEvaluationCommitResult CommitResult);
