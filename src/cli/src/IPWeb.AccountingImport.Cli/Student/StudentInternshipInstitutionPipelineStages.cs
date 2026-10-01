using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StudentInternshipInstitutionReadSourceStage(
    StudentInternshipInstitutionWorksheetReader reader,
    StudentInternshipInstitutionSeedPipelineContext? context = null)
    : IReadSourceStage<StudentInternshipInstitutionImportRequest, StudentInternshipInstitutionSourceWorkbook>
{
    public StudentInternshipInstitutionSourceWorkbook Execute(StudentInternshipInstitutionImportRequest input) => reader.Read(input);

    ErrorCollection<StudentInternshipInstitutionSourceWorkbook> IStage<StudentInternshipInstitutionImportRequest, ErrorCollection<StudentInternshipInstitutionSourceWorkbook>>.Execute(StudentInternshipInstitutionImportRequest input)
        => StudentInternshipInstitutionSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private StudentInternshipInstitutionSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class StudentInternshipInstitutionValidateStage(StudentInternshipInstitutionSeedPipelineContext? context = null)
    : IValidateStage<StudentInternshipInstitutionSourceWorkbook, StudentInternshipInstitutionValidatedSourceWorkbook>
{
    public StudentInternshipInstitutionValidatedSourceWorkbook Execute(StudentInternshipInstitutionSourceWorkbook input)
    {
        var issues = new List<StudentInternshipInstitutionValidationIssue>();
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
            throw new StudentInternshipInstitutionImportException(issues);
        }

        return new StudentInternshipInstitutionValidatedSourceWorkbook(
            input,
            StudentInternshipInstitutionHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<StudentInternshipInstitutionValidatedSourceWorkbook> IStage<StudentInternshipInstitutionSourceWorkbook, ErrorCollection<StudentInternshipInstitutionValidatedSourceWorkbook>>.Execute(StudentInternshipInstitutionSourceWorkbook input)
        => StudentInternshipInstitutionSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private StudentInternshipInstitutionSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StudentInternshipInstitutionApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IEduSystemResolver eduSystemResolver,
    StudentInternshipInstitutionSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<StudentInternshipInstitutionValidatedSourceWorkbook, StudentInternshipInstitutionBusinessRulesResult>
{
    public StudentInternshipInstitutionBusinessRulesResult Execute(StudentInternshipInstitutionValidatedSourceWorkbook input)
    {
        var rows = new List<StudentInternshipInstitutionRow>();
        var issues = new List<StudentInternshipInstitutionValidationIssue>();
        var dataSource = StudentInternshipInstitutionValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = StudentInternshipInstitutionValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var universityId = StudentInternshipInstitutionValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new StudentInternshipInstitutionImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, StudentInternshipInstitutionField.UniversityId.ToString()),
                    ]);
                }

                var departmentId = StudentInternshipInstitutionValueParser.NormalizeDepartmentId(raw.DepartmentId, raw.SourceRowNumber);
                var departmentName = StudentInternshipInstitutionValueParser.NormalizeDepartmentName(raw.DepartmentName, raw.SourceRowNumber);
                var educationSystemName = StudentInternshipInstitutionValueParser.NormalizeEducationSystemName(raw.EducationSystemName, raw.SourceRowNumber);
                var resolvedEduSystem = eduSystemResolver.Resolve(educationSystemName, raw.SourceRowNumber);
                var industry = StudentInternshipInstitutionValueParser.NormalizeIndustry(raw.Industry, raw.SourceRowNumber);
                var institutionCount = StudentInternshipInstitutionValueParser.ParseCount(raw.InstitutionCount, raw.SourceRowNumber, StudentInternshipInstitutionField.InstitutionCount);
                var equities = StudentInternshipInstitutionValueParser.ParseEquityCounts(raw, raw.SourceRowNumber);
                var id = StudentInternshipInstitutionValueParser.CreateDeterministicId(
                    year,
                    universityId,
                    departmentId,
                    departmentName,
                    educationSystemName,
                    industry,
                    raw.SourceRowNumber);

                rows.Add(new StudentInternshipInstitutionRow(
                    raw.SourceRowNumber,
                    year,
                    dataSource,
                    universityId,
                    universityKey,
                    departmentId,
                    departmentName,
                    resolvedEduSystem.Key,
                    industry,
                    institutionCount,
                    id,
                    equities));
            }
            catch (StudentInternshipInstitutionImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new StudentInternshipInstitutionValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new StudentInternshipInstitutionImportException(issues);
        }

        return new StudentInternshipInstitutionBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static StudentInternshipInstitutionRawRow ReadRawRow(
        StudentInternshipInstitutionWorksheetRow row,
        IReadOnlyDictionary<StudentInternshipInstitutionField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, StudentInternshipInstitutionField.Year),
            GetRequired(row, map, StudentInternshipInstitutionField.UniversityId),
            GetRequired(row, map, StudentInternshipInstitutionField.DepartmentId),
            GetRequired(row, map, StudentInternshipInstitutionField.DepartmentName),
            GetRequired(row, map, StudentInternshipInstitutionField.EducationSystemName),
            GetRequired(row, map, StudentInternshipInstitutionField.Industry),
            GetRequired(row, map, StudentInternshipInstitutionField.InstitutionCount),
            GetRequired(row, map, StudentInternshipInstitutionField.LaborInsurance),
            GetRequired(row, map, StudentInternshipInstitutionField.InternshipInsurance),
            GetRequired(row, map, StudentInternshipInstitutionField.BothInsurances),
            GetRequired(row, map, StudentInternshipInstitutionField.NoInsurance),
            GetRequired(row, map, StudentInternshipInstitutionField.Salary),
            GetRequired(row, map, StudentInternshipInstitutionField.Scholarship),
            GetRequired(row, map, StudentInternshipInstitutionField.Allowance),
            GetRequired(row, map, StudentInternshipInstitutionField.None));

    private static string GetRequired(
        StudentInternshipInstitutionWorksheetRow row,
        IReadOnlyDictionary<StudentInternshipInstitutionField, int> map,
        StudentInternshipInstitutionField field)
    {
        var value = map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new StudentInternshipInstitutionImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    ErrorCollection<StudentInternshipInstitutionBusinessRulesResult> IStage<StudentInternshipInstitutionValidatedSourceWorkbook, ErrorCollection<StudentInternshipInstitutionBusinessRulesResult>>.Execute(StudentInternshipInstitutionValidatedSourceWorkbook input)
        => StudentInternshipInstitutionSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private StudentInternshipInstitutionSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class StudentInternshipInstitutionShapeTargetStage(StudentInternshipInstitutionSeedPipelineContext? context = null)
    : IShapeTargetStage<StudentInternshipInstitutionBusinessRulesResult, StudentInternshipInstitutionBatch>
{
    public StudentInternshipInstitutionBatch Execute(StudentInternshipInstitutionBusinessRulesResult input)
        => new(input.Rows, input.UniversityResolutionMode);

    ErrorCollection<StudentInternshipInstitutionBatch> IStage<StudentInternshipInstitutionBusinessRulesResult, ErrorCollection<StudentInternshipInstitutionBatch>>.Execute(StudentInternshipInstitutionBusinessRulesResult input)
        => StudentInternshipInstitutionSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private StudentInternshipInstitutionSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class StudentInternshipInstitutionPrepareWriteStage(StudentInternshipInstitutionSeedPipelineContext? context = null)
    : IPrepareWriteStage<StudentInternshipInstitutionBatch, StudentInternshipInstitutionWritePlan>
{
    private const string PrimaryTableName = "SIRD_STUDENT_INTERNSHIP_INSTITUTION";
    private const string DetailTableName = "SIRD_STUDENT_INTERNSHIP_EQUITY";

    public StudentInternshipInstitutionWritePlan Execute(StudentInternshipInstitutionPrepareWriteInput input)
    {
        var institutionRows = input.Batch.Rows.Select((row, index) => new StudentInternshipInstitutionWritePlanInstitutionRow(
            RptSeq: index,
            SerialNumber: 1,
            Id: row.Id,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            SchoolSystemId: row.SchoolSystemId,
            Industry: row.Industry,
            Count: row.InstitutionCount,
            Active: "N",
            TransactionUser: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        var equityRows = input.Batch.Rows
            .SelectMany(row => row.Equities.Select(equity => (row.Id, equity)))
            .Select((item, index) => new StudentInternshipInstitutionWritePlanEquityRow(
                RptSeq: index,
                SerialNumber: 1,
                InternshipId: item.Id,
                Equity: item.equity.Equity,
                Item: item.equity.Item,
                Count: item.equity.Count,
                Active: "N",
                TransactionUser: "Robot",
                TransactionUserSerialKey: 1))
            .ToArray();

        return new StudentInternshipInstitutionWritePlan(
            PrimaryTableName,
            DetailTableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            institutionRows,
            equityRows);
    }

    ErrorCollection<StudentInternshipInstitutionWritePlan> IStage<StudentInternshipInstitutionBatch, ErrorCollection<StudentInternshipInstitutionWritePlan>>.Execute(StudentInternshipInstitutionBatch input)
    {
        var pipelineContext = RequiredContext();
        return StudentInternshipInstitutionSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new StudentInternshipInstitutionPrepareWriteInput(input, pipelineContext.Request.Target == StudentInternshipInstitutionPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.InstitutionRows.Count + output.EquityRows.Count);
    }

    private StudentInternshipInstitutionSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StudentInternshipInstitutionCommitStage(
    IStudentInternshipInstitutionPersistence persistence,
    StudentInternshipInstitutionSeedPipelineContext? context = null)
    : ICommitStage<StudentInternshipInstitutionWritePlan, StudentInternshipInstitutionCommitResult>
{
    public StudentInternshipInstitutionCommitResult Execute(StudentInternshipInstitutionCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<StudentInternshipInstitutionCommitResult> IStage<StudentInternshipInstitutionWritePlan, ErrorCollection<StudentInternshipInstitutionCommitResult>>.Execute(StudentInternshipInstitutionWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return StudentInternshipInstitutionSeedStageExecution.Execute(
            "Commit",
            Execute,
            new StudentInternshipInstitutionCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.InstitutionRows.Count + source.WritePlan.EquityRows.Count,
            static output => output.WritePlan.InstitutionRows.Count + output.WritePlan.EquityRows.Count);
    }

    private StudentInternshipInstitutionSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class StudentInternshipInstitutionProjectResultStage(StudentInternshipInstitutionSeedPipelineContext? context = null)
    : IProjectResultStage<StudentInternshipInstitutionCommitResult, StudentInternshipInstitutionImportOutcome>
{
    public StudentInternshipInstitutionImportOutcome Execute(StudentInternshipInstitutionProjectResultInput input)
        => Project(input);

    private static StudentInternshipInstitutionImportOutcome Project(StudentInternshipInstitutionProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.PrimaryTableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    StudentInternshipInstitutionImportOutcome IStage<StudentInternshipInstitutionCommitResult, StudentInternshipInstitutionImportOutcome>.Execute(StudentInternshipInstitutionCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new StudentInternshipInstitutionProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.InstitutionRows.Count + input.WritePlan.EquityRows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private StudentInternshipInstitutionSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record StudentInternshipInstitutionBusinessRulesResult(
    IReadOnlyList<StudentInternshipInstitutionRow> Rows,
    string UniversityResolutionMode);

public sealed record StudentInternshipInstitutionPrepareWriteInput(
    StudentInternshipInstitutionBatch Batch,
    bool DryRun);

public sealed record StudentInternshipInstitutionProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StudentInternshipInstitutionStageTrace> StageTraces,
    StudentInternshipInstitutionCommitResult CommitResult);
