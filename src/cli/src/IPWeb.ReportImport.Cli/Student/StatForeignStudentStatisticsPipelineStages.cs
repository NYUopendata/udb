using System.Globalization;
using IP.Report.Domain.Shared;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StatForeignStudentStatisticsReadSourceStage(
    StatForeignStudentStatisticsWorksheetReader reader,
    StatForeignStudentStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<StatForeignStudentStatisticsImportRequest, IReadOnlyList<StatForeignStudentStatisticsSourceWorkbook>>
{
    public IReadOnlyList<StatForeignStudentStatisticsSourceWorkbook> Execute(StatForeignStudentStatisticsImportRequest input) => reader.ReadAll(input);

    ErrorCollection<IReadOnlyList<StatForeignStudentStatisticsSourceWorkbook>> IStage<StatForeignStudentStatisticsImportRequest, ErrorCollection<IReadOnlyList<StatForeignStudentStatisticsSourceWorkbook>>>.Execute(StatForeignStudentStatisticsImportRequest input)
        => StatForeignStudentStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Sum(static sheet => sheet.Rows.Count),
            output => RequiredContext().SetSourceRowCount(output.Sum(static sheet => sheet.Rows.Count)));

    private StatForeignStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class StatForeignStudentStatisticsValidateStage(StatForeignStudentStatisticsSeedPipelineContext? context = null)
    : IValidateStage<IReadOnlyList<StatForeignStudentStatisticsSourceWorkbook>, IReadOnlyList<StatForeignStudentStatisticsValidatedSourceWorkbook>>
{
    public IReadOnlyList<StatForeignStudentStatisticsValidatedSourceWorkbook> Execute(IReadOnlyList<StatForeignStudentStatisticsSourceWorkbook> input)
    {
        var validated = new List<StatForeignStudentStatisticsValidatedSourceWorkbook>();
        var issues = new List<StatForeignStudentStatisticsValidationIssue>();
        foreach (var sheet in input)
        {
            try
            {
                validated.Add(ValidateSheet(sheet));
            }
            catch (StatForeignStudentStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
        }

        if (issues.Count > 0)
        {
            throw new StatForeignStudentStatisticsImportException(issues);
        }

        return validated;
    }

    private static StatForeignStudentStatisticsValidatedSourceWorkbook ValidateSheet(StatForeignStudentStatisticsSourceWorkbook input)
    {
        var issues = new List<StatForeignStudentStatisticsValidationIssue>();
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
            throw new StatForeignStudentStatisticsImportException(issues);
        }

        var headerMap = StatForeignStudentStatisticsHeaderMapBuilder.Build(input.Headers);
        var kind = DetermineSheetKind(input, headerMap);
        foreach (var row in input.Rows)
        {
            foreach (var field in StatForeignStudentStatisticsHeaderMapBuilder.CommonRequiredFields)
            {
                if (headerMap[field] < row.Cells.Count) continue;
                issues.Add(new("MissingRequiredHeader", $"Missing required header {field}.", row.RowNumber, field.ToString()));
                break;
            }
        }
        if (issues.Count > 0) throw new StatForeignStudentStatisticsImportException(issues);
        return new(input, headerMap, kind);
    }

    private static StatForeignStudentStatisticsSheetKind DetermineSheetKind(
        StatForeignStudentStatisticsSourceWorkbook workbook,
        IReadOnlyDictionary<StatForeignStudentStatisticsField, int> headerMap)
    {
        if (headerMap.ContainsKey(StatForeignStudentStatisticsField.ForeignPercent) ||
            headerMap.ContainsKey(StatForeignStudentStatisticsField.NormalTotal))
        {
            return StatForeignStudentStatisticsSheetKind.CurrentStudents;
        }

        if (headerMap.ContainsKey(StatForeignStudentStatisticsField.Grade))
        {
            return StatForeignStudentStatisticsSheetKind.StudentsByNationAndGrade;
        }

        if (headerMap.ContainsKey(StatForeignStudentStatisticsField.Nation))
        {
            return StatForeignStudentStatisticsSheetKind.GraduateStudentsByNation;
        }

        throw new StatForeignStudentStatisticsImportException(
        [
            new(
                "UnknownSheetKind",
                $"Unable to determine sheet kind for worksheet '{workbook.SheetName}'.",
                null,
                null),
        ]);
    }

    ErrorCollection<IReadOnlyList<StatForeignStudentStatisticsValidatedSourceWorkbook>> IStage<IReadOnlyList<StatForeignStudentStatisticsSourceWorkbook>, ErrorCollection<IReadOnlyList<StatForeignStudentStatisticsValidatedSourceWorkbook>>>.Execute(IReadOnlyList<StatForeignStudentStatisticsSourceWorkbook> input)
        => StatForeignStudentStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Sum(static sheet => sheet.Rows.Count),
            static output => output.Sum(static sheet => sheet.Source.Rows.Count));

    private StatForeignStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StatForeignStudentStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IStatForeignStudentStatisticsRptMstKeyResolver reportMasterKeyResolver,
    StatForeignStudentStatisticsSeedPipelineContext? context = null)
    : IApplyBusinessRulesStage<IReadOnlyList<StatForeignStudentStatisticsValidatedSourceWorkbook>, StatForeignStudentStatisticsBusinessRulesResult>
{
    public StatForeignStudentStatisticsBusinessRulesResult Execute(IReadOnlyList<StatForeignStudentStatisticsValidatedSourceWorkbook> input)
    {
        var rows = new List<StatForeignStudentStatisticsRuledRow>();
        var issues = new List<StatForeignStudentStatisticsValidationIssue>();
        foreach (var sheet in input)
        foreach (var source in sheet.Source.Rows)
        {
            try
            {
                rows.Add(ApplyRowRules(BuildRawRow(sheet, source), sheet.SheetKind));
            }
            catch (StatForeignStudentStatisticsImportException ex) { issues.AddRange(ex.Issues); }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new StatForeignStudentStatisticsValidationIssue(
                    issue.Code, issue.Message, issue.SourceRowNumber, issue.Field)));
            }
        }
        if (issues.Count > 0) throw new StatForeignStudentStatisticsImportException(issues);
        return new(rows, universityKeyResolver.Mode);
    }

    private StatForeignStudentStatisticsRuledRow ApplyRowRules(
        StatForeignStudentStatisticsRawRow raw, StatForeignStudentStatisticsSheetKind kind)
    {
        var common = ResolveCommonValues(raw, universityKeyResolver.Resolve, reportMasterKeyResolver.Resolve);
        var normalTotal = kind == StatForeignStudentStatisticsSheetKind.CurrentStudents
            ? ParseOptionalCount(raw.NormalTotal, raw.SourceRowNumber, StatForeignStudentStatisticsField.NormalTotal)
            : null;
        var summary = ParseCounts(raw.Total, raw.Male, raw.Female, raw.SourceRowNumber,
            StatForeignStudentStatisticsField.Total, StatForeignStudentStatisticsField.Male, StatForeignStudentStatisticsField.Female,
            requiredGender: kind == StatForeignStudentStatisticsSheetKind.CurrentStudents);
        return new(kind, common, normalTotal, summary,
            ParseCounts(raw.Foreign, raw.ForeignMale, raw.ForeignFemale, raw.SourceRowNumber,
                StatForeignStudentStatisticsField.Foreign, StatForeignStudentStatisticsField.ForeignMale, StatForeignStudentStatisticsField.ForeignFemale),
            ParseCounts(raw.Overseas, raw.OverseasMale, raw.OverseasFemale, raw.SourceRowNumber,
                StatForeignStudentStatisticsField.Overseas, StatForeignStudentStatisticsField.OverseasMale, StatForeignStudentStatisticsField.OverseasFemale),
            ParseCounts(raw.Hk, raw.HkMale, raw.HkFemale, raw.SourceRowNumber,
                StatForeignStudentStatisticsField.Hk, StatForeignStudentStatisticsField.HkMale, StatForeignStudentStatisticsField.HkFemale),
            ParseCounts(raw.China, raw.ChinaMale, raw.ChinaFemale, raw.SourceRowNumber,
                StatForeignStudentStatisticsField.China, StatForeignStudentStatisticsField.ChinaMale, StatForeignStudentStatisticsField.ChinaFemale));
    }

    private static StatForeignStudentStatisticsCounts ParseCounts(
        string? totalValue, string? maleValue, string? femaleValue, int rowNumber,
        StatForeignStudentStatisticsField totalField, StatForeignStudentStatisticsField maleField,
        StatForeignStudentStatisticsField femaleField, bool requiredGender = false)
    {
        var total = ParseOptionalCount(totalValue, rowNumber, totalField);
        var male = requiredGender
            ? ParseCount(maleValue, rowNumber, maleField)
            : ParseOptionalCount(maleValue, rowNumber, maleField);
        var female = requiredGender
            ? ParseCount(femaleValue, rowNumber, femaleField)
            : ParseOptionalCount(femaleValue, rowNumber, femaleField);
        if (male is not null && female is not null)
            EnsureTotalMatches(total, male.Value, female.Value, rowNumber, totalField);
        return new(total, male, female);
    }

    private static StatForeignStudentStatisticsRawRow BuildRawRow(
        StatForeignStudentStatisticsValidatedSourceWorkbook validatedWorkbook,
        StatForeignStudentStatisticsWorksheetRow worksheetRow)
        => new(
            worksheetRow.RowNumber,
            GetRequiredCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.Year),
            GetRequiredCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.UniversityId),
            GetRequiredCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.DepartmentId),
            GetRequiredCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.DepartmentName),
            GetRequiredCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.Dns),
            GetRequiredCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.Level),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.Nation),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.AreaName),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.Admission),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.Class),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.Grade),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.Total),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.Male),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.Female),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.ForeignPercent),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.NormalTotal),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.Foreign),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.ForeignMale),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.ForeignFemale),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.Overseas),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.OverseasMale),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.OverseasFemale),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.Hk),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.HkMale),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.HkFemale),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.China),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.ChinaMale),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.ChinaFemale),
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.Semester));

    private static ForeignStudentCommonValues ResolveCommonValues(
        StatForeignStudentStatisticsRawRow rawRow,
        Func<string, int, string> universityKeyResolver,
        Func<string, string, int, string> reportMasterKeyResolver)
    {
        var year = ParseYear(rawRow.Year, rawRow.SourceRowNumber);
        var semester = ParseSemester(rawRow.Semester, rawRow.SourceRowNumber);
        var universityId = NormalizeUniversityId(rawRow.UniversityId, rawRow.SourceRowNumber);
        var departmentId = NormalizeRequiredText(
            rawRow.DepartmentId,
            rawRow.SourceRowNumber,
            StatForeignStudentStatisticsField.DepartmentId);
        var departmentName = NormalizeRequiredText(
            rawRow.DepartmentName,
            rawRow.SourceRowNumber,
            StatForeignStudentStatisticsField.DepartmentName);
        var dns = NormalizeRequiredText(
            rawRow.Dns,
            rawRow.SourceRowNumber,
            StatForeignStudentStatisticsField.Dns);
        var level = NormalizeRequiredText(
            rawRow.Level,
            rawRow.SourceRowNumber,
            StatForeignStudentStatisticsField.Level);

        return new ForeignStudentCommonValues(
            rawRow.SourceRowNumber,
            year,
            semester,
            DefaultDataSource,
            universityId,
            ResolveUniversityKey(universityId, rawRow.SourceRowNumber, universityKeyResolver),
            reportMasterKeyResolver(year, semester, rawRow.SourceRowNumber),
            departmentId,
            departmentName,
            level,
            dns,
            ParseNation(rawRow.Nation, rawRow.SourceRowNumber),
            NormalizeOptionalText(
                rawRow.AreaName,
                rawRow.SourceRowNumber,
                StatForeignStudentStatisticsField.AreaName,
                DefaultAreaName),
            NormalizeOptionalText(
                rawRow.Admission,
                rawRow.SourceRowNumber,
                StatForeignStudentStatisticsField.Admission,
                DefaultAdmission),
            string.IsNullOrWhiteSpace(rawRow.Class)
                ? null
                : NormalizeRequiredText(
                    rawRow.Class,
                    rawRow.SourceRowNumber,
                    StatForeignStudentStatisticsField.Class),
            ParseOptionalPercent(
                rawRow.ForeignPercent,
                rawRow.SourceRowNumber,
                StatForeignStudentStatisticsField.ForeignPercent),
            ParseGrade(rawRow.Grade, rawRow.SourceRowNumber));
    }

    private static string ResolveUniversityKey(
        string universityId,
        int sourceRowNumber,
        Func<string, int, string> universityKeyResolver)
    {
        var universityKey = universityKeyResolver(universityId, sourceRowNumber);
        if (!string.IsNullOrWhiteSpace(universityKey))
        {
            return universityKey;
        }

        throw new StatForeignStudentStatisticsImportException(
        [
            new("UniversityKeyNotFound", $"Cannot resolve university key for '{universityId}'.", sourceRowNumber, StatForeignStudentStatisticsField.UniversityId.ToString()),
        ]);
    }

    private static string GetRequiredCell(
        StatForeignStudentStatisticsValidatedSourceWorkbook validatedWorkbook,
        StatForeignStudentStatisticsWorksheetRow row,
        StatForeignStudentStatisticsField field)
        => row.Cells[validatedWorkbook.HeaderMap[field]];

    private static string? GetOptionalCell(
        StatForeignStudentStatisticsValidatedSourceWorkbook validatedWorkbook,
        StatForeignStudentStatisticsWorksheetRow row,
        StatForeignStudentStatisticsField field)
        => validatedWorkbook.HeaderMap.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index]
            : null;


    private const string DefaultDataSource = "STAT";
    private const string DefaultSemester = "1";
    private const string DefaultAreaName = "-";
    private const string DefaultNation = "-";
    private const string DefaultAdmission = "-";
    private const string DefaultGrade = "-";

    /// <summary>
    /// Legacy parity: the source 學期 column wins when present (1/2 or 上/下). Current STAT sources have no
    /// 學期 column, in which case the historical default semester 1 is kept.
    /// </summary>
    internal static string ParseSemester(string? rawValue, int rowNumber)
    {
        var normalized = rawValue?.Trim() ?? "";
        return normalized switch
        {
            "" => DefaultSemester,
            "1" or "上" => "1",
            "2" or "下" => "2",
            _ => throw new StatForeignStudentStatisticsImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'; expected 1, 2, 上 or 下.", rowNumber, StatForeignStudentStatisticsField.Semester.ToString()),
            ]),
        };
    }

    private static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new StatForeignStudentStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, StatForeignStudentStatisticsField.Year.ToString()),
        ]);
    }

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatForeignStudentStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, StatForeignStudentStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static string NormalizeRequiredText(
        string rawValue,
        int rowNumber,
        StatForeignStudentStatisticsField field)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatForeignStudentStatisticsImportException(
            [
                new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
            ]);
        }


        return normalized;
    }

    private static string NormalizeOptionalText(
        string? rawValue,
        int rowNumber,
        StatForeignStudentStatisticsField field,
        string defaultValue)
    {
        if (string.IsNullOrWhiteSpace(rawValue))
        {
            return defaultValue;
        }

        return NormalizeRequiredText(rawValue, rowNumber, field);
    }

    private static int ParseCount(string? rawValue, int rowNumber, StatForeignStudentStatisticsField field)
    {
        var normalized = NormalizeNumericText(rawValue);
        if (int.TryParse(
                normalized,
                NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign | NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var value))
        {
            return value;
        }

        if (decimal.TryParse(
                normalized,
                NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign | NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out var decimalValue) &&
            decimalValue >= int.MinValue &&
            decimalValue <= int.MaxValue &&
            decimal.Truncate(decimalValue) == decimalValue)
        {
            return decimal.ToInt32(decimalValue);
        }

        throw new StatForeignStudentStatisticsImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static int? ParseOptionalCount(string? rawValue, int rowNumber, StatForeignStudentStatisticsField field)
        => IsMissingValue(rawValue)
            ? null
            : ParseCount(rawValue, rowNumber, field);

    private static decimal ParseOptionalPercent(string? rawValue, int rowNumber, StatForeignStudentStatisticsField field)
    {
        if (IsMissingValue(rawValue))
        {
            return 0m;
        }

        var normalized = NormalizeNumericText(rawValue);
        if (decimal.TryParse(
                normalized,
                NumberStyles.Float | NumberStyles.AllowThousands,
                CultureInfo.InvariantCulture,
                out var value))
        {
            return value;
        }

        throw new StatForeignStudentStatisticsImportException(
        [
            new("InvalidPercent", $"Invalid percent '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static string ParseNation(string? rawValue, int rowNumber)
        => NormalizeOptionalText(rawValue, rowNumber, StatForeignStudentStatisticsField.Nation, DefaultNation);

    private static string ParseGrade(string? rawValue, int rowNumber, string defaultValue = DefaultGrade)
        => NormalizeOptionalText(rawValue, rowNumber, StatForeignStudentStatisticsField.Grade, defaultValue);

    private static void EnsureTotalMatches(int? total, int male, int female, int rowNumber, StatForeignStudentStatisticsField field)
    {
        if (total is null || total.Value == (long)male + female)
        {
            return;
        }

        throw new StatForeignStudentStatisticsImportException(
        [
            new("TotalMismatch", $"Total {total.Value} does not equal male + female {(long)male + female}.", rowNumber, field.ToString()),
        ]);
    }

    private static string NormalizeNumericText(string? rawValue)
        => rawValue?
               .Replace(",", string.Empty, StringComparison.Ordinal)
               .Replace("%", string.Empty, StringComparison.Ordinal)
               .Trim()
           ?? string.Empty;

    private static bool IsMissingValue(string? rawValue)
        => string.IsNullOrWhiteSpace(rawValue) ||
           string.Equals(rawValue.Trim(), "-", StringComparison.Ordinal) ||
           string.Equals(rawValue.Trim(), "--", StringComparison.Ordinal);

    ErrorCollection<StatForeignStudentStatisticsBusinessRulesResult> IStage<IReadOnlyList<StatForeignStudentStatisticsValidatedSourceWorkbook>, ErrorCollection<StatForeignStudentStatisticsBusinessRulesResult>>.Execute(IReadOnlyList<StatForeignStudentStatisticsValidatedSourceWorkbook> input)
        => StatForeignStudentStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Sum(static sheet => sheet.Source.Rows.Count),
            static output => output.Rows.Count);

    private StatForeignStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class StatForeignStudentStatisticsShapeTargetStage(StatForeignStudentStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<StatForeignStudentStatisticsBusinessRulesResult, StatForeignStudentStatisticsBatch>
{
    public StatForeignStudentStatisticsBatch Execute(StatForeignStudentStatisticsBusinessRulesResult input)
    {
        var rows = new List<StatForeignStudentStatisticsRow>();
        foreach (var row in input.Rows)
        {
            var current = row.SheetKind == StatForeignStudentStatisticsSheetKind.CurrentStudents;
            var graduate = row.SheetKind == StatForeignStudentStatisticsSheetKind.GraduateStudentsByNation;
            var common = current ? row.Common with { Grade = "-", ForeignPercent = QuantizePercent(row.Common) }
                : row.Common with { ForeignPercent = 0m, Grade = graduate ? "G" : row.Common.Grade };
            ValidateTargetCapacity(common);
            var dataType = current ? "PERCENTAGE" : "NATION";
            if (current && row.NormalTotal is int normalTotal)
                rows.Add(CreateRow(common, dataType, "NormalTotal", "-", normalTotal));
            if (!graduate) AppendIdentityRows(rows, common, dataType, "ForeignTotal", row.Summary, false);
            AppendIdentityRows(rows, common, dataType, "Foreign", row.Foreign, current);
            AppendIdentityRows(rows, common, dataType, "Overseas", row.Overseas, current);
            AppendIdentityRows(rows, common, dataType, "Hk", row.Hk, current);
            AppendIdentityRows(rows, common, dataType, "China", row.China, current);
        }
        return new(rows, input.UniversityResolutionMode);
    }

    private static decimal QuantizePercent(ForeignStudentCommonValues common)
    {
        var rounded = decimal.Round(common.ForeignPercent, 2, MidpointRounding.AwayFromZero);
        if (rounded is >= -99999999.99m and <= 99999999.99m) return rounded;
        throw new StatForeignStudentStatisticsImportException(
        [
            new("InvalidPercent", "Foreign percent exceeds decimal(10,2) capacity.", common.SourceRowNumber, nameof(common.ForeignPercent)),
        ]);
    }

    private static void ValidateTargetCapacity(ForeignStudentCommonValues common)
    {
        EnsureLength(common.ReportMasterKey, 12, nameof(common.ReportMasterKey), common.SourceRowNumber);
        EnsureLength(common.DataSource, 12, nameof(common.DataSource), common.SourceRowNumber);
        EnsureLength(common.UniversityKey, 12, nameof(common.UniversityKey), common.SourceRowNumber);
        EnsureLength(common.DepartmentId, 12, nameof(common.DepartmentId), common.SourceRowNumber);
        EnsureLength(common.DepartmentName, 100, nameof(common.DepartmentName), common.SourceRowNumber);
        EnsureLength(common.Level, 12, nameof(common.Level), common.SourceRowNumber);
        EnsureLength(common.Dns, 12, nameof(common.Dns), common.SourceRowNumber);
        EnsureLength(common.Nation, 12, nameof(common.Nation), common.SourceRowNumber);
        EnsureLength(common.AreaName, 50, nameof(common.AreaName), common.SourceRowNumber);
        EnsureLength(common.Admission, 12, nameof(common.Admission), common.SourceRowNumber);
        EnsureLength(common.Class, 100, nameof(common.Class), common.SourceRowNumber);
        EnsureLength(common.Grade, 3, nameof(common.Grade), common.SourceRowNumber);
    }

    private static void EnsureLength(string? value, int limit, string field, int sourceRowNumber)
    {
        if (value is null || value.Length <= limit) return;
        throw new StatForeignStudentStatisticsImportException(
        [
            new("FieldTooLong", $"Value '{value}' exceeds max length {limit}.", sourceRowNumber, field),
        ]);
    }

    private static void AppendIdentityRows(ICollection<StatForeignStudentStatisticsRow> rows,
        ForeignStudentCommonValues common, string dataType, string identity, StatForeignStudentStatisticsCounts counts, bool includeTotal)
    {
        if (includeTotal && counts.Total is int total) rows.Add(CreateRow(common, dataType, identity, "-", total));
        if (counts.Male is int male) rows.Add(CreateRow(common, dataType, identity, "Male", male));
        if (counts.Female is int female) rows.Add(CreateRow(common, dataType, identity, "Female", female));
    }

    private static StatForeignStudentStatisticsRow CreateRow(
        ForeignStudentCommonValues common,
        string dataType,
        string identityStatus,
        string gender,
        int count)
        => new(
            common.SourceRowNumber,
            common.Year,
            common.Semester,
            common.DataSource,
            common.UniversityId,
            common.UniversityKey,
            common.ReportMasterKey,
            common.DepartmentId,
            common.DepartmentName,
            common.Level,
            common.Dns,
            common.Nation,
            common.AreaName,
            identityStatus,
            common.Admission,
            common.Class,
            common.ForeignPercent,
            common.Grade,
            gender,
            count,
            dataType);


    ErrorCollection<StatForeignStudentStatisticsBatch> IStage<StatForeignStudentStatisticsBusinessRulesResult, ErrorCollection<StatForeignStudentStatisticsBatch>>.Execute(StatForeignStudentStatisticsBusinessRulesResult input)
        => StatForeignStudentStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private StatForeignStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class StatForeignStudentStatisticsPrepareWriteStage(StatForeignStudentStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<StatForeignStudentStatisticsBatch, StatForeignStudentStatisticsWritePlan>
{
    public StatForeignStudentStatisticsWritePlan Execute(
        StatForeignStudentStatisticsPrepareWriteInput input)
    {
        var currentSequence = 0;
        var writeRows = input.Batch.Rows
            .Select(row =>
            {
                var seq = currentSequence++;
                return new StatForeignStudentStatisticsWritePlanRow(
                    seq,
                    $"FS{seq + 1:0000000000}",
                    1,
                    row.ReportMasterKey,
                    row.DataSource,
                    row.UniversityKey,
                    row.DepartmentId,
                    row.DepartmentName,
                    row.Level,
                    row.Dns,
                    row.Nation,
                    row.AreaName,
                    row.IdentityStatus,
                    row.Admission,
                    row.Class,
                    row.ForeignPercent,
                    row.Grade,
                    row.Gender,
                    row.Count,
                    "Y",
                    "N",
                    "Robot",
                    1,
                    row.DataType);
            })
            .ToArray();

        return new StatForeignStudentStatisticsWritePlan(
            "STAT_FOREIGN_STUDENT_STATISTICS",
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            writeRows);
    }


    ErrorCollection<StatForeignStudentStatisticsWritePlan> IStage<StatForeignStudentStatisticsBatch, ErrorCollection<StatForeignStudentStatisticsWritePlan>>.Execute(StatForeignStudentStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return StatForeignStudentStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new StatForeignStudentStatisticsPrepareWriteInput(
                input,
                pipelineContext.Request.Target == StatForeignStudentStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private StatForeignStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatForeignStudentStatisticsCommitStage(
    IStatForeignStudentStatisticsPersistence persistence,
    StatForeignStudentStatisticsSeedPipelineContext? context = null)
    : ICommitStage<StatForeignStudentStatisticsWritePlan, StatForeignStudentStatisticsCommitResult>
{
    public StatForeignStudentStatisticsCommitResult Execute(StatForeignStudentStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<StatForeignStudentStatisticsCommitResult> IStage<StatForeignStudentStatisticsWritePlan, ErrorCollection<StatForeignStudentStatisticsCommitResult>>.Execute(StatForeignStudentStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return StatForeignStudentStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new StatForeignStudentStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private StatForeignStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class StatForeignStudentStatisticsProjectResultStage(StatForeignStudentStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<StatForeignStudentStatisticsCommitResult, StatForeignStudentStatisticsImportOutcome>
{
    public StatForeignStudentStatisticsImportOutcome Execute(StatForeignStudentStatisticsProjectResultInput input)
        => Project(input);

    private static StatForeignStudentStatisticsImportOutcome Project(StatForeignStudentStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence);

    StatForeignStudentStatisticsImportOutcome IStage<StatForeignStudentStatisticsCommitResult, StatForeignStudentStatisticsImportOutcome>.Execute(StatForeignStudentStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new StatForeignStudentStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private StatForeignStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record StatForeignStudentStatisticsBusinessRulesResult(
    IReadOnlyList<StatForeignStudentStatisticsRuledRow> Rows,
    string UniversityResolutionMode);

public sealed record StatForeignStudentStatisticsPrepareWriteInput(
    StatForeignStudentStatisticsBatch Batch,
    bool DryRun);

public sealed record StatForeignStudentStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StatForeignStudentStatisticsStageTrace> StageTraces,
    StatForeignStudentStatisticsCommitResult CommitResult);

public sealed record ForeignStudentCommonValues(
        int SourceRowNumber,
        string Year,
        string Semester,
        string DataSource,
        string UniversityId,
        string UniversityKey,
        string ReportMasterKey,
        string DepartmentId,
        string DepartmentName,
        string Level,
        string Dns,
        string Nation,
        string AreaName,
        string Admission,
        string? Class,
        decimal ForeignPercent,
        string Grade);

public sealed record StatForeignStudentStatisticsCounts(int? Total, int? Male, int? Female);

public sealed record StatForeignStudentStatisticsRuledRow(
    StatForeignStudentStatisticsSheetKind SheetKind,
    ForeignStudentCommonValues Common,
    int? NormalTotal,
    StatForeignStudentStatisticsCounts Summary,
    StatForeignStudentStatisticsCounts Foreign,
    StatForeignStudentStatisticsCounts Overseas,
    StatForeignStudentStatisticsCounts Hk,
    StatForeignStudentStatisticsCounts China);
