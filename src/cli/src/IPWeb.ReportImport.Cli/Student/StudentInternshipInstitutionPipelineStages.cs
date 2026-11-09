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
            output => RequiredContext().SetSource(output));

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
public sealed partial class StudentInternshipInstitutionApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IEduSystemResolver eduSystemResolver,
    StudentInternshipInstitutionSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<StudentInternshipInstitutionValidatedSourceWorkbook, StudentInternshipInstitutionBusinessRulesResult>
{
    public StudentInternshipInstitutionBusinessRulesResult Execute(StudentInternshipInstitutionValidatedSourceWorkbook input)
    {
        if (input.Source.SourceProfile is not null) return ApplyDetail(input);

        var rows = new List<StudentInternshipInstitutionRuledRow>();
        var issues = new List<StudentInternshipInstitutionValidationIssue>();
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
                    throw new StudentInternshipInstitutionImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, StudentInternshipInstitutionField.UniversityId.ToString()),
                    ]);
                }

                var departmentId = NormalizeDepartmentId(raw.DepartmentId, raw.SourceRowNumber);
                var departmentName = NormalizeDepartmentName(raw.DepartmentName, raw.SourceRowNumber);
                var educationSystemName = NormalizeEducationSystemName(raw.EducationSystemName, raw.SourceRowNumber);
                var resolvedEduSystem = eduSystemResolver.Resolve(educationSystemName, raw.SourceRowNumber);
                var industry = NormalizeIndustry(raw.Industry, raw.SourceRowNumber);
                var institutionCount = ParseCount(raw.InstitutionCount, raw.SourceRowNumber, StudentInternshipInstitutionField.InstitutionCount);
                var laborInsurance = ParseCount(raw.LaborInsurance, raw.SourceRowNumber, StudentInternshipInstitutionField.LaborInsurance);
                var internshipInsurance = ParseCount(raw.InternshipInsurance, raw.SourceRowNumber, StudentInternshipInstitutionField.InternshipInsurance);
                var bothInsurances = ParseCount(raw.BothInsurances, raw.SourceRowNumber, StudentInternshipInstitutionField.BothInsurances);
                var noInsurance = ParseCount(raw.NoInsurance, raw.SourceRowNumber, StudentInternshipInstitutionField.NoInsurance);
                var salary = ParseCount(raw.Salary, raw.SourceRowNumber, StudentInternshipInstitutionField.Salary);
                var scholarship = ParseCount(raw.Scholarship, raw.SourceRowNumber, StudentInternshipInstitutionField.Scholarship);
                var allowance = ParseCount(raw.Allowance, raw.SourceRowNumber, StudentInternshipInstitutionField.Allowance);
                var none = ParseCount(raw.None, raw.SourceRowNumber, StudentInternshipInstitutionField.None);
                var id = CreateDeterministicId(
                    year,
                    universityId,
                    departmentId,
                    departmentName,
                    educationSystemName,
                    industry,
                    raw.SourceRowNumber);

                rows.Add(new StudentInternshipInstitutionRuledRow(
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
                    laborInsurance,
                    internshipInsurance,
                    bothInsurances,
                    noInsurance,
                    salary,
                    scholarship,
                    allowance,
                    none));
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


    private static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new StudentInternshipInstitutionImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, StudentInternshipInstitutionField.Year.ToString()),
        ]);
    }

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StudentInternshipInstitutionImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, StudentInternshipInstitutionField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static string NormalizeDepartmentId(string rawValue, int rowNumber)
        => NormalizeRequired(rawValue, rowNumber, StudentInternshipInstitutionField.DepartmentId, "Department id is required.");

    private static string NormalizeDepartmentName(string rawValue, int rowNumber)
        => NormalizeRequired(rawValue, rowNumber, StudentInternshipInstitutionField.DepartmentName, "Department name is required.");

    private static string NormalizeEducationSystemName(string rawValue, int rowNumber)
        => NormalizeRequired(rawValue, rowNumber, StudentInternshipInstitutionField.EducationSystemName, "Education system name is required.");

    private static string NormalizeIndustry(string rawValue, int rowNumber)
        => NormalizeRequired(rawValue, rowNumber, StudentInternshipInstitutionField.Industry, "Industry is required.");

    private static int ParseCount(string rawValue, int rowNumber, StudentInternshipInstitutionField field)
    {
        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new StudentInternshipInstitutionImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static string CreateDeterministicId(
        string year,
        string universityId,
        string departmentId,
        string departmentName,
        string educationSystemName,
        string industry,
        int rowNumber)
    {
        var identifier = $"{year}-S21-{universityId}-{departmentId}-{StableToken(departmentName)}-{StableToken(educationSystemName)}-{StableToken(industry)}";
        if (identifier.Length <= 70)
        {
            return identifier;
        }

        throw new StudentInternshipInstitutionImportException(
        [
            new("IdentifierTooLong", $"Deterministic identifier exceeds 70 characters: '{identifier}'.", rowNumber, null),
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

        throw new StudentInternshipInstitutionImportException(
        [
            new("InvalidDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

    private static string NormalizeRequired(
        string rawValue,
        int rowNumber,
        StudentInternshipInstitutionField field,
        string message)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new StudentInternshipInstitutionImportException(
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
    {
        var parents = input.Rows.Select(row => new StudentInternshipInstitutionRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, row.DepartmentId, row.DepartmentName.Normalize(NormalizationForm.FormKC), row.SchoolSystemId, row.Industry, row.InstitutionCount, row.Id)).ToArray();
        var equities = new List<StudentInternshipInstitutionEquityCount>();
        for (var parentIndex = 0; parentIndex < input.Rows.Count; parentIndex++)
        {
            var row = input.Rows[parentIndex];
            equities.Add(new(parentIndex, "insurance", "i1", row.LaborInsurance));
            equities.Add(new(parentIndex, "insurance", "i2", row.InternshipInsurance));
            equities.Add(new(parentIndex, "insurance", "i3", row.BothInsurances));
            equities.Add(new(parentIndex, "insurance", "i4", row.NoInsurance));
            equities.Add(new(parentIndex, "salary", "s1", row.Salary));
            equities.Add(new(parentIndex, "salary", "s2", row.Scholarship));
            equities.Add(new(parentIndex, "salary", "s3", row.Allowance));
            equities.Add(new(parentIndex, "salary", "s4", row.None));
        }
        return new(parents, equities, input.UniversityResolutionMode);
    }

    ErrorCollection<StudentInternshipInstitutionBatch> IStage<StudentInternshipInstitutionBusinessRulesResult, ErrorCollection<StudentInternshipInstitutionBatch>>.Execute(StudentInternshipInstitutionBusinessRulesResult input)
        => StudentInternshipInstitutionSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count + output.EquityRows.Count);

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

        var equityRows = input.Batch.EquityRows
            .Select((equity, index) => new StudentInternshipInstitutionWritePlanEquityRow(
                RptSeq: index,
                SerialNumber: 1,
                InternshipId: input.Batch.Rows[equity.ParentIndex].Id,
                Equity: equity.Equity,
                Item: equity.Item,
                Count: equity.Count,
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
            static source => source.Batch.Rows.Count + source.Batch.EquityRows.Count,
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
    IReadOnlyList<StudentInternshipInstitutionRuledRow> Rows,
    string UniversityResolutionMode);

public sealed record StudentInternshipInstitutionPrepareWriteInput(
    StudentInternshipInstitutionBatch Batch,
    bool DryRun);

public sealed record StudentInternshipInstitutionProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StudentInternshipInstitutionStageTrace> StageTraces,
    StudentInternshipInstitutionCommitResult CommitResult);
