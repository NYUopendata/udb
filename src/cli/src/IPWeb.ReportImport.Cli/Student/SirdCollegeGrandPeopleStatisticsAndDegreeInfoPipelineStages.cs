using System.Text;
using System.Globalization;
using System.Text.RegularExpressions;
using IP.Report.Domain.Shared;
using IPWeb.AccountingImport.Contracts.Student;

using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;

namespace IPWeb.ReportImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoReadSourceStage(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetReader reader,
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext? context = null)
    : IReadSourceStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest, SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook>
{
    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook Execute(SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest input)
        => reader.Read(input);

    ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook> IStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest, ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook>>.Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest input)
        => SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidateStage(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext? context = null)
    : IValidateStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook, SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook>
{
    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook input)
    {
        var issues = new List<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue>();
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
            throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(issues);
        }

        return new SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook(
            input,
            SirdCollegeGrandPeopleStatisticsAndDegreeInfoHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook> IStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook, ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook>>.Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoSourceWorkbook input)
        => SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed partial class SirdCollegeGrandPeopleStatisticsAndDegreeInfoApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    ISirdCollegeGrandPeopleStatisticsAndDegreeInfoEduSystemResolver eduSystemResolver,
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook, SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult>
{
    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook input)
    {
        var rows = new List<SirdCollegeGrandPeopleStatisticsAndDegreeInfoRow>();
        var issues = new List<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue>();
        var diagnostics = new List<SirdCollegeGrandPeopleStatisticsAndDegreeInfoDiagnostic>();
        var firstRowByKey = new Dictionary<(string, string, string, string, string, string, string, string), int>();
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
                    throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.UniversityId.ToString()),
                    ]);
                }

                var resolvedSystem = eduSystemResolver.Resolve(raw.EducationSystemCode, raw.EducationSystemName, raw.SourceRowNumber);
                var candidate = new SirdCollegeGrandPeopleStatisticsAndDegreeInfoRow(
                    raw.SourceRowNumber,
                    year,
                    dataSource,
                    universityId,
                    universityKey,
                    NormalizeRequiredText(raw.CollegeName, raw.SourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.CollegeName),
                    NormalizeRequiredText(raw.DepartmentId, raw.SourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentId),
                    NormalizeRequiredText(raw.DepartmentName, raw.SourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentName).Normalize(NormalizationForm.FormKC),
                    resolvedSystem.Key,
                    NormalizeTextOrDash(raw.DepartmentGroup),
                    NormalizeTextOrDash(raw.DegreeChineseName).Normalize(NormalizationForm.FormKC),
                    NormalizeTextOrDash(raw.DegreeEnglishName).Normalize(NormalizationForm.FormKC),
                    NormalizeDegreeShortNameOrDash(raw.DegreeEnglishShortName),
                    ParseCount(raw.MaleCount, raw.SourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.MaleCount),
                    ParseCount(raw.FemaleCount, raw.SourceRowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.FemaleCount));
                // Legacy IsExist parity: the first row wins; later rows with the same eight-part key are excluded.
                var key = (candidate.UniversityKey, candidate.CollegeName, candidate.DepartmentId, candidate.DepartmentName,
                    candidate.EducationSystemId, candidate.DepartmentGroup, candidate.DegreeChineseName, candidate.DegreeEnglishName);
                if (firstRowByKey.TryGetValue(key, out var keptRow))
                {
                    diagnostics.Add(new("DuplicateRowExcluded", candidate.SourceRowNumber, "Row",
                        $"與第{keptRow}列重複（學校、學院、學系代碼、學系名稱、學制、分組、學位中英文名稱相同），本列不匯入，保留第{keptRow}列。"));
                    continue;
                }
                firstRowByKey.Add(key, candidate.SourceRowNumber);
                rows.Add(candidate);
            }
            catch (SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(issues);
        }

        return new SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult(
            rows,
            universityKeyResolver.Mode,
            eduSystemResolver.Mode,
            diagnostics);
    }


    private static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.Year.ToString()),
        ]);
    }

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField field)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
        ]);
    }

    private static string NormalizeTextOrDash(string rawValue)
        => string.IsNullOrWhiteSpace(rawValue)
            ? "-"
            : rawValue.Trim();

    private static string NormalizeDegreeShortNameOrDash(string rawValue)
    {
        var normalized = string.IsNullOrWhiteSpace(rawValue)
            ? string.Empty
            : WhiteSpacePattern().Replace(rawValue.Trim(), string.Empty);
        return string.IsNullOrWhiteSpace(normalized) ? "-" : normalized;
    }

    private static int ParseCount(string rawValue, int rowNumber, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField field)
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

        throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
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

        throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant)]
    private static partial Regex WhiteSpacePattern();

    private static SirdCollegeGrandPeopleStatisticsAndDegreeInfoRawRow ReadRawRow(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow row,
        IReadOnlyDictionary<SirdCollegeGrandPeopleStatisticsAndDegreeInfoField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.Year),
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.UniversityId),
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.CollegeName),
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentId),
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentName),
            GetValue(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.EducationSystemCode),
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.EducationSystemName),
            GetValue(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DepartmentGroup),
            GetValue(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DegreeChineseName),
            GetValue(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DegreeEnglishName),
            GetValue(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.DegreeEnglishShortName),
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.MaleCount),
            GetRequired(row, map, SirdCollegeGrandPeopleStatisticsAndDegreeInfoField.FemaleCount));

    private static string GetRequired(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow row,
        IReadOnlyDictionary<SirdCollegeGrandPeopleStatisticsAndDegreeInfoField, int> map,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField field)
    {
        var value = GetValue(row, map, field);
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string GetValue(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoWorksheetRow row,
        IReadOnlyDictionary<SirdCollegeGrandPeopleStatisticsAndDegreeInfoField, int> map,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index].Trim()
            : string.Empty;

    ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult> IStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook, ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult>>.Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoValidatedSourceWorkbook input)
        => SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoShapeTargetStage(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext? context = null)
    : IShapeTargetStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult, SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch>
{
    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch Execute(SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult input)
        => new(input.Rows, input.UniversityResolutionMode, input.EducationSystemResolutionMode, input.Diagnostics);

    ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch> IStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult, ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch>>.Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult input)
        => SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoPrepareWriteStage(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext? context = null)
    : IPrepareWriteStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch, SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan>
{
    private const string TableName = "SIRD_COLLEGE_GRAND_PEOPLE_STATISTICS_AND_DEGREE_INFO";

    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan Execute(SirdCollegeGrandPeopleStatisticsAndDegreeInfoPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlanRow(
            RptSeq: index,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            CollegeName: row.CollegeName,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            EducationSystemId: row.EducationSystemId,
            DepartmentGroup: row.DepartmentGroup,
            DegreeChineseName: row.DegreeChineseName,
            DegreeEnglishName: row.DegreeEnglishName,
            DegreeEnglishShortName: row.DegreeEnglishShortName,
            GraduationMaleCount: row.MaleCount,
            GraduationFemaleCount: row.FemaleCount,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            input.Batch.EducationSystemResolutionMode,
            rows,
            input.Batch.Diagnostics);
    }

    ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan> IStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch, ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan>>.Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch input)
    {
        var pipelineContext = RequiredContext();
        return SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new SirdCollegeGrandPeopleStatisticsAndDegreeInfoPrepareWriteInput(
                input,
                pipelineContext.Request.Target == SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitStage(
    ISirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence persistence,
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext? context = null)
    : ICommitStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan, SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult>
{
    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult Execute(SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult> IStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan, ErrorCollection<SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult>>.Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedStageExecution.Execute(
            "Commit",
            Execute,
            new SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class SirdCollegeGrandPeopleStatisticsAndDegreeInfoProjectResultStage(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext? context = null)
    : IProjectResultStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult, SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome>
{
    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome Execute(SirdCollegeGrandPeopleStatisticsAndDegreeInfoProjectResultInput input)
        => Project(input);

    private static SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome Project(SirdCollegeGrandPeopleStatisticsAndDegreeInfoProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence,
            Diagnostics: input.CommitResult.WritePlan.Diagnostics ?? []);

    SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome IStage<SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult, SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportOutcome>.Execute(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new SirdCollegeGrandPeopleStatisticsAndDegreeInfoProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private SirdCollegeGrandPeopleStatisticsAndDegreeInfoSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoBusinessRulesResult(
    IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoRow> Rows,
    string UniversityResolutionMode,
    string EducationSystemResolutionMode,
    IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoDiagnostic>? Diagnostics = null);

public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoPrepareWriteInput(
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoBatch Batch,
    bool DryRun);

public sealed record SirdCollegeGrandPeopleStatisticsAndDegreeInfoProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<SirdCollegeGrandPeopleStatisticsAndDegreeInfoStageTrace> StageTraces,
    SirdCollegeGrandPeopleStatisticsAndDegreeInfoCommitResult CommitResult);
