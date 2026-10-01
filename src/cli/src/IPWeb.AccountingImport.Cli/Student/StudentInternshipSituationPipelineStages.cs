using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StudentInternshipSituationReadSourceStage(
    StudentInternshipSituationWorksheetReader reader,
    StudentInternshipSituationSeedPipelineContext? context = null)
    : IReadSourceStage<StudentInternshipSituationImportRequest, StudentInternshipSituationSourceWorkbook>
{
    public StudentInternshipSituationSourceWorkbook Execute(StudentInternshipSituationImportRequest input) => reader.Read(input);

    ErrorCollection<StudentInternshipSituationSourceWorkbook> IStage<StudentInternshipSituationImportRequest, ErrorCollection<StudentInternshipSituationSourceWorkbook>>.Execute(StudentInternshipSituationImportRequest input)
        => StudentInternshipSituationSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private StudentInternshipSituationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class StudentInternshipSituationValidateStage(StudentInternshipSituationSeedPipelineContext? context = null)
    : IValidateStage<StudentInternshipSituationSourceWorkbook, StudentInternshipSituationValidatedSourceWorkbook>
{
    public StudentInternshipSituationValidatedSourceWorkbook Execute(StudentInternshipSituationSourceWorkbook input)
    {
        var issues = new List<StudentInternshipSituationValidationIssue>();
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
            throw new StudentInternshipSituationImportException(issues);
        }

        return new StudentInternshipSituationValidatedSourceWorkbook(
            input,
            StudentInternshipSituationHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<StudentInternshipSituationValidatedSourceWorkbook> IStage<StudentInternshipSituationSourceWorkbook, ErrorCollection<StudentInternshipSituationValidatedSourceWorkbook>>.Execute(StudentInternshipSituationSourceWorkbook input)
        => StudentInternshipSituationSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private StudentInternshipSituationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StudentInternshipSituationApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IEduSystemResolver eduSystemResolver,
    StudentInternshipSituationSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<StudentInternshipSituationValidatedSourceWorkbook, StudentInternshipSituationBusinessRulesResult>
{
    public StudentInternshipSituationBusinessRulesResult Execute(StudentInternshipSituationValidatedSourceWorkbook input)
    {
        var rows = new List<StudentInternshipSituationRow>();
        var issues = new List<StudentInternshipSituationValidationIssue>();
        var dataSource = StudentInternshipSituationValueParser.InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = StudentInternshipSituationValueParser.ParseYear(raw.Year, raw.SourceRowNumber);
                var universityId = StudentInternshipSituationValueParser.NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new StudentInternshipSituationImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, StudentInternshipSituationField.UniversityId.ToString()),
                    ]);
                }

                var departmentId = StudentInternshipSituationValueParser.NormalizeDepartmentId(raw.DepartmentId, raw.SourceRowNumber);
                var departmentName = StudentInternshipSituationValueParser.NormalizeDepartmentName(raw.DepartmentName, raw.SourceRowNumber);
                var educationSystemName = StudentInternshipSituationValueParser.NormalizeEducationSystemName(raw.EducationSystemName, raw.SourceRowNumber);
                var resolvedEduSystem = eduSystemResolver.Resolve(educationSystemName, raw.SourceRowNumber);
                var periodStats = StudentInternshipSituationValueParser.ParsePeriodStats(raw, raw.SourceRowNumber);
                var periodHours = StudentInternshipSituationValueParser.ParsePeriodHours(raw, raw.SourceRowNumber);
                var id = StudentInternshipSituationValueParser.CreateDeterministicId(
                    year,
                    universityId,
                    departmentId,
                    departmentName,
                    educationSystemName,
                    raw.SourceRowNumber);

                rows.Add(new StudentInternshipSituationRow(
                    raw.SourceRowNumber,
                    year,
                    dataSource,
                    universityId,
                    universityKey,
                    departmentId,
                    departmentName,
                    resolvedEduSystem.Key,
                    id,
                    periodStats,
                    periodHours));
            }
            catch (StudentInternshipSituationImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new StudentInternshipSituationValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new StudentInternshipSituationImportException(issues);
        }

        return new StudentInternshipSituationBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static StudentInternshipSituationRawRow ReadRawRow(
        StudentInternshipSituationWorksheetRow row,
        IReadOnlyDictionary<StudentInternshipSituationField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, StudentInternshipSituationField.Year),
            GetRequired(row, map, StudentInternshipSituationField.UniversityId),
            GetRequired(row, map, StudentInternshipSituationField.DepartmentId),
            GetRequired(row, map, StudentInternshipSituationField.DepartmentName),
            GetRequired(row, map, StudentInternshipSituationField.EducationSystemName),
            GetRequired(row, map, StudentInternshipSituationField.WinterMaleCount),
            GetRequired(row, map, StudentInternshipSituationField.WinterFemaleCount),
            GetRequired(row, map, StudentInternshipSituationField.WinterTotalHours),
            GetRequired(row, map, StudentInternshipSituationField.SummerMaleCount),
            GetRequired(row, map, StudentInternshipSituationField.SummerFemaleCount),
            GetRequired(row, map, StudentInternshipSituationField.SummerTotalHours),
            GetRequired(row, map, StudentInternshipSituationField.SemesterMaleCount),
            GetRequired(row, map, StudentInternshipSituationField.SemesterFemaleCount),
            GetRequired(row, map, StudentInternshipSituationField.SemesterTotalHours),
            GetRequired(row, map, StudentInternshipSituationField.InSemesterMaleCount),
            GetRequired(row, map, StudentInternshipSituationField.InSemesterFemaleCount),
            GetRequired(row, map, StudentInternshipSituationField.InSemesterTotalHours),
            GetRequired(row, map, StudentInternshipSituationField.YearMaleCount),
            GetRequired(row, map, StudentInternshipSituationField.YearFemaleCount),
            GetRequired(row, map, StudentInternshipSituationField.YearTotalHours));

    private static string GetRequired(
        StudentInternshipSituationWorksheetRow row,
        IReadOnlyDictionary<StudentInternshipSituationField, int> map,
        StudentInternshipSituationField field)
    {
        var value = map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new StudentInternshipSituationImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    ErrorCollection<StudentInternshipSituationBusinessRulesResult> IStage<StudentInternshipSituationValidatedSourceWorkbook, ErrorCollection<StudentInternshipSituationBusinessRulesResult>>.Execute(StudentInternshipSituationValidatedSourceWorkbook input)
        => StudentInternshipSituationSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private StudentInternshipSituationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class StudentInternshipSituationShapeTargetStage(StudentInternshipSituationSeedPipelineContext? context = null)
    : IShapeTargetStage<StudentInternshipSituationBusinessRulesResult, StudentInternshipSituationBatch>
{
    public StudentInternshipSituationBatch Execute(StudentInternshipSituationBusinessRulesResult input)
        => new(input.Rows, input.UniversityResolutionMode);

    ErrorCollection<StudentInternshipSituationBatch> IStage<StudentInternshipSituationBusinessRulesResult, ErrorCollection<StudentInternshipSituationBatch>>.Execute(StudentInternshipSituationBusinessRulesResult input)
        => StudentInternshipSituationSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private StudentInternshipSituationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class StudentInternshipSituationPrepareWriteStage(StudentInternshipSituationSeedPipelineContext? context = null)
    : IPrepareWriteStage<StudentInternshipSituationBatch, StudentInternshipSituationWritePlan>
{
    private const string PrimaryTableName = "SIRD_STUDENT_INTERNSHIP_SITUATION";
    private const string StatsTableName = "SIRD_STUDENT_INTERNSHIP_PERIOD_STATS";
    private const string HoursTableName = "SIRD_STUDENT_INTERNSHIP_PERIOD_HOURS";

    public StudentInternshipSituationWritePlan Execute(StudentInternshipSituationPrepareWriteInput input)
    {
        var situationRows = input.Batch.Rows.Select((row, index) => new StudentInternshipSituationWritePlanSituationRow(
            RptSeq: index,
            SerialNumber: 1,
            Id: row.Id,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            SchoolSystemId: row.SchoolSystemId,
            Active: "N",
            TransactionUser: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        var statRows = input.Batch.Rows
            .SelectMany(row => row.PeriodStats.Select(stat => (row.Id, stat)))
            .Select((item, index) => new StudentInternshipSituationWritePlanStatRow(
                RptSeq: index,
                SerialNumber: 1,
                SituationId: item.Id,
                Internship: item.stat.Internship,
                Gender: item.stat.Gender,
                Count: item.stat.Count,
                Active: "N",
                TransactionUser: "Robot",
                TransactionUserSerialKey: 1))
            .ToArray();

        var hourRows = input.Batch.Rows
            .SelectMany(row => row.PeriodHours.Select(hour => (row.Id, hour)))
            .Select((item, index) => new StudentInternshipSituationWritePlanHourRow(
                RptSeq: index,
                SerialNumber: 1,
                SituationId: item.Id,
                Internship: item.hour.Internship,
                TotalHour: item.hour.TotalHour,
                Active: "N",
                TransactionUser: "Robot",
                TransactionUserSerialKey: 1))
            .ToArray();

        return new StudentInternshipSituationWritePlan(
            PrimaryTableName,
            StatsTableName,
            HoursTableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            situationRows,
            statRows,
            hourRows);
    }

    ErrorCollection<StudentInternshipSituationWritePlan> IStage<StudentInternshipSituationBatch, ErrorCollection<StudentInternshipSituationWritePlan>>.Execute(StudentInternshipSituationBatch input)
    {
        var pipelineContext = RequiredContext();
        return StudentInternshipSituationSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new StudentInternshipSituationPrepareWriteInput(input, pipelineContext.Request.Target == StudentInternshipSituationPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.SituationRows.Count + output.StatRows.Count + output.HourRows.Count);
    }

    private StudentInternshipSituationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StudentInternshipSituationCommitStage(
    IStudentInternshipSituationPersistence persistence,
    StudentInternshipSituationSeedPipelineContext? context = null)
    : ICommitStage<StudentInternshipSituationWritePlan, StudentInternshipSituationCommitResult>
{
    public StudentInternshipSituationCommitResult Execute(StudentInternshipSituationCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<StudentInternshipSituationCommitResult> IStage<StudentInternshipSituationWritePlan, ErrorCollection<StudentInternshipSituationCommitResult>>.Execute(StudentInternshipSituationWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return StudentInternshipSituationSeedStageExecution.Execute(
            "Commit",
            Execute,
            new StudentInternshipSituationCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.SituationRows.Count + source.WritePlan.StatRows.Count + source.WritePlan.HourRows.Count,
            static output => output.WritePlan.SituationRows.Count + output.WritePlan.StatRows.Count + output.WritePlan.HourRows.Count);
    }

    private StudentInternshipSituationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class StudentInternshipSituationProjectResultStage(StudentInternshipSituationSeedPipelineContext? context = null)
    : IProjectResultStage<StudentInternshipSituationCommitResult, StudentInternshipSituationImportOutcome>
{
    public StudentInternshipSituationImportOutcome Execute(StudentInternshipSituationProjectResultInput input)
        => Project(input);

    private static StudentInternshipSituationImportOutcome Project(StudentInternshipSituationProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.PrimaryTableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    StudentInternshipSituationImportOutcome IStage<StudentInternshipSituationCommitResult, StudentInternshipSituationImportOutcome>.Execute(StudentInternshipSituationCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new StudentInternshipSituationProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess(
            "ProjectResult",
            input.WritePlan.SituationRows.Count + input.WritePlan.StatRows.Count + input.WritePlan.HourRows.Count,
            outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private StudentInternshipSituationSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record StudentInternshipSituationBusinessRulesResult(
    IReadOnlyList<StudentInternshipSituationRow> Rows,
    string UniversityResolutionMode);

public sealed record StudentInternshipSituationPrepareWriteInput(
    StudentInternshipSituationBatch Batch,
    bool DryRun);

public sealed record StudentInternshipSituationProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StudentInternshipSituationStageTrace> StageTraces,
    StudentInternshipSituationCommitResult CommitResult);
