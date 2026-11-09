using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.ReportImport.Cli.School;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class TeacherTeachingRatioReadSourceStage(
    TeacherTeachingRatioWorksheetReader reader,
    TeacherTeachingRatioSeedPipelineContext? context = null)
    : IReadSourceStage<TeacherTeachingRatioImportRequest, TeacherTeachingRatioSourceWorkbook>
{
    public TeacherTeachingRatioSourceWorkbook Execute(TeacherTeachingRatioImportRequest input) => reader.Read(input);

    ErrorCollection<TeacherTeachingRatioSourceWorkbook> IStage<TeacherTeachingRatioImportRequest, ErrorCollection<TeacherTeachingRatioSourceWorkbook>>.Execute(TeacherTeachingRatioImportRequest input)
        => TeacherTeachingRatioSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.OriginalSourceRowCount ?? output.Rows.Count));

    private TeacherTeachingRatioSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class TeacherTeachingRatioValidateStage(TeacherTeachingRatioSeedPipelineContext? context = null)
    : IValidateStage<TeacherTeachingRatioSourceWorkbook, TeacherTeachingRatioValidatedSourceWorkbook>
{
    public TeacherTeachingRatioValidatedSourceWorkbook Execute(TeacherTeachingRatioSourceWorkbook input)
    {
        var issues = new List<TeacherTeachingRatioValidationIssue>();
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
            throw new SchoolImportException(issues);
        }

        return new TeacherTeachingRatioValidatedSourceWorkbook(input, TeacherTeachingRatioHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<TeacherTeachingRatioValidatedSourceWorkbook> IStage<TeacherTeachingRatioSourceWorkbook, ErrorCollection<TeacherTeachingRatioValidatedSourceWorkbook>>.Execute(TeacherTeachingRatioSourceWorkbook input)
        => TeacherTeachingRatioSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private TeacherTeachingRatioSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class TeacherTeachingRatioApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IPeriodKeyResolver periodKeyResolver,
    TeacherTeachingRatioSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<TeacherTeachingRatioValidatedSourceWorkbook, TeacherTeachingRatioBusinessRulesResult>
{
    public TeacherTeachingRatioBusinessRulesResult Execute(TeacherTeachingRatioValidatedSourceWorkbook input)
    {
        var rows = new List<TeacherTeachingRatioRow>();
        var issues = new List<TeacherTeachingRatioValidationIssue>();
        var diagnostics = new List<TeacherTeachingRatioDiagnostic>();
        var dataSource = TeacherTeachingRatioValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = TeacherTeachingRatioValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var semester = TeacherTeachingRatioValueParser.ParseSemester(raw.Semester, raw.SourceRowNumber);
                var universityId = TeacherTeachingRatioValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    diagnostics.Add(new("UniversityNotFoundSkipped", raw.SourceRowNumber, "UniversityId",
                        $"學校代碼 {universityId} 查無有效學校（ACTIVE 且非舊校），本列未匯入。"));
                    continue;
                }

                var periodKey = periodKeyResolver.Resolve(year, semester, raw.SourceRowNumber);

                rows.Add(new TeacherTeachingRatioRow(
                    raw.SourceRowNumber,
                    year,
                    semester,
                    dataSource,
                    universityId,
                    universityKey,
                    periodKey,
                    $"{year}-S20-{universityId}-{semester}",
                    TeacherTeachingRatioValueParser.ParseRatio(raw.FullTimeTeacherAllocationRatio, raw.SourceRowNumber, TeacherTeachingRatioField.FullTimeTeacherAllocationRatio),
                    TeacherTeachingRatioValueParser.ParseRatio(raw.PartTimeTeacherAllocationRatio, raw.SourceRowNumber, TeacherTeachingRatioField.PartTimeTeacherAllocationRatio),
                    TeacherTeachingRatioValueParser.ParseAllocation(raw.FullTimeTeacherRequiredCourses, raw.SourceRowNumber, TeacherTeachingRatioField.FullTimeTeacherRequiredCourses),
                    TeacherTeachingRatioValueParser.ParseAllocation(raw.FullTimeTeacherElectiveCourses, raw.SourceRowNumber, TeacherTeachingRatioField.FullTimeTeacherElectiveCourses),
                    TeacherTeachingRatioValueParser.ParseAllocation(raw.PartTimeTeacherRequiredCourses, raw.SourceRowNumber, TeacherTeachingRatioField.PartTimeTeacherRequiredCourses),
                    TeacherTeachingRatioValueParser.ParseAllocation(raw.PartTimeTeacherElectiveCourses, raw.SourceRowNumber, TeacherTeachingRatioField.PartTimeTeacherElectiveCourses)));
            }
            catch (SchoolImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new TeacherTeachingRatioValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new SchoolImportException(issues);
        }

        return new TeacherTeachingRatioBusinessRulesResult(rows, universityKeyResolver.Mode, diagnostics);
    }

    private static TeacherTeachingRatioRawRow ReadRawRow(
        TeacherTeachingRatioWorksheetRow row,
        IReadOnlyDictionary<TeacherTeachingRatioField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, TeacherTeachingRatioField.Year),
            GetRequired(row, map, TeacherTeachingRatioField.Semester),
            GetRequired(row, map, TeacherTeachingRatioField.UniversityId),
            GetOptional(row, map, TeacherTeachingRatioField.FullTimeTeacherRequiredCourses),
            GetOptional(row, map, TeacherTeachingRatioField.FullTimeTeacherElectiveCourses),
            GetOptional(row, map, TeacherTeachingRatioField.PartTimeTeacherRequiredCourses),
            GetOptional(row, map, TeacherTeachingRatioField.PartTimeTeacherElectiveCourses),
            GetOptional(row, map, TeacherTeachingRatioField.FullTimeTeacherAllocationRatio),
            GetOptional(row, map, TeacherTeachingRatioField.PartTimeTeacherAllocationRatio));

    private static string GetRequired(
        TeacherTeachingRatioWorksheetRow row,
        IReadOnlyDictionary<TeacherTeachingRatioField, int> map,
        TeacherTeachingRatioField field)
    {
        var value = map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new SchoolImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string GetOptional(
        TeacherTeachingRatioWorksheetRow row,
        IReadOnlyDictionary<TeacherTeachingRatioField, int> map,
        TeacherTeachingRatioField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : string.Empty;

    ErrorCollection<TeacherTeachingRatioBusinessRulesResult> IStage<TeacherTeachingRatioValidatedSourceWorkbook, ErrorCollection<TeacherTeachingRatioBusinessRulesResult>>.Execute(TeacherTeachingRatioValidatedSourceWorkbook input)
        => TeacherTeachingRatioSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private TeacherTeachingRatioSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class TeacherTeachingRatioShapeTargetStage(TeacherTeachingRatioSeedPipelineContext? context = null)
    : IShapeTargetStage<TeacherTeachingRatioBusinessRulesResult, TeacherTeachingRatioBatch>
{
    public TeacherTeachingRatioBatch Execute(TeacherTeachingRatioBusinessRulesResult input)
        => new(input.Rows, input.UniversityResolutionMode, input.Diagnostics);

    ErrorCollection<TeacherTeachingRatioBatch> IStage<TeacherTeachingRatioBusinessRulesResult, ErrorCollection<TeacherTeachingRatioBatch>>.Execute(TeacherTeachingRatioBusinessRulesResult input)
        => TeacherTeachingRatioSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private TeacherTeachingRatioSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class TeacherTeachingRatioPrepareWriteStage(TeacherTeachingRatioSeedPipelineContext? context = null)
    : IPrepareWriteStage<TeacherTeachingRatioBatch, TeacherTeachingRatioWritePlan>
{
    private const string PrimaryTableName = "SIRD_REGULAR_ADJUNCT_TEACHER_RATIO";
    private const string DetailTableName = "SIRD_REGULAR_COURSE_TEACHING_ALLOCATION";

    public TeacherTeachingRatioWritePlan Execute(TeacherTeachingRatioPrepareWriteInput input)
    {
        var ratioRows = input.Batch.Rows.Select((row, index) => new TeacherTeachingRatioWritePlanRatioRow(
            RptSeq: index,
            SerialNumber: 1,
            Id: row.Id,
            DataSource: row.DataSource,
            PeriodKey: row.PeriodKey,
            UniversityKey: row.UniversityKey,
            FullTimeTeacherTeachingRatio: row.FullTimeTeacherTeachingRatio,
            PartTimeTeacherTeachingRatio: row.PartTimeTeacherTeachingRatio,
            Active: "N",
            TransactionUser: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        var allocationRows = input.Batch.Rows
            .SelectMany(static row => new[]
            {
                (TeacherType: "Full", CourseType: "Required", Allocation: row.FullTimeTeacherRequiredCourses, Id: row.Id),
                (TeacherType: "Full", CourseType: "Elective", Allocation: row.FullTimeTeacherElectiveCourses, Id: row.Id),
                (TeacherType: "Part", CourseType: "Required", Allocation: row.PartTimeTeacherRequiredCourses, Id: row.Id),
                (TeacherType: "Part", CourseType: "Elective", Allocation: row.PartTimeTeacherElectiveCourses, Id: row.Id),
            })
            .Select((row, index) => new TeacherTeachingRatioWritePlanAllocationRow(
                RptSeq: index,
                SerialNumber: 1,
                TeacherCourseId: row.Id,
                TeacherType: row.TeacherType,
                CourseType: row.CourseType,
                Allocation: row.Allocation,
                Active: "N",
                TransactionUser: "Robot",
                TransactionUserSerialKey: 1))
            .ToArray();

        return new TeacherTeachingRatioWritePlan(
            PrimaryTableName,
            DetailTableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            ratioRows,
            allocationRows,
            input.Batch.Diagnostics);
    }

    ErrorCollection<TeacherTeachingRatioWritePlan> IStage<TeacherTeachingRatioBatch, ErrorCollection<TeacherTeachingRatioWritePlan>>.Execute(TeacherTeachingRatioBatch input)
    {
        var pipelineContext = RequiredContext();
        return TeacherTeachingRatioSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new TeacherTeachingRatioPrepareWriteInput(input, pipelineContext.Request.Target == TeacherTeachingRatioPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.RatioRows.Count + output.AllocationRows.Count);
    }

    private TeacherTeachingRatioSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class TeacherTeachingRatioCommitStage(
    ITeacherTeachingRatioPersistence persistence,
    TeacherTeachingRatioSeedPipelineContext? context = null)
    : ICommitStage<TeacherTeachingRatioWritePlan, TeacherTeachingRatioCommitResult>
{
    public TeacherTeachingRatioCommitResult Execute(TeacherTeachingRatioCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<TeacherTeachingRatioCommitResult> IStage<TeacherTeachingRatioWritePlan, ErrorCollection<TeacherTeachingRatioCommitResult>>.Execute(TeacherTeachingRatioWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return TeacherTeachingRatioSeedStageExecution.Execute(
            "Commit",
            Execute,
            new TeacherTeachingRatioCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.RatioRows.Count + source.WritePlan.AllocationRows.Count,
            static output => output.WritePlan.RatioRows.Count + output.WritePlan.AllocationRows.Count);
    }

    private TeacherTeachingRatioSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class TeacherTeachingRatioProjectResultStage(TeacherTeachingRatioSeedPipelineContext? context = null)
    : IProjectResultStage<TeacherTeachingRatioCommitResult, TeacherTeachingRatioImportOutcome>
{
    public TeacherTeachingRatioImportOutcome Execute(TeacherTeachingRatioProjectResultInput input)
        => Project(input);

    private static TeacherTeachingRatioImportOutcome Project(TeacherTeachingRatioProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.PrimaryTableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence,
            Diagnostics: input.CommitResult.WritePlan.Diagnostics ?? []);

    TeacherTeachingRatioImportOutcome IStage<TeacherTeachingRatioCommitResult, TeacherTeachingRatioImportOutcome>.Execute(TeacherTeachingRatioCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new TeacherTeachingRatioProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.RatioRows.Count + input.WritePlan.AllocationRows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private TeacherTeachingRatioSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record TeacherTeachingRatioBusinessRulesResult(
    IReadOnlyList<TeacherTeachingRatioRow> Rows,
    string UniversityResolutionMode,
    IReadOnlyList<TeacherTeachingRatioDiagnostic>? Diagnostics = null);

public sealed record TeacherTeachingRatioPrepareWriteInput(
    TeacherTeachingRatioBatch Batch,
    bool DryRun);

public sealed record TeacherTeachingRatioProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<TeacherTeachingRatioStageTrace> StageTraces,
    TeacherTeachingRatioCommitResult CommitResult);
