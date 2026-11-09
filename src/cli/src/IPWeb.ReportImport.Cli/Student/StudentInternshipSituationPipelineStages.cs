using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using IP.Report.Domain.Shared;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StudentInternshipSituationReadSourceStage(
    StudentInternshipSituationWorksheetReader reader,
    StudentInternshipSituationSeedPipelineContext? context = null)
    : IReadSourceStage<StudentInternshipSituationImportRequest, StudentInternshipSituationSourceWorkbook>
{
    public StudentInternshipSituationSourceWorkbook Execute(StudentInternshipSituationImportRequest input)
    {
        var source = reader.Read(input);
        if (context is not null) context.Source = source;
        return source;
    }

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

        if (input.SourceShape == StudentInternshipSituationWorksheetReader.PeriodDetailsProfile)
        {
            if (!input.Headers.SequenceEqual(StudentInternshipSituationWorksheetReader.PeriodDetailsHeaders)
                || input.Rows.Any(row => row.Cells.Count != 10))
                throw new StudentInternshipSituationImportException([new("InvalidStandardHeaders", "Period detail input requires exactly ten standard columns.", null, null)]);
            return new(input, new Dictionary<StudentInternshipSituationField, int>());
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
public sealed partial class StudentInternshipSituationApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IEduSystemResolver eduSystemResolver,
    StudentInternshipSituationSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<StudentInternshipSituationValidatedSourceWorkbook, StudentInternshipSituationBusinessRulesResult>
{
    public StudentInternshipSituationBusinessRulesResult Execute(StudentInternshipSituationValidatedSourceWorkbook input)
    {
        if (input.Source.SourceShape == StudentInternshipSituationWorksheetReader.PeriodDetailsProfile)
            return ApplyPeriodDetails(input.Source);
        var rows = new List<StudentInternshipSituationRuledRow>();
        var issues = new List<StudentInternshipSituationValidationIssue>();
        var dataSource = InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = ParseYear(raw.Year, raw.SourceRowNumber);
                var universityId = NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new StudentInternshipSituationImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, StudentInternshipSituationField.UniversityId.ToString()),
                    ]);
                }

                var departmentId = NormalizeDepartmentId(raw.DepartmentId, raw.SourceRowNumber);
                var departmentName = NormalizeDepartmentName(raw.DepartmentName, raw.SourceRowNumber);
                var educationSystemName = NormalizeEducationSystemName(raw.EducationSystemName, raw.SourceRowNumber);
                var resolvedEduSystem = eduSystemResolver.Resolve(educationSystemName, raw.SourceRowNumber);
                var winterMaleCount = ParseCount(raw.WinterMaleCount, raw.SourceRowNumber, StudentInternshipSituationField.WinterMaleCount);
                var winterFemaleCount = ParseCount(raw.WinterFemaleCount, raw.SourceRowNumber, StudentInternshipSituationField.WinterFemaleCount);
                var summerMaleCount = ParseCount(raw.SummerMaleCount, raw.SourceRowNumber, StudentInternshipSituationField.SummerMaleCount);
                var summerFemaleCount = ParseCount(raw.SummerFemaleCount, raw.SourceRowNumber, StudentInternshipSituationField.SummerFemaleCount);
                var semesterMaleCount = ParseCount(raw.SemesterMaleCount, raw.SourceRowNumber, StudentInternshipSituationField.SemesterMaleCount);
                var semesterFemaleCount = ParseCount(raw.SemesterFemaleCount, raw.SourceRowNumber, StudentInternshipSituationField.SemesterFemaleCount);
                var inSemesterMaleCount = ParseCount(raw.InSemesterMaleCount, raw.SourceRowNumber, StudentInternshipSituationField.InSemesterMaleCount);
                var inSemesterFemaleCount = ParseCount(raw.InSemesterFemaleCount, raw.SourceRowNumber, StudentInternshipSituationField.InSemesterFemaleCount);
                var yearMaleCount = ParseCount(raw.YearMaleCount, raw.SourceRowNumber, StudentInternshipSituationField.YearMaleCount);
                var yearFemaleCount = ParseCount(raw.YearFemaleCount, raw.SourceRowNumber, StudentInternshipSituationField.YearFemaleCount);
                var winterTotalHours = ParseTotalHour(raw.WinterTotalHours, raw.SourceRowNumber, StudentInternshipSituationField.WinterTotalHours);
                var summerTotalHours = ParseTotalHour(raw.SummerTotalHours, raw.SourceRowNumber, StudentInternshipSituationField.SummerTotalHours);
                var semesterTotalHours = ParseTotalHour(raw.SemesterTotalHours, raw.SourceRowNumber, StudentInternshipSituationField.SemesterTotalHours);
                var inSemesterTotalHours = ParseTotalHour(raw.InSemesterTotalHours, raw.SourceRowNumber, StudentInternshipSituationField.InSemesterTotalHours);
                var yearTotalHours = ParseTotalHour(raw.YearTotalHours, raw.SourceRowNumber, StudentInternshipSituationField.YearTotalHours);
                var id = CreateDeterministicId(
                    year,
                    universityId,
                    departmentId,
                    departmentName,
                    educationSystemName,
                    raw.SourceRowNumber);

                rows.Add(new StudentInternshipSituationRuledRow(
                    raw.SourceRowNumber,
                    year,
                    dataSource,
                    universityId,
                    universityKey,
                    departmentId,
                    departmentName,
                    resolvedEduSystem.Key,
                    id,
                    winterMaleCount,
                    winterFemaleCount,
                    summerMaleCount,
                    summerFemaleCount,
                    semesterMaleCount,
                    semesterFemaleCount,
                    inSemesterMaleCount,
                    inSemesterFemaleCount,
                    yearMaleCount,
                    yearFemaleCount,
                    winterTotalHours,
                    summerTotalHours,
                    semesterTotalHours,
                    inSemesterTotalHours,
                    yearTotalHours));
            }
            catch (StudentInternshipSituationImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (StudentInternshipInstitutionImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new StudentInternshipSituationValidationIssue(
                    issue.Code, issue.Message, issue.SourceRowNumber, issue.Field)));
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


    private static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new StudentInternshipSituationImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, StudentInternshipSituationField.Year.ToString()),
        ]);
    }

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StudentInternshipSituationImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, StudentInternshipSituationField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static string NormalizeDepartmentId(string rawValue, int rowNumber)
        => NormalizeRequired(rawValue, rowNumber, StudentInternshipSituationField.DepartmentId, "Department id is required.");

    private static string NormalizeDepartmentName(string rawValue, int rowNumber)
        => NormalizeRequired(rawValue, rowNumber, StudentInternshipSituationField.DepartmentName, "Department name is required.");

    private static string NormalizeEducationSystemName(string rawValue, int rowNumber)
        => NormalizeRequired(rawValue, rowNumber, StudentInternshipSituationField.EducationSystemName, "Education system name is required.");

    private static int ParseCount(string rawValue, int rowNumber, StudentInternshipSituationField field)
    {
        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new StudentInternshipSituationImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static decimal ParseTotalHour(string rawValue, int rowNumber, StudentInternshipSituationField field)
    {
        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            var rounded = Math.Round(value, 2, MidpointRounding.AwayFromZero);
            if (rounded <= 99999999.99m) return rounded;
        }

        throw new StudentInternshipSituationImportException(
        [
            new("InvalidTotalHour", $"Invalid total hour '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static string CreateDeterministicId(
        string year,
        string universityId,
        string departmentId,
        string departmentName,
        string educationSystemName,
        int rowNumber)
    {
        var identifier = $"{year}-S20-{universityId}-{departmentId}-{StableToken(departmentName)}-{StableToken(educationSystemName)}";
        if (identifier.Length <= 50)
        {
            return identifier;
        }

        throw new StudentInternshipSituationImportException(
        [
            new("IdentifierTooLong", $"Deterministic identifier exceeds 50 characters: '{identifier}'.", rowNumber, null),
        ]);
    }

    private static string InferDataSource(string filePath)
    {
        var value = filePath;
        if (HigherEducationPattern().IsMatch(value))
        {
            return "HEDB";
        }

        if (TechnicalCollegePattern().IsMatch(value))
        {
            return "TVEDB";
        }

        if (EducationMinistryPattern().IsMatch(value))
        {
            return "MOE";
        }

        if (StatisticsDepartmentPattern().IsMatch(value))
        {
            return "STAT";
        }

        if (AccountingDepartmentPattern().IsMatch(value))
        {
            return "ACCOUNTING";
        }

        throw new StudentInternshipSituationImportException(
        [
            new("InvalidDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

    private static string NormalizeRequired(
        string rawValue,
        int rowNumber,
        StudentInternshipSituationField field,
        string message)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new StudentInternshipSituationImportException(
        [
            new("MissingCellValue", message, rowNumber, field.ToString()),
        ]);
    }

    private static string StableToken(string rawValue)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawValue.Trim()));
        return Convert.ToHexString(bytes)[..12];
    }

    [GeneratedRegex("教.*育.*部")]
    private static partial Regex EducationMinistryPattern();

    [GeneratedRegex("高.*教")]
    private static partial Regex HigherEducationPattern();

    [GeneratedRegex("技.*專|技.*職")]
    private static partial Regex TechnicalCollegePattern();

    [GeneratedRegex("統.*計.*處")]
    private static partial Regex StatisticsDepartmentPattern();

    [GeneratedRegex("會.*計.*處")]
    private static partial Regex AccountingDepartmentPattern();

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
    {
        var parents = input.Rows.Select(row => new StudentInternshipSituationRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, row.DepartmentId, row.DepartmentName, row.SchoolSystemId, row.Id)).ToArray();
        var stats = new List<StudentInternshipSituationPeriodStatCount>();
        var hours = new List<StudentInternshipSituationPeriodHour>();
        for (var parentIndex = 0; parentIndex < input.Rows.Count; parentIndex++)
        {
            var row = input.Rows[parentIndex];
            stats.Add(new(parentIndex, "winter", "Male", row.WinterMaleCount));
            stats.Add(new(parentIndex, "winter", "Female", row.WinterFemaleCount));
            stats.Add(new(parentIndex, "summer", "Male", row.SummerMaleCount));
            stats.Add(new(parentIndex, "summer", "Female", row.SummerFemaleCount));
            stats.Add(new(parentIndex, "semester", "Male", row.SemesterMaleCount));
            stats.Add(new(parentIndex, "semester", "Female", row.SemesterFemaleCount));
            stats.Add(new(parentIndex, "in_semester", "Male", row.InSemesterMaleCount));
            stats.Add(new(parentIndex, "in_semester", "Female", row.InSemesterFemaleCount));
            stats.Add(new(parentIndex, "year", "Male", row.YearMaleCount));
            stats.Add(new(parentIndex, "year", "Female", row.YearFemaleCount));
            hours.Add(new(parentIndex, "winter", row.WinterTotalHours));
            hours.Add(new(parentIndex, "summer", row.SummerTotalHours));
            hours.Add(new(parentIndex, "semester", row.SemesterTotalHours));
            hours.Add(new(parentIndex, "in_semester", row.InSemesterTotalHours));
            hours.Add(new(parentIndex, "year", row.YearTotalHours));
        }
        return new(parents, stats, hours, input.UniversityResolutionMode);
    }

    ErrorCollection<StudentInternshipSituationBatch> IStage<StudentInternshipSituationBusinessRulesResult, ErrorCollection<StudentInternshipSituationBatch>>.Execute(StudentInternshipSituationBusinessRulesResult input)
        => StudentInternshipSituationSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count + output.StatRows.Count + output.HourRows.Count);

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

        var statRows = input.Batch.StatRows
            .Select((stat, index) => new StudentInternshipSituationWritePlanStatRow(
                RptSeq: index,
                SerialNumber: 1,
                SituationId: input.Batch.Rows[stat.ParentIndex].Id,
                Internship: stat.Internship,
                Gender: stat.Gender,
                Count: stat.Count,
                Active: "N",
                TransactionUser: "Robot",
                TransactionUserSerialKey: 1))
            .ToArray();

        var hourRows = input.Batch.HourRows
            .Select((hour, index) => new StudentInternshipSituationWritePlanHourRow(
                RptSeq: index,
                SerialNumber: 1,
                SituationId: input.Batch.Rows[hour.ParentIndex].Id,
                Internship: hour.Internship,
                TotalHour: hour.TotalHour,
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
            static source => source.Batch.Rows.Count + source.Batch.StatRows.Count + source.Batch.HourRows.Count,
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
    IReadOnlyList<StudentInternshipSituationRuledRow> Rows,
    string UniversityResolutionMode);

public sealed record StudentInternshipSituationPrepareWriteInput(
    StudentInternshipSituationBatch Batch,
    bool DryRun);

public sealed record StudentInternshipSituationProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StudentInternshipSituationStageTrace> StageTraces,
    StudentInternshipSituationCommitResult CommitResult);
