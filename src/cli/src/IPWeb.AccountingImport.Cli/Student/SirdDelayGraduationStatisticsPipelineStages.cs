using System.Globalization;
using IP.Report.Domain.Shared;
using System.Text;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class SirdDelayGraduationStatisticsReadSourceStage(
    SirdDelayGraduationStatisticsWorksheetReader reader,
    SirdDelayGraduationStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<SirdDelayGraduationStatisticsImportRequest, SirdDelayGraduationStatisticsSourceWorkbook>
{
    public SirdDelayGraduationStatisticsSourceWorkbook Execute(
        SirdDelayGraduationStatisticsImportRequest input)
        => reader.Read(input);

    ErrorCollection<SirdDelayGraduationStatisticsSourceWorkbook> IStage<SirdDelayGraduationStatisticsImportRequest, ErrorCollection<SirdDelayGraduationStatisticsSourceWorkbook>>.Execute(
        SirdDelayGraduationStatisticsImportRequest input)
        => SirdDelayGraduationStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private SirdDelayGraduationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class SirdDelayGraduationStatisticsValidateStage(
    SirdDelayGraduationStatisticsSeedPipelineContext? context = null)
    : IValidateStage<SirdDelayGraduationStatisticsSourceWorkbook, SirdDelayGraduationStatisticsValidatedSourceWorkbook>
{
    public SirdDelayGraduationStatisticsValidatedSourceWorkbook Execute(
        SirdDelayGraduationStatisticsSourceWorkbook input)
    {
        var issues = new List<SirdDelayGraduationStatisticsValidationIssue>();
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
            throw new SirdDelayGraduationStatisticsImportException(issues);
        }

        return new SirdDelayGraduationStatisticsValidatedSourceWorkbook(
            input,
            SirdDelayGraduationStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<SirdDelayGraduationStatisticsValidatedSourceWorkbook> IStage<SirdDelayGraduationStatisticsSourceWorkbook, ErrorCollection<SirdDelayGraduationStatisticsValidatedSourceWorkbook>>.Execute(
        SirdDelayGraduationStatisticsSourceWorkbook input)
        => SirdDelayGraduationStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private SirdDelayGraduationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class SirdDelayGraduationStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    ISirdDelayGraduationStatisticsEduSystemResolver eduSystemResolver,
    ISirdDelayGraduationStatisticsRptMstKeyResolver rptMstKeyResolver,
    SirdDelayGraduationStatisticsSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<SirdDelayGraduationStatisticsValidatedSourceWorkbook, SirdDelayGraduationStatisticsBusinessRulesResult>
{
    public SirdDelayGraduationStatisticsBusinessRulesResult Execute(
        SirdDelayGraduationStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<SirdDelayGraduationStatisticsRow>();
        var issues = new List<SirdDelayGraduationStatisticsValidationIssue>();
        var dataSource = InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var raw = ReadRawRow(row, input.HeaderMap);
                var year = ParseYear(raw.Year, raw.SourceRowNumber);
                var semester = ParseSemester(raw.Semester, raw.SourceRowNumber);
                var universityId = NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new SirdDelayGraduationStatisticsImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, SirdDelayGraduationStatisticsField.UniversityId.ToString()),
                    ]);
                }

                var departmentName = NormalizeRequiredText(
                    raw.DepartmentName,
                    raw.SourceRowNumber,
                    SirdDelayGraduationStatisticsField.DepartmentName);
                var educationSystemName = NormalizeRequiredText(
                    raw.EducationSystemName,
                    raw.SourceRowNumber,
                    SirdDelayGraduationStatisticsField.EducationSystemName);
                var resolvedSystem = eduSystemResolver.Resolve(raw.EducationSystemCode, educationSystemName, raw.SourceRowNumber);
                var reportMasterKey = rptMstKeyResolver.Resolve(year, semester, raw.SourceRowNumber);

                rows.Add(new SirdDelayGraduationStatisticsRow(
                    raw.SourceRowNumber,
                    year,
                    semester,
                    reportMasterKey,
                    dataSource,
                    universityId,
                    universityKey,
                    NormalizeCollegeName(raw.CollegeName),
                    NormalizeDepartmentId(raw.DepartmentId, departmentName, raw.SourceRowNumber),
                    departmentName,
                    resolvedSystem.Key,
                    ParseGender(raw.Gender, raw.SourceRowNumber),
                    ParseStatus(raw.Status, raw.SourceRowNumber),
                    ParseDelayTime(raw.DelayTime, raw.SourceRowNumber),
                    ParseFactorCount(raw.NotEnough, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.NotEnough),
                    ParseFactorCount(raw.DoNotPass, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.DoNotPass),
                    ParseFactorCount(raw.DoubleMajor, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.DoubleMajor),
                    ParseFactorCount(raw.Minor, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.Minor),
                    ParseFactorCount(raw.CrossSchool, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.CrossSchool),
                    ParseFactorCount(raw.StudyAbroad, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.StudyAbroad),
                    ParseFactorCount(raw.TeacherEducationProgram, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.TeacherEducationProgram),
                    ParseFactorCount(raw.Sick, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.Sick),
                    ParseFactorCount(raw.Personal, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.Personal),
                    ParseFactorCount(raw.Other, raw.SourceRowNumber, SirdDelayGraduationStatisticsField.Other)));
            }
            catch (SirdDelayGraduationStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new SirdDelayGraduationStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new SirdDelayGraduationStatisticsImportException(issues);
        }

        return new SirdDelayGraduationStatisticsBusinessRulesResult(
            rows,
            universityKeyResolver.Mode,
            eduSystemResolver.Mode,
            rptMstKeyResolver.Mode);
    }

    private static SirdDelayGraduationStatisticsRawRow ReadRawRow(
        SirdDelayGraduationStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdDelayGraduationStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetValue(row, map, SirdDelayGraduationStatisticsField.Year),
            GetValue(row, map, SirdDelayGraduationStatisticsField.Semester),
            GetValue(row, map, SirdDelayGraduationStatisticsField.UniversityId),
            GetValue(row, map, SirdDelayGraduationStatisticsField.UniversityName),
            GetValue(row, map, SirdDelayGraduationStatisticsField.CollegeName),
            GetValue(row, map, SirdDelayGraduationStatisticsField.DepartmentId),
            GetValue(row, map, SirdDelayGraduationStatisticsField.DepartmentName),
            GetValue(row, map, SirdDelayGraduationStatisticsField.EducationSystemCode),
            GetValue(row, map, SirdDelayGraduationStatisticsField.EducationSystemName),
            GetValue(row, map, SirdDelayGraduationStatisticsField.Gender),
            GetValue(row, map, SirdDelayGraduationStatisticsField.Status),
            GetValue(row, map, SirdDelayGraduationStatisticsField.DelayTime),
            GetValue(row, map, SirdDelayGraduationStatisticsField.SubTotal),
            GetValue(row, map, SirdDelayGraduationStatisticsField.NotEnough),
            GetValue(row, map, SirdDelayGraduationStatisticsField.DoNotPass),
            GetValue(row, map, SirdDelayGraduationStatisticsField.DoubleMajor),
            GetValue(row, map, SirdDelayGraduationStatisticsField.Minor),
            GetValue(row, map, SirdDelayGraduationStatisticsField.CrossSchool),
            GetValue(row, map, SirdDelayGraduationStatisticsField.StudyAbroad),
            GetValue(row, map, SirdDelayGraduationStatisticsField.TeacherEducationProgram),
            GetValue(row, map, SirdDelayGraduationStatisticsField.Sick),
            GetValue(row, map, SirdDelayGraduationStatisticsField.Personal),
            GetValue(row, map, SirdDelayGraduationStatisticsField.Other),
            GetValue(row, map, SirdDelayGraduationStatisticsField.UnitCategory));

    private static string GetValue(
        SirdDelayGraduationStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdDelayGraduationStatisticsField, int> map,
        SirdDelayGraduationStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index].Trim()
            : string.Empty;

    ErrorCollection<SirdDelayGraduationStatisticsBusinessRulesResult> IStage<SirdDelayGraduationStatisticsValidatedSourceWorkbook, ErrorCollection<SirdDelayGraduationStatisticsBusinessRulesResult>>.Execute(
        SirdDelayGraduationStatisticsValidatedSourceWorkbook input)
        => SirdDelayGraduationStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private SirdDelayGraduationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");

    private const string MaleGender = "Male";
    private const string FemaleGender = "Female";

    private static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new SirdDelayGraduationStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, SirdDelayGraduationStatisticsField.Year.ToString()),
        ]);
    }

    private static int ParseSemester(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        return normalized switch
        {
            "上" => 1,
            "下" => 2,
            "1" => 1,
            "2" => 2,
            _ => throw new SirdDelayGraduationStatisticsImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'.", rowNumber, SirdDelayGraduationStatisticsField.Semester.ToString()),
            ]),
        };
    }

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdDelayGraduationStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, SirdDelayGraduationStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        SirdDelayGraduationStatisticsField field)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new SirdDelayGraduationStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
        ]);
    }

    private static string NormalizeDepartmentId(string rawValue, string departmentName, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        if (!string.IsNullOrWhiteSpace(departmentName))
        {
            return "N/A";
        }

        throw new SirdDelayGraduationStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {SirdDelayGraduationStatisticsField.DepartmentId}.", rowNumber, SirdDelayGraduationStatisticsField.DepartmentId.ToString()),
        ]);
    }

    private static string NormalizeCollegeName(string rawValue)
        => rawValue.Trim();

    private static string ParseGender(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdDelayGraduationStatisticsImportException(
            [
                new("MissingCellValue", $"Missing required value for {SirdDelayGraduationStatisticsField.Gender}.", rowNumber, SirdDelayGraduationStatisticsField.Gender.ToString()),
            ]);
        }

        if (string.Equals(normalized, "男", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, "M", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, MaleGender, StringComparison.OrdinalIgnoreCase))
        {
            return MaleGender;
        }

        if (string.Equals(normalized, "女", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, "F", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, FemaleGender, StringComparison.OrdinalIgnoreCase))
        {
            return FemaleGender;
        }

        return normalized;
    }

    private static string ParseStatus(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdDelayGraduationStatisticsImportException(
            [
                new("MissingCellValue", $"Missing required value for {SirdDelayGraduationStatisticsField.Status}.", rowNumber, SirdDelayGraduationStatisticsField.Status.ToString()),
            ]);
        }

        if (string.Equals(normalized, "原住民族學生", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, "Y", StringComparison.OrdinalIgnoreCase))
        {
            return "Y";
        }

        if (string.Equals(normalized, "非原住民族學生", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, "N", StringComparison.OrdinalIgnoreCase))
        {
            return "N";
        }

        throw new SirdDelayGraduationStatisticsImportException(
        [
            new("InvalidStatus", $"Invalid status '{rawValue}'.", rowNumber, SirdDelayGraduationStatisticsField.Status.ToString()),
        ]);
    }

    private static int ParseDelayTime(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdDelayGraduationStatisticsImportException(
            [
                new("MissingCellValue", $"Missing required value for {SirdDelayGraduationStatisticsField.DelayTime}.", rowNumber, SirdDelayGraduationStatisticsField.DelayTime.ToString()),
            ]);
        }

        if (int.TryParse(
            normalized,
            NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign | NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out var value) &&
            value >= 0)
        {
            return value;
        }

        throw new SirdDelayGraduationStatisticsImportException(
        [
            new("InvalidDelayTime", $"Invalid delay time '{rawValue}'.", rowNumber, SirdDelayGraduationStatisticsField.DelayTime.ToString()),
        ]);
    }

    private static int ParseFactorCount(string rawValue, int rowNumber, SirdDelayGraduationStatisticsField field)
    {
        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return 0;
        }

        if (int.TryParse(
            normalized,
            NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign | NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out var value) &&
            value >= 0)
        {
            return value;
        }

        throw new SirdDelayGraduationStatisticsImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static string InferDataSource(string filePath)
    {
        var normalized = Path.GetFullPath(filePath).Trim();
        if (normalized.Contains("高教", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("校庫", StringComparison.OrdinalIgnoreCase))
        {
            return "HEDB";
        }

        if (normalized.Contains("技職", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("技專", StringComparison.OrdinalIgnoreCase))
        {
            return "TVEDB";
        }

        throw new SirdDelayGraduationStatisticsImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

}

[Stage("ShapeTarget")]
public sealed class SirdDelayGraduationStatisticsShapeTargetStage(
    SirdDelayGraduationStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<SirdDelayGraduationStatisticsBusinessRulesResult, SirdDelayGraduationStatisticsBatch>
{
    public SirdDelayGraduationStatisticsBatch Execute(
        SirdDelayGraduationStatisticsBusinessRulesResult input)
    {
        var rows = new List<SirdDelayGraduationStatisticsBatchRow>(input.Rows.Count * 10);
        foreach (var row in input.Rows)
        {
            rows.Add(CreateBatchRow(row, "1", row.NotEnough));
            rows.Add(CreateBatchRow(row, "2", row.DoNotPass));
            rows.Add(CreateBatchRow(row, "3", row.DoubleMajor));
            rows.Add(CreateBatchRow(row, "4", row.Minor));
            rows.Add(CreateBatchRow(row, "5", row.CrossSchool));
            rows.Add(CreateBatchRow(row, "6", row.StudyAbroad));
            rows.Add(CreateBatchRow(row, "7", row.Other));
            rows.Add(CreateBatchRow(row, "8", row.TeacherEducationProgram));
            rows.Add(CreateBatchRow(row, "9", row.Sick));
            rows.Add(CreateBatchRow(row, "10", row.Personal));
        }

        return new SirdDelayGraduationStatisticsBatch(
            rows,
            input.UniversityResolutionMode,
            input.EducationSystemResolutionMode,
            input.ReportMasterResolutionMode);
    }

    private static SirdDelayGraduationStatisticsBatchRow CreateBatchRow(
        SirdDelayGraduationStatisticsRow row,
        string factor,
        int count)
        => new(
            row.ReportMasterKey,
            row.DataSource,
            row.UniversityKey,
            row.CollegeName,
            row.DepartmentId,
            row.DepartmentId,
            row.DepartmentName,
            row.EducationSystemId,
            row.Gender,
            row.Status,
            row.DelayTime,
            factor,
            count);

    ErrorCollection<SirdDelayGraduationStatisticsBatch> IStage<SirdDelayGraduationStatisticsBusinessRulesResult, ErrorCollection<SirdDelayGraduationStatisticsBatch>>.Execute(
        SirdDelayGraduationStatisticsBusinessRulesResult input)
        => SirdDelayGraduationStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private SirdDelayGraduationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class SirdDelayGraduationStatisticsPrepareWriteStage(
    SirdDelayGraduationStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<SirdDelayGraduationStatisticsBatch, SirdDelayGraduationStatisticsWritePlan>
{
    private const string TableName = "SIRD_DELAY_GRADUATION_STATISTICS";

    public SirdDelayGraduationStatisticsWritePlan Execute(
        SirdDelayGraduationStatisticsPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new SirdDelayGraduationStatisticsWritePlanRow(
            RptSeq: index,
            TemporaryDelayGraduationKey: $"DRYRUN-SIRD-DELAYGRADUATION-{index + 1:000000}",
            DelayGraduationSerialKey: 1,
            ReportMasterKey: row.ReportMasterKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            CollegeName: row.CollegeName,
            IscedId: row.IscedId,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            SystemId: row.SystemId,
            Gender: row.Gender,
            Status: row.Status,
            DelayTime: row.DelayTime,
            Factor: row.Factor,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new SirdDelayGraduationStatisticsWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            input.Batch.EducationSystemResolutionMode,
            input.Batch.ReportMasterResolutionMode,
            rows);
    }

    ErrorCollection<SirdDelayGraduationStatisticsWritePlan> IStage<SirdDelayGraduationStatisticsBatch, ErrorCollection<SirdDelayGraduationStatisticsWritePlan>>.Execute(
        SirdDelayGraduationStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return SirdDelayGraduationStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new SirdDelayGraduationStatisticsPrepareWriteInput(
                input,
                pipelineContext.Request.Target == SirdDelayGraduationStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private SirdDelayGraduationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdDelayGraduationStatisticsCommitStage(
    ISirdDelayGraduationStatisticsPersistence persistence,
    SirdDelayGraduationStatisticsSeedPipelineContext? context = null)
    : ICommitStage<SirdDelayGraduationStatisticsWritePlan, SirdDelayGraduationStatisticsCommitResult>
{
    public SirdDelayGraduationStatisticsCommitResult Execute(
        SirdDelayGraduationStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<SirdDelayGraduationStatisticsCommitResult> IStage<SirdDelayGraduationStatisticsWritePlan, ErrorCollection<SirdDelayGraduationStatisticsCommitResult>>.Execute(
        SirdDelayGraduationStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return SirdDelayGraduationStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new SirdDelayGraduationStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private SirdDelayGraduationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class SirdDelayGraduationStatisticsProjectResultStage(
    SirdDelayGraduationStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<SirdDelayGraduationStatisticsCommitResult, SirdDelayGraduationStatisticsImportOutcome>
{
    public SirdDelayGraduationStatisticsImportOutcome Execute(
        SirdDelayGraduationStatisticsProjectResultInput input)
        => Project(input);

    private static SirdDelayGraduationStatisticsImportOutcome Project(
        SirdDelayGraduationStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    SirdDelayGraduationStatisticsImportOutcome IStage<SirdDelayGraduationStatisticsCommitResult, SirdDelayGraduationStatisticsImportOutcome>.Execute(
        SirdDelayGraduationStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new SirdDelayGraduationStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private SirdDelayGraduationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record SirdDelayGraduationStatisticsBusinessRulesResult(
    IReadOnlyList<SirdDelayGraduationStatisticsRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode);

public sealed record SirdDelayGraduationStatisticsPrepareWriteInput(
    SirdDelayGraduationStatisticsBatch Batch,
    bool DryRun);

public sealed record SirdDelayGraduationStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<SirdDelayGraduationStatisticsStageTrace> StageTraces,
    SirdDelayGraduationStatisticsCommitResult CommitResult);
