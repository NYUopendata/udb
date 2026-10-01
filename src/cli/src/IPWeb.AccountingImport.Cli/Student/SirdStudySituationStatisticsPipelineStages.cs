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
public sealed class SirdStudySituationStatisticsReadSourceStage(
    SirdStudySituationStatisticsWorksheetReader reader,
    SirdStudySituationStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<SirdStudySituationStatisticsImportRequest, SirdStudySituationStatisticsSourceWorkbook>
{
    public SirdStudySituationStatisticsSourceWorkbook Execute(
        SirdStudySituationStatisticsImportRequest input)
        => reader.Read(input);

    ErrorCollection<SirdStudySituationStatisticsSourceWorkbook> IStage<SirdStudySituationStatisticsImportRequest, ErrorCollection<SirdStudySituationStatisticsSourceWorkbook>>.Execute(
        SirdStudySituationStatisticsImportRequest input)
        => SirdStudySituationStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private SirdStudySituationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class SirdStudySituationStatisticsValidateStage(
    SirdStudySituationStatisticsSeedPipelineContext? context = null)
    : IValidateStage<SirdStudySituationStatisticsSourceWorkbook, SirdStudySituationStatisticsValidatedSourceWorkbook>
{
    public SirdStudySituationStatisticsValidatedSourceWorkbook Execute(
        SirdStudySituationStatisticsSourceWorkbook input)
    {
        var issues = new List<SirdStudySituationStatisticsValidationIssue>();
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
            throw new SirdStudySituationStatisticsImportException(issues);
        }

        return new SirdStudySituationStatisticsValidatedSourceWorkbook(
            input,
            SirdStudySituationStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<SirdStudySituationStatisticsValidatedSourceWorkbook> IStage<SirdStudySituationStatisticsSourceWorkbook, ErrorCollection<SirdStudySituationStatisticsValidatedSourceWorkbook>>.Execute(
        SirdStudySituationStatisticsSourceWorkbook input)
        => SirdStudySituationStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private SirdStudySituationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class SirdStudySituationStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    ISirdStudySituationStatisticsEduSystemResolver eduSystemResolver,
    ISirdStudySituationStatisticsRptMstKeyResolver rptMstKeyResolver,
    SirdStudySituationStatisticsSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<SirdStudySituationStatisticsValidatedSourceWorkbook, SirdStudySituationStatisticsBusinessRulesResult>
{
    public SirdStudySituationStatisticsBusinessRulesResult Execute(
        SirdStudySituationStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<SirdStudySituationStatisticsRow>();
        var issues = new List<SirdStudySituationStatisticsValidationIssue>();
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
                    throw new SirdStudySituationStatisticsImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, SirdStudySituationStatisticsField.UniversityId.ToString()),
                    ]);
                }

                var resolvedSystem = eduSystemResolver.Resolve(raw.EducationSystemCode, raw.EducationSystemName, raw.SourceRowNumber);
                var reportMasterKey = rptMstKeyResolver.Resolve(year, semester, raw.SourceRowNumber);

                rows.Add(new SirdStudySituationStatisticsRow(
                    raw.SourceRowNumber,
                    year,
                    semester,
                    reportMasterKey,
                    dataSource,
                    universityId,
                    universityKey,
                    NormalizeDepartmentId(raw.DepartmentId, raw.DepartmentName, raw.SourceRowNumber),
                    NormalizeRequiredText(raw.DepartmentName, raw.SourceRowNumber, SirdStudySituationStatisticsField.DepartmentName),
                    resolvedSystem.Key,
                    ParseGender(raw.Gender, raw.SourceRowNumber),
                    ParseCount(raw.InterscholasticCount, raw.SourceRowNumber, SirdStudySituationStatisticsField.InterscholasticCount),
                    ParseCount(raw.MinorCount, raw.SourceRowNumber, SirdStudySituationStatisticsField.MinorCount),
                    ParseCount(raw.DoubleMajorCount, raw.SourceRowNumber, SirdStudySituationStatisticsField.DoubleMajorCount),
                    ParseCount(raw.CourseCount, raw.SourceRowNumber, SirdStudySituationStatisticsField.CourseCount)));
            }
            catch (SirdStudySituationStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new SirdStudySituationStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new SirdStudySituationStatisticsImportException(issues);
        }

        return new SirdStudySituationStatisticsBusinessRulesResult(
            rows,
            universityKeyResolver.Mode,
            eduSystemResolver.Mode,
            rptMstKeyResolver.Mode);
    }

    private static SirdStudySituationStatisticsRawRow ReadRawRow(
        SirdStudySituationStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdStudySituationStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetValue(row, map, SirdStudySituationStatisticsField.Year),
            GetValue(row, map, SirdStudySituationStatisticsField.Semester),
            GetValue(row, map, SirdStudySituationStatisticsField.UniversityId),
            GetValue(row, map, SirdStudySituationStatisticsField.DepartmentId),
            GetValue(row, map, SirdStudySituationStatisticsField.DepartmentName),
            GetValue(row, map, SirdStudySituationStatisticsField.EducationSystemCode),
            GetValue(row, map, SirdStudySituationStatisticsField.EducationSystemName),
            GetValue(row, map, SirdStudySituationStatisticsField.Gender),
            GetValue(row, map, SirdStudySituationStatisticsField.InterscholasticCount),
            GetValue(row, map, SirdStudySituationStatisticsField.MinorCount),
            GetValue(row, map, SirdStudySituationStatisticsField.DoubleMajorCount),
            GetValue(row, map, SirdStudySituationStatisticsField.CourseCount),
            GetValue(row, map, SirdStudySituationStatisticsField.UnitCategory));

    private static string GetValue(
        SirdStudySituationStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdStudySituationStatisticsField, int> map,
        SirdStudySituationStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index].Trim()
            : string.Empty;

    ErrorCollection<SirdStudySituationStatisticsBusinessRulesResult> IStage<SirdStudySituationStatisticsValidatedSourceWorkbook, ErrorCollection<SirdStudySituationStatisticsBusinessRulesResult>>.Execute(
        SirdStudySituationStatisticsValidatedSourceWorkbook input)
        => SirdStudySituationStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private SirdStudySituationStatisticsSeedPipelineContext RequiredContext()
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

        throw new SirdStudySituationStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, SirdStudySituationStatisticsField.Year.ToString()),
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
            _ => throw new SirdStudySituationStatisticsImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'.", rowNumber, SirdStudySituationStatisticsField.Semester.ToString()),
            ]),
        };
    }

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdStudySituationStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, SirdStudySituationStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        SirdStudySituationStatisticsField field)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new SirdStudySituationStatisticsImportException(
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

        throw new SirdStudySituationStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {SirdStudySituationStatisticsField.DepartmentId}.", rowNumber, SirdStudySituationStatisticsField.DepartmentId.ToString()),
        ]);
    }

    private static string ParseGender(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdStudySituationStatisticsImportException(
            [
            new("MissingCellValue", $"Missing required value for {SirdStudySituationStatisticsField.Gender}.", rowNumber, SirdStudySituationStatisticsField.Gender.ToString()),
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

    private static int ParseCount(string rawValue, int rowNumber, SirdStudySituationStatisticsField field)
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

        throw new SirdStudySituationStatisticsImportException(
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

        throw new SirdStudySituationStatisticsImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

}

[Stage("ShapeTarget")]
public sealed class SirdStudySituationStatisticsShapeTargetStage(
    SirdStudySituationStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<SirdStudySituationStatisticsBusinessRulesResult, SirdStudySituationStatisticsBatch>
{
    public SirdStudySituationStatisticsBatch Execute(
        SirdStudySituationStatisticsBusinessRulesResult input)
    {
        var rows = new List<SirdStudySituationStatisticsBatchRow>(input.Rows.Count * 4);
        foreach (var row in input.Rows)
        {
            rows.Add(new SirdStudySituationStatisticsBatchRow(
                row.ReportMasterKey,
                row.DataSource,
                row.UniversityKey,
                row.DepartmentId,
                row.DepartmentId,
                row.DepartmentName.Normalize(NormalizationForm.FormKC),
                row.EducationSystemId,
                "Interscholastic",
                row.Gender,
                row.InterscholasticCount) { ExternalDepartmentId = "-" });
            rows.Add(new SirdStudySituationStatisticsBatchRow(
                row.ReportMasterKey,
                row.DataSource,
                row.UniversityKey,
                row.DepartmentId,
                row.DepartmentId,
                row.DepartmentName.Normalize(NormalizationForm.FormKC),
                row.EducationSystemId,
                "Minor",
                row.Gender,
                row.MinorCount) { ExternalDepartmentId = "-" });
            rows.Add(new SirdStudySituationStatisticsBatchRow(
                row.ReportMasterKey,
                row.DataSource,
                row.UniversityKey,
                row.DepartmentId,
                row.DepartmentId,
                row.DepartmentName.Normalize(NormalizationForm.FormKC),
                row.EducationSystemId,
                "DoubleMajor",
                row.Gender,
                row.DoubleMajorCount) { ExternalDepartmentId = "-" });
            rows.Add(new SirdStudySituationStatisticsBatchRow(
                row.ReportMasterKey,
                row.DataSource,
                row.UniversityKey,
                row.DepartmentId,
                row.DepartmentId,
                row.DepartmentName.Normalize(NormalizationForm.FormKC),
                row.EducationSystemId,
                "Coures",
                row.Gender,
                row.CourseCount) { ExternalDepartmentId = "-" });
        }

        return new SirdStudySituationStatisticsBatch(
            rows,
            input.UniversityResolutionMode,
            input.EducationSystemResolutionMode,
            input.ReportMasterResolutionMode);
    }

    ErrorCollection<SirdStudySituationStatisticsBatch> IStage<SirdStudySituationStatisticsBusinessRulesResult, ErrorCollection<SirdStudySituationStatisticsBatch>>.Execute(
        SirdStudySituationStatisticsBusinessRulesResult input)
        => SirdStudySituationStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private SirdStudySituationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class SirdStudySituationStatisticsPrepareWriteStage(
    SirdStudySituationStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<SirdStudySituationStatisticsBatch, SirdStudySituationStatisticsWritePlan>
{
    private const string TableName = "SIRD_STUDY_SITUATION_STATISTICS";

    public SirdStudySituationStatisticsWritePlan Execute(
        SirdStudySituationStatisticsPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new SirdStudySituationStatisticsWritePlanRow(
            RptSeq: index,
            TemporaryStudySituationKey: $"DRYRUN-SIRD-STUDYSITUATION-{index + 1:000000}",
            StudySituationSerialKey: 1,
            ReportMasterKey: row.ReportMasterKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            IscedId: row.IscedId,
            ExternalDepartmentId: row.ExternalDepartmentId,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            SystemId: row.SystemId,
            StudyKind: row.StudyKind,
            Gender: row.Gender,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new SirdStudySituationStatisticsWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            input.Batch.EducationSystemResolutionMode,
            input.Batch.ReportMasterResolutionMode,
            rows);
    }

    ErrorCollection<SirdStudySituationStatisticsWritePlan> IStage<SirdStudySituationStatisticsBatch, ErrorCollection<SirdStudySituationStatisticsWritePlan>>.Execute(
        SirdStudySituationStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return SirdStudySituationStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new SirdStudySituationStatisticsPrepareWriteInput(
                input,
                pipelineContext.Request.Target == SirdStudySituationStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private SirdStudySituationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdStudySituationStatisticsCommitStage(
    ISirdStudySituationStatisticsPersistence persistence,
    SirdStudySituationStatisticsSeedPipelineContext? context = null)
    : ICommitStage<SirdStudySituationStatisticsWritePlan, SirdStudySituationStatisticsCommitResult>
{
    public SirdStudySituationStatisticsCommitResult Execute(
        SirdStudySituationStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<SirdStudySituationStatisticsCommitResult> IStage<SirdStudySituationStatisticsWritePlan, ErrorCollection<SirdStudySituationStatisticsCommitResult>>.Execute(
        SirdStudySituationStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return SirdStudySituationStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new SirdStudySituationStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private SirdStudySituationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class SirdStudySituationStatisticsProjectResultStage(
    SirdStudySituationStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<SirdStudySituationStatisticsCommitResult, SirdStudySituationStatisticsImportOutcome>
{
    public SirdStudySituationStatisticsImportOutcome Execute(
        SirdStudySituationStatisticsProjectResultInput input)
        => Project(input);

    private static SirdStudySituationStatisticsImportOutcome Project(
        SirdStudySituationStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    SirdStudySituationStatisticsImportOutcome IStage<SirdStudySituationStatisticsCommitResult, SirdStudySituationStatisticsImportOutcome>.Execute(
        SirdStudySituationStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new SirdStudySituationStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private SirdStudySituationStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record SirdStudySituationStatisticsBusinessRulesResult(
    IReadOnlyList<SirdStudySituationStatisticsRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode);

public sealed record SirdStudySituationStatisticsPrepareWriteInput(
    SirdStudySituationStatisticsBatch Batch,
    bool DryRun);

public sealed record SirdStudySituationStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<SirdStudySituationStatisticsStageTrace> StageTraces,
    SirdStudySituationStatisticsCommitResult CommitResult);
