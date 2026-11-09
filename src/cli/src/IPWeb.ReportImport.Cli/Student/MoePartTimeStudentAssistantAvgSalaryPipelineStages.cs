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
public sealed class MoePartTimeStudentAssistantAvgSalaryReadSourceStage(
    MoePartTimeStudentAssistantAvgSalaryWorksheetReader reader,
    MoePartTimeStudentAssistantAvgSalarySeedPipelineContext? context = null)
    : IReadSourceStage<MoePartTimeStudentAssistantAvgSalaryImportRequest, MoePartTimeStudentAssistantAvgSalarySourceWorkbook>
{
    public MoePartTimeStudentAssistantAvgSalarySourceWorkbook Execute(MoePartTimeStudentAssistantAvgSalaryImportRequest input) => reader.Read(input);

    ErrorCollection<MoePartTimeStudentAssistantAvgSalarySourceWorkbook> IStage<MoePartTimeStudentAssistantAvgSalaryImportRequest, ErrorCollection<MoePartTimeStudentAssistantAvgSalarySourceWorkbook>>.Execute(MoePartTimeStudentAssistantAvgSalaryImportRequest input)
        => MoePartTimeStudentAssistantAvgSalarySeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private MoePartTimeStudentAssistantAvgSalarySeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class MoePartTimeStudentAssistantAvgSalaryValidateStage(MoePartTimeStudentAssistantAvgSalarySeedPipelineContext? context = null)
    : IValidateStage<MoePartTimeStudentAssistantAvgSalarySourceWorkbook, MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook>
{
    public MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook Execute(MoePartTimeStudentAssistantAvgSalarySourceWorkbook input)
    {
        var issues = new List<MoePartTimeStudentAssistantAvgSalaryValidationIssue>();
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
            throw new MoePartTimeStudentAssistantAvgSalaryImportException(issues);
        }

        return new MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook(
            input,
            MoePartTimeStudentAssistantAvgSalaryHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook> IStage<MoePartTimeStudentAssistantAvgSalarySourceWorkbook, ErrorCollection<MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook>>.Execute(MoePartTimeStudentAssistantAvgSalarySourceWorkbook input)
        => MoePartTimeStudentAssistantAvgSalarySeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private MoePartTimeStudentAssistantAvgSalarySeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed partial class MoePartTimeStudentAssistantAvgSalaryApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    MoePartTimeStudentAssistantAvgSalarySeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook, MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult>
{
    public MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult Execute(MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook input)
    {
        var rows = new List<MoePartTimeStudentAssistantAvgSalaryRuledRow>();
        var issues = new List<MoePartTimeStudentAssistantAvgSalaryValidationIssue>();
        var dataSource = InferDataSource(input.Source.FilePath);

        foreach (var row in input.Source.Rows)
        {
            try
            {
                var cells = row.Cells.ToArray();
                if (dataSource == "HEDB")
                {
                    foreach (var (field, index) in input.HeaderMap)
                    {
                        if (!(field.ToString().EndsWith("Count", StringComparison.Ordinal))) continue;
                        var original = index < cells.Length ? cells[index] : "";
                        if (int.TryParse(original.Replace(",", "", StringComparison.Ordinal).Trim(), NumberStyles.Integer | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out _)) continue;
                        var warning = new NumericZeroWarning("InvalidCountZeroed", input.Source.FilePath, input.Source.SheetName,
                            row.RowNumber, field.ToString(), original, 0, input.Source.Headers.ToArray(), row.Cells.ToArray());
                        context?.Warnings.Add(warning);
                        if (index >= cells.Length) Array.Resize(ref cells, index + 1);
                        cells[index] = "0";
                    }
                }
                var raw = ReadRawRow(row with { Cells = cells }, input.HeaderMap);
                var year = ParseYear(raw.Year, raw.SourceRowNumber);
                var universityId = NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    throw new MoePartTimeStudentAssistantAvgSalaryImportException(
                    [
                        new("UniversityLookupNotFound", $"Cannot resolve university key for '{universityId}'.", raw.SourceRowNumber, MoePartTimeStudentAssistantAvgSalaryField.UniversityId.ToString()),
                    ]);
                }

                var workingMonth = NormalizeWorkingMonth(raw.WorkingMonth, raw.SourceRowNumber);
                var counts = new System.Collections.ObjectModel.ReadOnlyDictionary<MoePartTimeStudentAssistantAvgSalaryField, int>(new Dictionary<MoePartTimeStudentAssistantAvgSalaryField, int>
                {
                    [MoePartTimeStudentAssistantAvgSalaryField.AwardBelow3000Count] = ParseCountOrZero(raw.AwardBelow3000Count, raw.SourceRowNumber, MoePartTimeStudentAssistantAvgSalaryField.AwardBelow3000Count),
                    [MoePartTimeStudentAssistantAvgSalaryField.Award3001To6000Count] = ParseCountOrZero(raw.Award3001To6000Count, raw.SourceRowNumber, MoePartTimeStudentAssistantAvgSalaryField.Award3001To6000Count),
                    [MoePartTimeStudentAssistantAvgSalaryField.Award6001To9000Count] = ParseCountOrZero(raw.Award6001To9000Count, raw.SourceRowNumber, MoePartTimeStudentAssistantAvgSalaryField.Award6001To9000Count),
                    [MoePartTimeStudentAssistantAvgSalaryField.Award9001ToHalfBaseCount] = ParseCountOrZero(raw.Award9001ToHalfBaseCount, raw.SourceRowNumber, MoePartTimeStudentAssistantAvgSalaryField.Award9001ToHalfBaseCount),
                    [MoePartTimeStudentAssistantAvgSalaryField.AwardHalfBaseToBaseCount] = ParseCountOrZero(raw.AwardHalfBaseToBaseCount, raw.SourceRowNumber, MoePartTimeStudentAssistantAvgSalaryField.AwardHalfBaseToBaseCount),
                    [MoePartTimeStudentAssistantAvgSalaryField.AwardBaseAndAboveCount] = ParseCountOrZero(raw.AwardBaseAndAboveCount, raw.SourceRowNumber, MoePartTimeStudentAssistantAvgSalaryField.AwardBaseAndAboveCount),
                    [MoePartTimeStudentAssistantAvgSalaryField.LaborBelow3000Count] = ParseCountOrZero(raw.LaborBelow3000Count, raw.SourceRowNumber, MoePartTimeStudentAssistantAvgSalaryField.LaborBelow3000Count),
                    [MoePartTimeStudentAssistantAvgSalaryField.Labor3001To6000Count] = ParseCountOrZero(raw.Labor3001To6000Count, raw.SourceRowNumber, MoePartTimeStudentAssistantAvgSalaryField.Labor3001To6000Count),
                    [MoePartTimeStudentAssistantAvgSalaryField.Labor6001To9000Count] = ParseCountOrZero(raw.Labor6001To9000Count, raw.SourceRowNumber, MoePartTimeStudentAssistantAvgSalaryField.Labor6001To9000Count),
                    [MoePartTimeStudentAssistantAvgSalaryField.Labor9001ToHalfBaseCount] = ParseCountOrZero(raw.Labor9001ToHalfBaseCount, raw.SourceRowNumber, MoePartTimeStudentAssistantAvgSalaryField.Labor9001ToHalfBaseCount),
                    [MoePartTimeStudentAssistantAvgSalaryField.LaborHalfBaseToBaseCount] = ParseCountOrZero(raw.LaborHalfBaseToBaseCount, raw.SourceRowNumber, MoePartTimeStudentAssistantAvgSalaryField.LaborHalfBaseToBaseCount),
                    [MoePartTimeStudentAssistantAvgSalaryField.LaborBaseAndAboveCount] = ParseCountOrZero(raw.LaborBaseAndAboveCount, raw.SourceRowNumber, MoePartTimeStudentAssistantAvgSalaryField.LaborBaseAndAboveCount),
                });
                rows.Add(new MoePartTimeStudentAssistantAvgSalaryRuledRow(raw.SourceRowNumber, year, dataSource, universityId, universityKey, workingMonth, counts));
            }
            catch (MoePartTimeStudentAssistantAvgSalaryImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new MoePartTimeStudentAssistantAvgSalaryValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            throw new MoePartTimeStudentAssistantAvgSalaryImportException(issues);
        }

        return new MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private static int ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) && value >= 0)
        {
            return value;
        }

        throw new MoePartTimeStudentAssistantAvgSalaryImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, MoePartTimeStudentAssistantAvgSalaryField.Year.ToString()),
        ]);
    }

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new MoePartTimeStudentAssistantAvgSalaryImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, MoePartTimeStudentAssistantAvgSalaryField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static string NormalizeWorkingMonth(string rawValue, int rowNumber)
    {
        var normalized = Regex.Replace(rawValue.Trim(), @"\s+", string.Empty);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new MoePartTimeStudentAssistantAvgSalaryImportException(
            [
                new("MissingWorkingMonth", "Working month is required.", rowNumber, MoePartTimeStudentAssistantAvgSalaryField.WorkingMonth.ToString()),
            ]);
        }

        var match = WorkingMonthPattern().Match(normalized);
        if (!match.Success ||
            !int.TryParse(match.Groups[1].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var month) ||
            month < 1 ||
            month > 12)
        {
            throw new MoePartTimeStudentAssistantAvgSalaryImportException(
            [
                new("InvalidWorkingMonth", $"Invalid working month '{rawValue}'.", rowNumber, MoePartTimeStudentAssistantAvgSalaryField.WorkingMonth.ToString()),
            ]);
        }

        return month == 12 ? "12個月內" : $"{month}個月";
    }

    private static int ParseCountOrZero(string rawValue, int rowNumber, MoePartTimeStudentAssistantAvgSalaryField field)
    {
        if (string.IsNullOrWhiteSpace(rawValue) ||
            string.Equals(rawValue.Trim(), "NULL", StringComparison.OrdinalIgnoreCase))
        {
            return 0;
        }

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

        throw new MoePartTimeStudentAssistantAvgSalaryImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static string InferDataSource(string filePath)
    {
        var normalized = Path.GetFullPath(filePath).Trim();
        if (normalized.Contains("高教", StringComparison.OrdinalIgnoreCase))
        {
            return "HEDB";
        }

        if (normalized.Contains("技職", StringComparison.OrdinalIgnoreCase) ||
            normalized.Contains("技專", StringComparison.OrdinalIgnoreCase))
        {
            return "TVEDB";
        }

        throw new MoePartTimeStudentAssistantAvgSalaryImportException(
        [
            new("UnsupportedDataSource", $"Cannot infer data source from '{filePath}'.", null, null),
        ]);
    }

    [GeneratedRegex(@"^([0-9]{1,2})個月(?:內)?$", RegexOptions.CultureInvariant)]
    private static partial Regex WorkingMonthPattern();

    private static MoePartTimeStudentAssistantAvgSalaryRawRow ReadRawRow(
        MoePartTimeStudentAssistantAvgSalaryWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantAvgSalaryField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, MoePartTimeStudentAssistantAvgSalaryField.Year),
            GetRequired(row, map, MoePartTimeStudentAssistantAvgSalaryField.UniversityId),
            GetRequired(row, map, MoePartTimeStudentAssistantAvgSalaryField.WorkingMonth),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.AwardBelow3000Count),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.Award3001To6000Count),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.Award6001To9000Count),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.Award9001ToHalfBaseCount),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.AwardHalfBaseToBaseCount),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.AwardBaseAndAboveCount),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.LaborBelow3000Count),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.Labor3001To6000Count),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.Labor6001To9000Count),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.Labor9001ToHalfBaseCount),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.LaborHalfBaseToBaseCount),
            GetValue(row, map, MoePartTimeStudentAssistantAvgSalaryField.LaborBaseAndAboveCount));

    private static string GetRequired(
        MoePartTimeStudentAssistantAvgSalaryWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantAvgSalaryField, int> map,
        MoePartTimeStudentAssistantAvgSalaryField field)
    {
        var value = GetValue(row, map, field);
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new MoePartTimeStudentAssistantAvgSalaryImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string GetValue(
        MoePartTimeStudentAssistantAvgSalaryWorksheetRow row,
        IReadOnlyDictionary<MoePartTimeStudentAssistantAvgSalaryField, int> map,
        MoePartTimeStudentAssistantAvgSalaryField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index].Trim()
            : string.Empty;

    ErrorCollection<MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult> IStage<MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook, ErrorCollection<MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult>>.Execute(MoePartTimeStudentAssistantAvgSalaryValidatedSourceWorkbook input)
        => MoePartTimeStudentAssistantAvgSalarySeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private MoePartTimeStudentAssistantAvgSalarySeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class MoePartTimeStudentAssistantAvgSalaryShapeTargetStage(MoePartTimeStudentAssistantAvgSalarySeedPipelineContext? context = null)
    : IShapeTargetStage<MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult, MoePartTimeStudentAssistantAvgSalaryBatch>
{
    private const string AwardAssistantType = "獎助生";
    private const string LaborAssistantType = "勞僱型學生兼任助理";
    private const string Below3000SalaryType = "3000";
    private const string Salary3001To6000Type = "6000";
    private const string Salary6001To9000Type = "9000";
    private const string Salary9001ToHalfBaseType = "9000-half";
    private const string SalaryHalfBaseToBaseType = "half-base";
    private const string SalaryBaseAndAboveType = "base";

    public MoePartTimeStudentAssistantAvgSalaryBatch Execute(MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult input)
    {
        var rows = new List<MoePartTimeStudentAssistantAvgSalaryRow>();
        foreach (var row in input.Rows)
        {
            rows.Add(new MoePartTimeStudentAssistantAvgSalaryRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, row.WorkingMonth, AwardAssistantType, Below3000SalaryType, row.Counts[MoePartTimeStudentAssistantAvgSalaryField.AwardBelow3000Count]));
            rows.Add(new MoePartTimeStudentAssistantAvgSalaryRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, row.WorkingMonth, AwardAssistantType, Salary3001To6000Type, row.Counts[MoePartTimeStudentAssistantAvgSalaryField.Award3001To6000Count]));
            rows.Add(new MoePartTimeStudentAssistantAvgSalaryRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, row.WorkingMonth, AwardAssistantType, Salary6001To9000Type, row.Counts[MoePartTimeStudentAssistantAvgSalaryField.Award6001To9000Count]));
            rows.Add(new MoePartTimeStudentAssistantAvgSalaryRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, row.WorkingMonth, AwardAssistantType, Salary9001ToHalfBaseType, row.Counts[MoePartTimeStudentAssistantAvgSalaryField.Award9001ToHalfBaseCount]));
            rows.Add(new MoePartTimeStudentAssistantAvgSalaryRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, row.WorkingMonth, AwardAssistantType, SalaryHalfBaseToBaseType, row.Counts[MoePartTimeStudentAssistantAvgSalaryField.AwardHalfBaseToBaseCount]));
            rows.Add(new MoePartTimeStudentAssistantAvgSalaryRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, row.WorkingMonth, AwardAssistantType, SalaryBaseAndAboveType, row.Counts[MoePartTimeStudentAssistantAvgSalaryField.AwardBaseAndAboveCount]));
            rows.Add(new MoePartTimeStudentAssistantAvgSalaryRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, row.WorkingMonth, LaborAssistantType, Below3000SalaryType, row.Counts[MoePartTimeStudentAssistantAvgSalaryField.LaborBelow3000Count]));
            rows.Add(new MoePartTimeStudentAssistantAvgSalaryRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, row.WorkingMonth, LaborAssistantType, Salary3001To6000Type, row.Counts[MoePartTimeStudentAssistantAvgSalaryField.Labor3001To6000Count]));
            rows.Add(new MoePartTimeStudentAssistantAvgSalaryRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, row.WorkingMonth, LaborAssistantType, Salary6001To9000Type, row.Counts[MoePartTimeStudentAssistantAvgSalaryField.Labor6001To9000Count]));
            rows.Add(new MoePartTimeStudentAssistantAvgSalaryRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, row.WorkingMonth, LaborAssistantType, Salary9001ToHalfBaseType, row.Counts[MoePartTimeStudentAssistantAvgSalaryField.Labor9001ToHalfBaseCount]));
            rows.Add(new MoePartTimeStudentAssistantAvgSalaryRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, row.WorkingMonth, LaborAssistantType, SalaryHalfBaseToBaseType, row.Counts[MoePartTimeStudentAssistantAvgSalaryField.LaborHalfBaseToBaseCount]));
            rows.Add(new MoePartTimeStudentAssistantAvgSalaryRow(row.SourceRowNumber, row.Year, row.DataSource, row.UniversityId, row.UniversityKey, row.WorkingMonth, LaborAssistantType, SalaryBaseAndAboveType, row.Counts[MoePartTimeStudentAssistantAvgSalaryField.LaborBaseAndAboveCount]));
        }

        return new(rows, input.UniversityResolutionMode);
    }


    ErrorCollection<MoePartTimeStudentAssistantAvgSalaryBatch> IStage<MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult, ErrorCollection<MoePartTimeStudentAssistantAvgSalaryBatch>>.Execute(MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult input)
        => MoePartTimeStudentAssistantAvgSalarySeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private MoePartTimeStudentAssistantAvgSalarySeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class MoePartTimeStudentAssistantAvgSalaryPrepareWriteStage(MoePartTimeStudentAssistantAvgSalarySeedPipelineContext? context = null)
    : IPrepareWriteStage<MoePartTimeStudentAssistantAvgSalaryBatch, MoePartTimeStudentAssistantAvgSalaryWritePlan>
{
    private const string TableName = "MOE_PART_TIME_STUDENT_ASSISTANT_AVG_SALARY";

    public MoePartTimeStudentAssistantAvgSalaryWritePlan Execute(MoePartTimeStudentAssistantAvgSalaryPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new MoePartTimeStudentAssistantAvgSalaryWritePlanRow(
            RptSeq: index,
            TemporaryAssistantImplementationKey: $"DRYRUN-MOE-PART-TIME-STUDENT-ASSISTANT-AVG-SALARY-{index + 1:000000}",
            AssistantImplementationSerialKey: 1,
            Year: row.Year,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            WorkingMonth: row.WorkingMonth,
            AssistantType: row.AssistantType,
            SalaryType: row.SalaryType,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1)).ToArray();

        return new MoePartTimeStudentAssistantAvgSalaryWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            rows) { Warnings = context?.Warnings.ToArray() ?? [] };
    }

    ErrorCollection<MoePartTimeStudentAssistantAvgSalaryWritePlan> IStage<MoePartTimeStudentAssistantAvgSalaryBatch, ErrorCollection<MoePartTimeStudentAssistantAvgSalaryWritePlan>>.Execute(MoePartTimeStudentAssistantAvgSalaryBatch input)
    {
        var pipelineContext = RequiredContext();
        return MoePartTimeStudentAssistantAvgSalarySeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new MoePartTimeStudentAssistantAvgSalaryPrepareWriteInput(input, pipelineContext.Request.Target == MoePartTimeStudentAssistantAvgSalaryPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private MoePartTimeStudentAssistantAvgSalarySeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class MoePartTimeStudentAssistantAvgSalaryCommitStage(
    IMoePartTimeStudentAssistantAvgSalaryPersistence persistence,
    MoePartTimeStudentAssistantAvgSalarySeedPipelineContext? context = null)
    : ICommitStage<MoePartTimeStudentAssistantAvgSalaryWritePlan, MoePartTimeStudentAssistantAvgSalaryCommitResult>
{
    public MoePartTimeStudentAssistantAvgSalaryCommitResult Execute(MoePartTimeStudentAssistantAvgSalaryCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<MoePartTimeStudentAssistantAvgSalaryCommitResult> IStage<MoePartTimeStudentAssistantAvgSalaryWritePlan, ErrorCollection<MoePartTimeStudentAssistantAvgSalaryCommitResult>>.Execute(MoePartTimeStudentAssistantAvgSalaryWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return MoePartTimeStudentAssistantAvgSalarySeedStageExecution.Execute(
            "Commit",
            Execute,
            new MoePartTimeStudentAssistantAvgSalaryCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private MoePartTimeStudentAssistantAvgSalarySeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class MoePartTimeStudentAssistantAvgSalaryProjectResultStage(MoePartTimeStudentAssistantAvgSalarySeedPipelineContext? context = null)
    : IProjectResultStage<MoePartTimeStudentAssistantAvgSalaryCommitResult, MoePartTimeStudentAssistantAvgSalaryImportOutcome>
{
    public MoePartTimeStudentAssistantAvgSalaryImportOutcome Execute(MoePartTimeStudentAssistantAvgSalaryProjectResultInput input)
        => Project(input);

    private static MoePartTimeStudentAssistantAvgSalaryImportOutcome Project(MoePartTimeStudentAssistantAvgSalaryProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    MoePartTimeStudentAssistantAvgSalaryImportOutcome IStage<MoePartTimeStudentAssistantAvgSalaryCommitResult, MoePartTimeStudentAssistantAvgSalaryImportOutcome>.Execute(MoePartTimeStudentAssistantAvgSalaryCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new MoePartTimeStudentAssistantAvgSalaryProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private MoePartTimeStudentAssistantAvgSalarySeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record MoePartTimeStudentAssistantAvgSalaryBusinessRulesResult(
    IReadOnlyList<MoePartTimeStudentAssistantAvgSalaryRuledRow> Rows,
    string UniversityResolutionMode);

public sealed record MoePartTimeStudentAssistantAvgSalaryPrepareWriteInput(
    MoePartTimeStudentAssistantAvgSalaryBatch Batch,
    bool DryRun);

public sealed record MoePartTimeStudentAssistantAvgSalaryProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<MoePartTimeStudentAssistantAvgSalaryStageTrace> StageTraces,
    MoePartTimeStudentAssistantAvgSalaryCommitResult CommitResult);
