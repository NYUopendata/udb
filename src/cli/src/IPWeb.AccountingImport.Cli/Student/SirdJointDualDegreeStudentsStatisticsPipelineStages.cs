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
public sealed class SirdJointDualDegreeStudentsStatisticsReadSourceStage(
    SirdJointDualDegreeStudentsStatisticsWorksheetReader reader,
    SirdJointDualDegreeStudentsStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<SirdJointDualDegreeStudentsStatisticsImportRequest, SirdJointDualDegreeStudentsStatisticsSourceWorkbook>
{
    public SirdJointDualDegreeStudentsStatisticsSourceWorkbook Execute(
        SirdJointDualDegreeStudentsStatisticsImportRequest input)
        => reader.Read(input);

    ErrorCollection<SirdJointDualDegreeStudentsStatisticsSourceWorkbook> IStage<SirdJointDualDegreeStudentsStatisticsImportRequest, ErrorCollection<SirdJointDualDegreeStudentsStatisticsSourceWorkbook>>.Execute(
        SirdJointDualDegreeStudentsStatisticsImportRequest input)
        => SirdJointDualDegreeStudentsStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private SirdJointDualDegreeStudentsStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class SirdJointDualDegreeStudentsStatisticsValidateStage(
    SirdJointDualDegreeStudentsStatisticsSeedPipelineContext? context = null)
    : IValidateStage<SirdJointDualDegreeStudentsStatisticsSourceWorkbook, SirdJointDualDegreeStudentsStatisticsValidatedSourceWorkbook>
{
    public SirdJointDualDegreeStudentsStatisticsValidatedSourceWorkbook Execute(
        SirdJointDualDegreeStudentsStatisticsSourceWorkbook input)
    {
        var issues = new List<SirdJointDualDegreeStudentsStatisticsValidationIssue>();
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
            throw new SirdJointDualDegreeStudentsStatisticsImportException(issues);
        }

        return new SirdJointDualDegreeStudentsStatisticsValidatedSourceWorkbook(
            input,
            SirdJointDualDegreeStudentsStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<SirdJointDualDegreeStudentsStatisticsValidatedSourceWorkbook> IStage<SirdJointDualDegreeStudentsStatisticsSourceWorkbook, ErrorCollection<SirdJointDualDegreeStudentsStatisticsValidatedSourceWorkbook>>.Execute(
        SirdJointDualDegreeStudentsStatisticsSourceWorkbook input)
        => SirdJointDualDegreeStudentsStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private SirdJointDualDegreeStudentsStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class SirdJointDualDegreeStudentsStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    ISirdJointDualDegreeStudentsStatisticsEduSystemResolver eduSystemResolver,
    ISirdJointDualDegreeStudentsStatisticsRptMstKeyResolver rptMstKeyResolver,
    SirdJointDualDegreeStudentsStatisticsSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<SirdJointDualDegreeStudentsStatisticsValidatedSourceWorkbook, SirdJointDualDegreeStudentsStatisticsBusinessRulesResult>
{
    public SirdJointDualDegreeStudentsStatisticsBusinessRulesResult Execute(
        SirdJointDualDegreeStudentsStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<SirdJointDualDegreeStudentsStatisticsRow>();
        var issues = new List<SirdJointDualDegreeStudentsStatisticsValidationIssue>();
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
                    throw new SirdJointDualDegreeStudentsStatisticsImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.UniversityId.ToString()),
                    ]);
                }

                var resolvedSystem = eduSystemResolver.Resolve(raw.EducationSystemCode, raw.EducationSystemName, raw.SourceRowNumber);
                var reportMasterKey = rptMstKeyResolver.Resolve(year, semester, raw.SourceRowNumber);

                rows.Add(new SirdJointDualDegreeStudentsStatisticsRow(
                    raw.SourceRowNumber,
                    year,
                    semester,
                    reportMasterKey,
                    dataSource,
                    universityId,
                    universityKey,
                    NormalizeRequiredText(raw.CollegeName, raw.SourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.CollegeName),
                    NormalizeDepartmentId(raw.DepartmentId, raw.DepartmentName, raw.SourceRowNumber),
                    NormalizeRequiredText(raw.DepartmentName, raw.SourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.DepartmentName),
                    resolvedSystem.Key,
                    NormalizeRequiredText(raw.NationId, raw.SourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.NationId),
                    NormalizeCooperationName(raw.CooperationName),
                    NormalizeCooperationEnglishName(raw.CooperationEnglishName),
                    ParseDegree(raw.Degree, raw.SourceRowNumber),
                    ParseCount(raw.NativeMaleCount, raw.SourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.NativeMaleCount),
                    ParseCount(raw.NativeFemaleCount, raw.SourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.NativeFemaleCount),
                    ParseCount(raw.OppositeMaleCount, raw.SourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.OppositeMaleCount),
                    ParseCount(raw.OppositeFemaleCount, raw.SourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.OppositeFemaleCount),
                    ParseCount(raw.TotalNativeMaleCount, raw.SourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.TotalNativeMaleCount),
                    ParseCount(raw.TotalNativeFemaleCount, raw.SourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.TotalNativeFemaleCount),
                    ParseCount(raw.TotalOppositeMaleCount, raw.SourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.TotalOppositeMaleCount),
                    ParseCount(raw.TotalOppositeFemaleCount, raw.SourceRowNumber, SirdJointDualDegreeStudentsStatisticsField.TotalOppositeFemaleCount)));

                _ = NormalizeRequiredText(
                    raw.NationName,
                    raw.SourceRowNumber,
                    SirdJointDualDegreeStudentsStatisticsField.NationName);
            }
            catch (SirdJointDualDegreeStudentsStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new SirdJointDualDegreeStudentsStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new SirdJointDualDegreeStudentsStatisticsImportException(issues);
        }

        return new SirdJointDualDegreeStudentsStatisticsBusinessRulesResult(
            rows,
            universityKeyResolver.Mode,
            eduSystemResolver.Mode,
            rptMstKeyResolver.Mode);
    }

    private static SirdJointDualDegreeStudentsStatisticsRawRow ReadRawRow(
        SirdJointDualDegreeStudentsStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdJointDualDegreeStudentsStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.Year),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.Semester),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.UniversityId),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.CollegeName),
            GetValue(row, map, SirdJointDualDegreeStudentsStatisticsField.DepartmentId),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.DepartmentName),
            GetValue(row, map, SirdJointDualDegreeStudentsStatisticsField.EducationSystemCode),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.EducationSystemName),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.NationId),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.NationName),
            GetValue(row, map, SirdJointDualDegreeStudentsStatisticsField.CooperationName),
            GetValue(row, map, SirdJointDualDegreeStudentsStatisticsField.CooperationEnglishName),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.Degree),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.NativeMaleCount),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.NativeFemaleCount),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.OppositeMaleCount),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.OppositeFemaleCount),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.TotalNativeMaleCount),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.TotalNativeFemaleCount),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.TotalOppositeMaleCount),
            GetRequired(row, map, SirdJointDualDegreeStudentsStatisticsField.TotalOppositeFemaleCount),
            GetValue(row, map, SirdJointDualDegreeStudentsStatisticsField.UnitCategory));

    private static string GetRequired(
        SirdJointDualDegreeStudentsStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdJointDualDegreeStudentsStatisticsField, int> map,
        SirdJointDualDegreeStudentsStatisticsField field)
    {
        var value = GetValue(row, map, field);
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new SirdJointDualDegreeStudentsStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string GetValue(
        SirdJointDualDegreeStudentsStatisticsWorksheetRow row,
        IReadOnlyDictionary<SirdJointDualDegreeStudentsStatisticsField, int> map,
        SirdJointDualDegreeStudentsStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index].Trim()
            : string.Empty;

    ErrorCollection<SirdJointDualDegreeStudentsStatisticsBusinessRulesResult> IStage<SirdJointDualDegreeStudentsStatisticsValidatedSourceWorkbook, ErrorCollection<SirdJointDualDegreeStudentsStatisticsBusinessRulesResult>>.Execute(
        SirdJointDualDegreeStudentsStatisticsValidatedSourceWorkbook input)
        => SirdJointDualDegreeStudentsStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private SirdJointDualDegreeStudentsStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");


    private static readonly IReadOnlyDictionary<string, string> DegreeCodes =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["學士"] = "1",
            ["碩士"] = "2",
            ["博士"] = "3",
            ["學士及碩士"] = "4",
            ["碩士及博士"] = "5",
            ["學士及碩士及博士"] = "6",
            ["副學士"] = "7",
            ["副學士及學士"] = "8",
        };

    private static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new SirdJointDualDegreeStudentsStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, SirdJointDualDegreeStudentsStatisticsField.Year.ToString()),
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
            _ => throw new SirdJointDualDegreeStudentsStatisticsImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'.", rowNumber, SirdJointDualDegreeStudentsStatisticsField.Semester.ToString()),
            ]),
        };
    }

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdJointDualDegreeStudentsStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, SirdJointDualDegreeStudentsStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        SirdJointDualDegreeStudentsStatisticsField field)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new SirdJointDualDegreeStudentsStatisticsImportException(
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

        throw new SirdJointDualDegreeStudentsStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {SirdJointDualDegreeStudentsStatisticsField.DepartmentId}.", rowNumber, SirdJointDualDegreeStudentsStatisticsField.DepartmentId.ToString()),
        ]);
    }

    private static string NormalizeCooperationName(string rawValue)
    {
        var normalized = rawValue.Trim();
        return string.IsNullOrWhiteSpace(normalized) ? "無" : normalized;
    }

    private static string NormalizeCooperationEnglishName(string rawValue)
    {
        var normalized = rawValue.Trim();
        return string.IsNullOrWhiteSpace(normalized) ? "N/A" : normalized;
    }

    private static string ParseDegree(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdJointDualDegreeStudentsStatisticsImportException(
            [
                new("MissingDegree", "Degree is required.", rowNumber, SirdJointDualDegreeStudentsStatisticsField.Degree.ToString()),
            ]);
        }

        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var code) &&
            code is >= 1 and <= 8)
        {
            return code.ToString(CultureInfo.InvariantCulture);
        }

        if (DegreeCodes.TryGetValue(normalized, out var mapped))
        {
            return mapped;
        }

        throw new SirdJointDualDegreeStudentsStatisticsImportException(
        [
            new("InvalidDegree", $"Invalid degree '{rawValue}'.", rowNumber, SirdJointDualDegreeStudentsStatisticsField.Degree.ToString()),
        ]);
    }

    private static int ParseCount(string rawValue, int rowNumber, SirdJointDualDegreeStudentsStatisticsField field)
    {
        var normalized = rawValue.Replace(",", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(
                normalized,
                NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign | NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var value) &&
            value >= 0)
        {
            return value;
        }

        throw new SirdJointDualDegreeStudentsStatisticsImportException(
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

        throw new SirdJointDualDegreeStudentsStatisticsImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

}

[Stage("ShapeTarget")]
public sealed class SirdJointDualDegreeStudentsStatisticsShapeTargetStage(
    SirdJointDualDegreeStudentsStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<SirdJointDualDegreeStudentsStatisticsBusinessRulesResult, SirdJointDualDegreeStudentsStatisticsBatch>
{
    public SirdJointDualDegreeStudentsStatisticsBatch Execute(
        SirdJointDualDegreeStudentsStatisticsBusinessRulesResult input)
    {
        var rows = new List<SirdJointDualDegreeStudentsStatisticsBatchRow>(input.Rows.Count * 2);
        foreach (var row in input.Rows)
        {
            rows.Add(new SirdJointDualDegreeStudentsStatisticsBatchRow(
                row.ReportMasterKey,
                row.DataSource,
                row.UniversityKey,
                row.CollegeName,
                row.DepartmentId,
                row.DepartmentName,
                row.EducationSystemId,
                row.Area,
                row.CooperationName,
                row.CooperationEnglishName,
                row.Degree,
                "Male",
                row.NativeMaleCount,
                row.OppositeMaleCount,
                row.TotalNativeMaleCount,
                row.TotalOppositeMaleCount) { IscedId = row.DepartmentId, ExternalDepartmentId = row.DepartmentId });
            rows.Add(new SirdJointDualDegreeStudentsStatisticsBatchRow(
                row.ReportMasterKey,
                row.DataSource,
                row.UniversityKey,
                row.CollegeName,
                row.DepartmentId,
                row.DepartmentName,
                row.EducationSystemId,
                row.Area,
                row.CooperationName,
                row.CooperationEnglishName,
                row.Degree,
                "Female",
                row.NativeFemaleCount,
                row.OppositeFemaleCount,
                row.TotalNativeFemaleCount,
                row.TotalOppositeFemaleCount) { IscedId = row.DepartmentId, ExternalDepartmentId = row.DepartmentId });
        }

        return new SirdJointDualDegreeStudentsStatisticsBatch(
            rows,
            input.UniversityResolutionMode,
            input.EducationSystemResolutionMode,
            input.ReportMasterResolutionMode);
    }

    ErrorCollection<SirdJointDualDegreeStudentsStatisticsBatch> IStage<SirdJointDualDegreeStudentsStatisticsBusinessRulesResult, ErrorCollection<SirdJointDualDegreeStudentsStatisticsBatch>>.Execute(
        SirdJointDualDegreeStudentsStatisticsBusinessRulesResult input)
        => SirdJointDualDegreeStudentsStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private SirdJointDualDegreeStudentsStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class SirdJointDualDegreeStudentsStatisticsPrepareWriteStage(
    SirdJointDualDegreeStudentsStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<SirdJointDualDegreeStudentsStatisticsBatch, SirdJointDualDegreeStudentsStatisticsWritePlan>
{
    private const string TableName = "SIRD_JOINT_DUAL_DEGREE_STUDENTS_STATISTICS";

    public SirdJointDualDegreeStudentsStatisticsWritePlan Execute(
        SirdJointDualDegreeStudentsStatisticsPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new SirdJointDualDegreeStudentsStatisticsWritePlanRow(
            RptSeq: index,
            TemporaryJointDualKey: $"DRYRUN-SIRD-JOINTDUAL-{index + 1:000000}",
            JointDualSerialKey: 1,
            ReportMasterKey: row.ReportMasterKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            CollegeName: row.CollegeName,
            IscedId: row.IscedId,
            ExternalDepartmentId: row.ExternalDepartmentId,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            SystemId: row.SystemId,
            Area: row.Area,
            CooperationName: row.CooperationName,
            CooperationEnglishName: row.CooperationEnglishName,
            Degree: row.Degree,
            Gender: row.Gender,
            NativeCount: row.NativeCount,
            OppositeCount: row.OppositeCount,
            TotalNativeCount: row.TotalNativeCount,
            TotalOppositeCount: row.TotalOppositeCount,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new SirdJointDualDegreeStudentsStatisticsWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            input.Batch.EducationSystemResolutionMode,
            input.Batch.ReportMasterResolutionMode,
            rows);
    }

    ErrorCollection<SirdJointDualDegreeStudentsStatisticsWritePlan> IStage<SirdJointDualDegreeStudentsStatisticsBatch, ErrorCollection<SirdJointDualDegreeStudentsStatisticsWritePlan>>.Execute(
        SirdJointDualDegreeStudentsStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return SirdJointDualDegreeStudentsStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new SirdJointDualDegreeStudentsStatisticsPrepareWriteInput(
                input,
                pipelineContext.Request.Target == SirdJointDualDegreeStudentsStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private SirdJointDualDegreeStudentsStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdJointDualDegreeStudentsStatisticsCommitStage(
    ISirdJointDualDegreeStudentsStatisticsPersistence persistence,
    SirdJointDualDegreeStudentsStatisticsSeedPipelineContext? context = null)
    : ICommitStage<SirdJointDualDegreeStudentsStatisticsWritePlan, SirdJointDualDegreeStudentsStatisticsCommitResult>
{
    public SirdJointDualDegreeStudentsStatisticsCommitResult Execute(
        SirdJointDualDegreeStudentsStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<SirdJointDualDegreeStudentsStatisticsCommitResult> IStage<SirdJointDualDegreeStudentsStatisticsWritePlan, ErrorCollection<SirdJointDualDegreeStudentsStatisticsCommitResult>>.Execute(
        SirdJointDualDegreeStudentsStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return SirdJointDualDegreeStudentsStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new SirdJointDualDegreeStudentsStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private SirdJointDualDegreeStudentsStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class SirdJointDualDegreeStudentsStatisticsProjectResultStage(
    SirdJointDualDegreeStudentsStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<SirdJointDualDegreeStudentsStatisticsCommitResult, SirdJointDualDegreeStudentsStatisticsImportOutcome>
{
    public SirdJointDualDegreeStudentsStatisticsImportOutcome Execute(
        SirdJointDualDegreeStudentsStatisticsProjectResultInput input)
        => Project(input);

    private static SirdJointDualDegreeStudentsStatisticsImportOutcome Project(
        SirdJointDualDegreeStudentsStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    SirdJointDualDegreeStudentsStatisticsImportOutcome IStage<SirdJointDualDegreeStudentsStatisticsCommitResult, SirdJointDualDegreeStudentsStatisticsImportOutcome>.Execute(
        SirdJointDualDegreeStudentsStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new SirdJointDualDegreeStudentsStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private SirdJointDualDegreeStudentsStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record SirdJointDualDegreeStudentsStatisticsBusinessRulesResult(
    IReadOnlyList<SirdJointDualDegreeStudentsStatisticsRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    string ReportMasterResolutionMode);

public sealed record SirdJointDualDegreeStudentsStatisticsPrepareWriteInput(
    SirdJointDualDegreeStudentsStatisticsBatch Batch,
    bool DryRun);

public sealed record SirdJointDualDegreeStudentsStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<SirdJointDualDegreeStudentsStatisticsStageTrace> StageTraces,
    SirdJointDualDegreeStudentsStatisticsCommitResult CommitResult);
