using System.Text;
using IP.Report.Domain.Shared;
using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

[Stage("ReadSource", StageBoundary.Effect)]
public sealed class StatDropOutStudentStatisticsReadSourceStage(
    StatDropOutStudentStatisticsWorksheetReader reader,
    StatDropOutStudentStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<StatDropOutStudentStatisticsImportRequest, StatDropOutStudentStatisticsSourceWorkbook>
{
    public StatDropOutStudentStatisticsSourceWorkbook Execute(StatDropOutStudentStatisticsImportRequest input)
        => reader.Read(input);

    ErrorCollection<StatDropOutStudentStatisticsSourceWorkbook> IStage<StatDropOutStudentStatisticsImportRequest, ErrorCollection<StatDropOutStudentStatisticsSourceWorkbook>>.Execute(StatDropOutStudentStatisticsImportRequest input)
        => StatDropOutStudentStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private StatDropOutStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class StatDropOutStudentStatisticsValidateStage(
    StatDropOutStudentStatisticsSeedPipelineContext? context = null)
    : IValidateStage<StatDropOutStudentStatisticsSourceWorkbook, StatDropOutStudentStatisticsValidatedSourceWorkbook>
{
    public StatDropOutStudentStatisticsValidatedSourceWorkbook Execute(StatDropOutStudentStatisticsSourceWorkbook input)
    {
        var issues = new List<StatDropOutStudentStatisticsValidationIssue>();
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
            throw new StatDropOutStudentStatisticsImportException(issues);
        }

        return new StatDropOutStudentStatisticsValidatedSourceWorkbook(
            input,
            StatDropOutStudentStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<StatDropOutStudentStatisticsValidatedSourceWorkbook> IStage<StatDropOutStudentStatisticsSourceWorkbook, ErrorCollection<StatDropOutStudentStatisticsValidatedSourceWorkbook>>.Execute(StatDropOutStudentStatisticsSourceWorkbook input)
        => StatDropOutStudentStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private StatDropOutStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StatDropOutStudentStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IStatDropOutStudentStatisticsPeriodKeyResolver periodKeyResolver,
    StatDropOutStudentStatisticsSeedPipelineContext? context = null,
    IStatStudentEducationSystemResolver? educationSystemResolver = null)
    : IApplyBusinessRulesStage<StatDropOutStudentStatisticsValidatedSourceWorkbook, StatDropOutStudentStatisticsBusinessRulesResult>
{
    private static readonly StatDropOutStudentStatisticsField[] StudentInitiatedReasonFields =
    [
        StatDropOutStudentStatisticsField.SelfExpectation,
        StatDropOutStudentStatisticsField.SelfPregnant,
        StatDropOutStudentStatisticsField.SelfParental,
        StatDropOutStudentStatisticsField.SelfInjuries,
        StatDropOutStudentStatisticsField.SelfEconomy,
        StatDropOutStudentStatisticsField.SelfWork,
        StatDropOutStudentStatisticsField.SelfOther,
    ];

    private static readonly StatDropOutStudentStatisticsField[] UniversityOrderedReasonFields =
    [
        StatDropOutStudentStatisticsField.OrderedStudies,
        StatDropOutStudentStatisticsField.OrderedConduct,
        StatDropOutStudentStatisticsField.OrderedOverdue,
        StatDropOutStudentStatisticsField.OrderedResumed,
        StatDropOutStudentStatisticsField.OrderedOther,
    ];

    public StatDropOutStudentStatisticsBusinessRulesResult Execute(StatDropOutStudentStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<StatDropOutStudentStatisticsRuledRow>();
        var issues = new List<StatDropOutStudentStatisticsValidationIssue>();
        var diagnostics = new List<StatDropOutStudentStatisticsDiagnostic>();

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
                    diagnostics.Add(new("UniversityNotFoundSkipped", raw.SourceRowNumber, "UniversityId",
                        $"學校代碼 {universityId} 查無有效學校（ACTIVE 且非舊校），本列未匯入。"));
                    continue;
                }

                var measureCounts = ParseMeasures(raw);
                EnsureDropOutTotalMatches(
                    measureCounts[StatDropOutStudentStatisticsField.DropOutTotal],
                    measureCounts[StatDropOutStudentStatisticsField.StudentInitiatedSubtotal],
                    measureCounts[StatDropOutStudentStatisticsField.UniversityOrderedSubtotal],
                    raw.SourceRowNumber);
                EnsureStudentInitiatedSubtotalMatches(
                    measureCounts[StatDropOutStudentStatisticsField.StudentInitiatedSubtotal],
                    StudentInitiatedReasonFields.Select(field => measureCounts[field]).ToArray(),
                    raw.SourceRowNumber);
                EnsureUniversityOrderedSubtotalMatches(
                    measureCounts[StatDropOutStudentStatisticsField.UniversityOrderedSubtotal],
                    UniversityOrderedReasonFields.Select(field => measureCounts[field]).ToArray(),
                    raw.SourceRowNumber);

                var periodKey = periodKeyResolver.Resolve(year, semester, raw.SourceRowNumber);
                var departmentId = NormalizeDepartmentId(raw.DepartmentId, raw.SourceRowNumber);
                var departmentName = NormalizeDepartmentName(raw.DepartmentName, raw.SourceRowNumber);
                var (resolvedDns, resolvedLevel) = StatStudentEducationSystemResolverSupport.ResolveDimensions(
                    educationSystemResolver, raw.Dns, raw.Level, raw.EducationSystemName, raw.SourceRowNumber);
                var dns = NormalizeDns(resolvedDns, raw.SourceRowNumber);
                var level = NormalizeLevel(resolvedLevel, raw.SourceRowNumber);
                var @class = NormalizeClass(raw.Class, raw.SourceRowNumber);
                var gender = ParseGender(raw.Gender, raw.SourceRowNumber);

                rows.Add(new StatDropOutStudentStatisticsRuledRow(
                    raw.SourceRowNumber, year, semester, universityId, universityKey,
                    departmentId, departmentName, level, dns, gender, @class, periodKey,
                    new System.Collections.ObjectModel.ReadOnlyDictionary<StatDropOutStudentStatisticsField, int>(measureCounts)));
            }
            catch (StatDropOutStudentStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new StatDropOutStudentStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
            catch (StatStudentEducationSystemResolutionException ex)
            {
                issues.Add(new(ex.Code, ex.Message, ex.SourceRowNumber, ex.Field));
            }
        }

        if (issues.Count > 0)
        {
            throw new StatDropOutStudentStatisticsImportException(issues);
        }

        return new StatDropOutStudentStatisticsBusinessRulesResult(
            rows,
            universityKeyResolver.Mode,
            context?.Request.DataSource ?? "STAT",
            Diagnostics: diagnostics);
    }

    private static Dictionary<StatDropOutStudentStatisticsField, int> ParseMeasures(StatDropOutStudentStatisticsRawRow raw)
        => new()
        {
            [StatDropOutStudentStatisticsField.StudentTotal] = ParseCount(raw.StudentTotal, raw.SourceRowNumber, StatDropOutStudentStatisticsField.StudentTotal),
            [StatDropOutStudentStatisticsField.DropOutTotal] = ParseCount(raw.DropOutTotal, raw.SourceRowNumber, StatDropOutStudentStatisticsField.DropOutTotal),
            [StatDropOutStudentStatisticsField.StudentInitiatedSubtotal] = ParseCount(raw.StudentInitiatedSubtotal, raw.SourceRowNumber, StatDropOutStudentStatisticsField.StudentInitiatedSubtotal),
            [StatDropOutStudentStatisticsField.SelfExpectation] = ParseCount(raw.SelfExpectation, raw.SourceRowNumber, StatDropOutStudentStatisticsField.SelfExpectation),
            [StatDropOutStudentStatisticsField.SelfPregnant] = ParseCount(raw.SelfPregnant, raw.SourceRowNumber, StatDropOutStudentStatisticsField.SelfPregnant),
            [StatDropOutStudentStatisticsField.SelfParental] = ParseCount(raw.SelfParental, raw.SourceRowNumber, StatDropOutStudentStatisticsField.SelfParental),
            [StatDropOutStudentStatisticsField.SelfInjuries] = ParseCount(raw.SelfInjuries, raw.SourceRowNumber, StatDropOutStudentStatisticsField.SelfInjuries),
            [StatDropOutStudentStatisticsField.SelfEconomy] = ParseCount(raw.SelfEconomy, raw.SourceRowNumber, StatDropOutStudentStatisticsField.SelfEconomy),
            [StatDropOutStudentStatisticsField.SelfWork] = ParseCount(raw.SelfWork, raw.SourceRowNumber, StatDropOutStudentStatisticsField.SelfWork),
            [StatDropOutStudentStatisticsField.SelfOther] = ParseCount(raw.SelfOther, raw.SourceRowNumber, StatDropOutStudentStatisticsField.SelfOther),
            [StatDropOutStudentStatisticsField.UniversityOrderedSubtotal] = ParseCount(raw.UniversityOrderedSubtotal, raw.SourceRowNumber, StatDropOutStudentStatisticsField.UniversityOrderedSubtotal),
            [StatDropOutStudentStatisticsField.OrderedStudies] = ParseCount(raw.OrderedStudies, raw.SourceRowNumber, StatDropOutStudentStatisticsField.OrderedStudies),
            [StatDropOutStudentStatisticsField.OrderedConduct] = ParseCount(raw.OrderedConduct, raw.SourceRowNumber, StatDropOutStudentStatisticsField.OrderedConduct),
            [StatDropOutStudentStatisticsField.OrderedOverdue] = ParseCount(raw.OrderedOverdue, raw.SourceRowNumber, StatDropOutStudentStatisticsField.OrderedOverdue),
            [StatDropOutStudentStatisticsField.OrderedResumed] = ParseCount(raw.OrderedResumed, raw.SourceRowNumber, StatDropOutStudentStatisticsField.OrderedResumed),
            [StatDropOutStudentStatisticsField.OrderedOther] = ParseCount(raw.OrderedOther, raw.SourceRowNumber, StatDropOutStudentStatisticsField.OrderedOther),
        };

    private static StatDropOutStudentStatisticsRawRow ReadRawRow(
        StatDropOutStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatDropOutStudentStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, StatDropOutStudentStatisticsField.Year),
            GetRequired(row, map, StatDropOutStudentStatisticsField.Semester),
            GetRequired(row, map, StatDropOutStudentStatisticsField.UniversityId),
            GetRequired(row, map, StatDropOutStudentStatisticsField.DepartmentId),
            GetRequired(row, map, StatDropOutStudentStatisticsField.DepartmentName),
            GetOptional(row, map, StatDropOutStudentStatisticsField.Dns),
            GetOptional(row, map, StatDropOutStudentStatisticsField.Level),
            GetOptional(row, map, StatDropOutStudentStatisticsField.Class),
            GetRequired(row, map, StatDropOutStudentStatisticsField.Gender),
            GetRequired(row, map, StatDropOutStudentStatisticsField.StudentTotal),
            GetRequired(row, map, StatDropOutStudentStatisticsField.DropOutTotal),
            GetRequired(row, map, StatDropOutStudentStatisticsField.StudentInitiatedSubtotal),
            GetRequired(row, map, StatDropOutStudentStatisticsField.SelfExpectation),
            GetRequired(row, map, StatDropOutStudentStatisticsField.SelfPregnant),
            GetRequired(row, map, StatDropOutStudentStatisticsField.SelfParental),
            GetRequired(row, map, StatDropOutStudentStatisticsField.SelfInjuries),
            GetRequired(row, map, StatDropOutStudentStatisticsField.SelfEconomy),
            GetRequired(row, map, StatDropOutStudentStatisticsField.SelfWork),
            GetRequired(row, map, StatDropOutStudentStatisticsField.SelfOther),
            GetRequired(row, map, StatDropOutStudentStatisticsField.UniversityOrderedSubtotal),
            GetRequired(row, map, StatDropOutStudentStatisticsField.OrderedStudies),
            GetRequired(row, map, StatDropOutStudentStatisticsField.OrderedConduct),
            GetRequired(row, map, StatDropOutStudentStatisticsField.OrderedOverdue),
            GetRequired(row, map, StatDropOutStudentStatisticsField.OrderedResumed),
            GetRequired(row, map, StatDropOutStudentStatisticsField.OrderedOther),
            GetOptional(row, map, StatDropOutStudentStatisticsField.EducationSystemName));

    private static string GetRequired(
        StatDropOutStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatDropOutStudentStatisticsField, int> map,
        StatDropOutStudentStatisticsField field)
    {
        var value = map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new StatDropOutStudentStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string? GetOptional(
        StatDropOutStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatDropOutStudentStatisticsField, int> map,
        StatDropOutStudentStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    ErrorCollection<StatDropOutStudentStatisticsBusinessRulesResult> IStage<StatDropOutStudentStatisticsValidatedSourceWorkbook, ErrorCollection<StatDropOutStudentStatisticsBusinessRulesResult>>.Execute(StatDropOutStudentStatisticsValidatedSourceWorkbook input)
        => StatDropOutStudentStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private StatDropOutStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");




    private static string ParseYear(string value, int sourceRowNumber)
    {
        var trimmed = value.Trim();
        if (trimmed.Length == 3 && trimmed.All(char.IsDigit))
        {
            return trimmed;
        }

        throw ValidationError(
            "InvalidYear",
            $"Invalid year '{value}'.",
            sourceRowNumber,
            StatDropOutStudentStatisticsField.Year);
    }

    private static string ParseSemester(string value, int sourceRowNumber)
    {
        var trimmed = value.Trim();
        if (trimmed is "1" or "2")
        {
            return trimmed;
        }

        throw ValidationError(
            "InvalidSemester",
            $"學14 drop-out statistics only supports semester '1' or '2', but got '{value}'.",
            sourceRowNumber,
            StatDropOutStudentStatisticsField.Semester);
    }

    private static string NormalizeUniversityId(string value, int sourceRowNumber)
    {
        var normalized = value.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return UniversityCode.FromText(normalized);
        }

        throw ValidationError(
            "InvalidUniversityId",
            $"Invalid university id '{value}'.",
            sourceRowNumber,
            StatDropOutStudentStatisticsField.UniversityId);
    }

    private static string NormalizeDepartmentId(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatDropOutStudentStatisticsField.DepartmentId, maxLength: 12);

    private static string NormalizeDepartmentName(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatDropOutStudentStatisticsField.DepartmentName, maxLength: 100)
            .Normalize(NormalizationForm.FormKC);

    private static string NormalizeDns(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatDropOutStudentStatisticsField.Dns, maxLength: 12);

    private static string NormalizeLevel(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatDropOutStudentStatisticsField.Level, maxLength: 12);

    private static string? NormalizeClass(string? value, int sourceRowNumber)
    {
        var normalized = NormalizeOptionalText(value, sourceRowNumber, StatDropOutStudentStatisticsField.Class, maxLength: 200);
        return normalized?.Normalize(NormalizationForm.FormKC);
    }

    private static string ParseGender(string value, int sourceRowNumber)
    {
        var trimmed = value.Trim();
        return trimmed switch
        {
            "男" or "Male" => "Male",
            "女" or "Female" => "Female",
            _ when !string.IsNullOrWhiteSpace(trimmed) && trimmed.Length <= 40 => trimmed,
            _ => throw ValidationError(
                "InvalidGender",
                $"Invalid gender '{value}'.",
                sourceRowNumber,
                StatDropOutStudentStatisticsField.Gender),
        };
    }

    private static int ParseCount(string value, int sourceRowNumber, StatDropOutStudentStatisticsField field)
    {
        var trimmed = value.Trim();
        if (int.TryParse(trimmed, out var parsed))
        {
            return parsed;
        }

        throw ValidationError(
            "InvalidCount",
            $"Invalid integer value '{value}' for {field}.",
            sourceRowNumber,
            field);
    }

    private static void EnsureDropOutTotalMatches(int dropOutTotal, int studentInitiatedSubtotal, int universityOrderedSubtotal, int sourceRowNumber)
    {
        var sum = (long)studentInitiatedSubtotal + universityOrderedSubtotal;
        if (dropOutTotal != sum)
        {
            throw ValidationError(
                "DropOutTotalMismatch",
                $"Drop-out total '{dropOutTotal}' does not match subtotal '{sum}'.",
                sourceRowNumber,
                StatDropOutStudentStatisticsField.DropOutTotal);
        }
    }

    private static void EnsureStudentInitiatedSubtotalMatches(int subtotal, IReadOnlyList<int> reasonCounts, int sourceRowNumber)
    {
        var sum = reasonCounts.Sum(static count => (long)count);
        if (subtotal != sum)
        {
            throw ValidationError(
                "StudentInitiatedSubtotalMismatch",
                $"Student-initiated subtotal '{subtotal}' does not match reason subtotal '{sum}'.",
                sourceRowNumber,
                StatDropOutStudentStatisticsField.StudentInitiatedSubtotal);
        }
    }

    private static void EnsureUniversityOrderedSubtotalMatches(int subtotal, IReadOnlyList<int> reasonCounts, int sourceRowNumber)
    {
        var sum = reasonCounts.Sum(static count => (long)count);
        if (subtotal != sum)
        {
            throw ValidationError(
                "UniversityOrderedSubtotalMismatch",
                $"University-ordered subtotal '{subtotal}' does not match reason subtotal '{sum}'.",
                sourceRowNumber,
                StatDropOutStudentStatisticsField.UniversityOrderedSubtotal);
        }
    }

    private static string NormalizeRequiredText(
        string value,
        int sourceRowNumber,
        StatDropOutStudentStatisticsField field,
        int maxLength)
    {
        var trimmed = value.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw ValidationError(
                "MissingCellValue",
                $"Missing required value for {field}.",
                sourceRowNumber,
                field);
        }

        if (trimmed.Length > maxLength)
        {
            throw ValidationError(
                "FieldTooLong",
                $"{field} exceeds max length {maxLength}.",
                sourceRowNumber,
                field);
        }

        return trimmed;
    }

    private static string? NormalizeOptionalText(
        string? value,
        int sourceRowNumber,
        StatDropOutStudentStatisticsField field,
        int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        if (trimmed.Length > maxLength)
        {
            throw ValidationError(
                "FieldTooLong",
                $"{field} exceeds max length {maxLength}.",
                sourceRowNumber,
                field);
        }

        return trimmed;
    }

    private static StatDropOutStudentStatisticsImportException ValidationError(
        string code,
        string message,
        int sourceRowNumber,
        StatDropOutStudentStatisticsField field)
        => new(
        [
            new(code, message, sourceRowNumber, field.ToString()),
        ]);

}

[Stage("ShapeTarget")]
public sealed class StatDropOutStudentStatisticsShapeTargetStage(
    StatDropOutStudentStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<StatDropOutStudentStatisticsBusinessRulesResult, StatDropOutStudentStatisticsBatch>
{
    private const string NormalIdentityStatus = "Normal";
    private const string DropOutIdentityStatus = "DropOut";
    private const string DefaultFactor = "-";
    private const string DefaultDropoutStatus = "-";
    private const string StudentInitiatedDropoutStatus = "StudentInitiatedSuspend";
    private const string UniversityOrderedDropoutStatus = "UniversityOrderedSuspend";

    private static readonly MeasureSpec[] PersistedMeasures =
    [
        new(StatDropOutStudentStatisticsField.StudentTotal, NormalIdentityStatus, DefaultDropoutStatus, DefaultFactor),
        new(StatDropOutStudentStatisticsField.SelfExpectation, DropOutIdentityStatus, StudentInitiatedDropoutStatus, "L001"),
        new(StatDropOutStudentStatisticsField.SelfPregnant, DropOutIdentityStatus, StudentInitiatedDropoutStatus, "L002"),
        new(StatDropOutStudentStatisticsField.SelfParental, DropOutIdentityStatus, StudentInitiatedDropoutStatus, "L003"),
        new(StatDropOutStudentStatisticsField.SelfInjuries, DropOutIdentityStatus, StudentInitiatedDropoutStatus, "L004"),
        new(StatDropOutStudentStatisticsField.SelfEconomy, DropOutIdentityStatus, StudentInitiatedDropoutStatus, "L005"),
        new(StatDropOutStudentStatisticsField.SelfWork, DropOutIdentityStatus, StudentInitiatedDropoutStatus, "L006"),
        new(StatDropOutStudentStatisticsField.SelfOther, DropOutIdentityStatus, StudentInitiatedDropoutStatus, "L007"),
        new(StatDropOutStudentStatisticsField.OrderedStudies, DropOutIdentityStatus, UniversityOrderedDropoutStatus, "L008"),
        new(StatDropOutStudentStatisticsField.OrderedConduct, DropOutIdentityStatus, UniversityOrderedDropoutStatus, "L009"),
        new(StatDropOutStudentStatisticsField.OrderedOverdue, DropOutIdentityStatus, UniversityOrderedDropoutStatus, "L010"),
        new(StatDropOutStudentStatisticsField.OrderedResumed, DropOutIdentityStatus, UniversityOrderedDropoutStatus, "L011"),
        new(StatDropOutStudentStatisticsField.OrderedOther, DropOutIdentityStatus, UniversityOrderedDropoutStatus, "L012"),
    ];


    public StatDropOutStudentStatisticsBatch Execute(StatDropOutStudentStatisticsBusinessRulesResult input)
    {
        var rows = input.Rows.SelectMany(raw => PersistedMeasures.Select(measure => new StatDropOutStudentStatisticsRow(
            raw.SourceRowNumber,
            raw.Year,
            raw.Semester,
            input.DataSource,
            raw.UniversityId,
            raw.UniversityKey,
            raw.DepartmentId,
            raw.DepartmentName,
            raw.Level,
            raw.Dns,
            raw.Gender,
            raw.Class,
            raw.PeriodKey,
            measure.Factor,
            measure.IdentityStatus,
            measure.DropoutStatus,
            raw.Measures[measure.Field]))).ToArray();
        var universityRows = rows
            .GroupBy(static row => new
            {
                row.PeriodKey,
                row.DataSource,
                row.UniversityKey,
                row.Level,
                row.Dns,
                row.Factor,
                row.IdentityStatus,
                row.Gender,
                row.DropoutStatus,
            })
            .OrderBy(static group => group.Key.PeriodKey, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.DataSource, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.UniversityKey, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Level, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Dns, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Factor, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.IdentityStatus, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Gender, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.DropoutStatus, StringComparer.Ordinal)
            .Select(group => new StatDropOutStudentStatisticsUniversityRow(
                PeriodKey: group.Key.PeriodKey,
                DataSource: group.Key.DataSource,
                UniversityKey: group.Key.UniversityKey,
                Level: group.Key.Level,
                Dns: group.Key.Dns,
                Factor: group.Key.Factor,
                IdentityStatus: group.Key.IdentityStatus,
                Gender: group.Key.Gender,
                DropoutStatus: group.Key.DropoutStatus,
                Count: CheckedSummaryCount(group.Sum(static row => (long)row.Count), group.First().SourceRowNumber)))
            .ToArray();
        return new(rows, universityRows, input.UniversityResolutionMode, input.Diagnostics);
    }

    private static int CheckedSummaryCount(long count, int sourceRowNumber)
    {
        if (count is < int.MinValue or > int.MaxValue)
            throw new StatDropOutStudentStatisticsImportException([new("SummaryCountOutOfRange", "University summary count exceeds the target Int32 range.", sourceRowNumber, "Count")]);
        return (int)count;
    }

    private sealed record MeasureSpec(
        StatDropOutStudentStatisticsField Field,
        string IdentityStatus,
        string DropoutStatus,
        string Factor);


    ErrorCollection<StatDropOutStudentStatisticsBatch> IStage<StatDropOutStudentStatisticsBusinessRulesResult, ErrorCollection<StatDropOutStudentStatisticsBatch>>.Execute(StatDropOutStudentStatisticsBusinessRulesResult input)
        => StatDropOutStudentStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count + output.UniversityRows.Count);

    private StatDropOutStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class StatDropOutStudentStatisticsPrepareWriteStage(
    StatDropOutStudentStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<StatDropOutStudentStatisticsBatch, StatDropOutStudentStatisticsWritePlan>
{
    private const string DetailTableName = "STAT_DROP_OUT_STUDENT_STATISTICS";
    private const string UniversityTableName = "STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS";

    public StatDropOutStudentStatisticsWritePlan Execute(StatDropOutStudentStatisticsPrepareWriteInput input)
    {
        var detailRows = input.Batch.Rows.Select((row, index) => new StatDropOutStudentStatisticsWritePlanDetailRow(
            RptSeq: index,
            TemporaryDropOutKey: $"DRYRUN-STAT-DROPOUT-DETAIL-{index + 1:000000}",
            DropOutSerialKey: 1,
            RptMstKey: row.PeriodKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            Level: row.Level,
            Dns: row.Dns,
            Factor: row.Factor,
            Gender: row.Gender,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1,
            Class: row.Class,
            IdentityStatus: row.IdentityStatus,
            DropoutStatus: row.DropoutStatus)).ToArray();

        var universityRows = input.Batch.UniversityRows
            .Select((row, index) => new StatDropOutStudentStatisticsWritePlanUniversityRow(
                RptSeq: index,
                TemporaryDropOutKey: $"DRYRUN-STAT-DROPOUT-UNIVERSITY-{index + 1:000000}",
                DropOutSerialKey: 1,
                RptMstKey: row.PeriodKey,
                DataSource: row.DataSource,
                UniversityKey: row.UniversityKey,
                Level: row.Level,
                Dns: row.Dns,
                Factor: row.Factor,
                IdentityStatus: row.IdentityStatus,
                Gender: row.Gender,
                DropoutStatus: row.DropoutStatus,
                Count: row.Count,
                HaveData: "Y",
                Active: "N",
                TransactionUserKey: "Robot",
                TransactionUserSerialKey: 1))
            .ToArray();

        return new StatDropOutStudentStatisticsWritePlan(
            DetailTableName,
            UniversityTableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            detailRows,
            universityRows,
            input.Batch.Diagnostics);
    }

    ErrorCollection<StatDropOutStudentStatisticsWritePlan> IStage<StatDropOutStudentStatisticsBatch, ErrorCollection<StatDropOutStudentStatisticsWritePlan>>.Execute(StatDropOutStudentStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return StatDropOutStudentStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new StatDropOutStudentStatisticsPrepareWriteInput(
                input,
                pipelineContext.Request.Target == StatDropOutStudentStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count + source.Batch.UniversityRows.Count,
            static output => output.DetailRows.Count + output.UniversityRows.Count);
    }

    private StatDropOutStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatDropOutStudentStatisticsCommitStage(
    IStatDropOutStudentStatisticsPersistence persistence,
    StatDropOutStudentStatisticsSeedPipelineContext? context = null)
    : ICommitStage<StatDropOutStudentStatisticsWritePlan, StatDropOutStudentStatisticsCommitResult>
{
    public StatDropOutStudentStatisticsCommitResult Execute(StatDropOutStudentStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<StatDropOutStudentStatisticsCommitResult> IStage<StatDropOutStudentStatisticsWritePlan, ErrorCollection<StatDropOutStudentStatisticsCommitResult>>.Execute(StatDropOutStudentStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return StatDropOutStudentStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new StatDropOutStudentStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.DetailRows.Count + source.WritePlan.UniversityRows.Count,
            static output => output.WritePlan.DetailRows.Count + output.WritePlan.UniversityRows.Count);
    }

    private StatDropOutStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class StatDropOutStudentStatisticsProjectResultStage(
    StatDropOutStudentStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<StatDropOutStudentStatisticsCommitResult, StatDropOutStudentStatisticsImportOutcome>
{
    public StatDropOutStudentStatisticsImportOutcome Execute(StatDropOutStudentStatisticsProjectResultInput input)
        => Project(input);

    private static StatDropOutStudentStatisticsImportOutcome Project(
        StatDropOutStudentStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.DetailTableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence,
            Diagnostics: input.CommitResult.WritePlan.Diagnostics ?? []);

    StatDropOutStudentStatisticsImportOutcome IStage<StatDropOutStudentStatisticsCommitResult, StatDropOutStudentStatisticsImportOutcome>.Execute(StatDropOutStudentStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new StatDropOutStudentStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess(
            "ProjectResult",
            input.WritePlan.DetailRows.Count + input.WritePlan.UniversityRows.Count,
            outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private StatDropOutStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record StatDropOutStudentStatisticsBusinessRulesResult(
    IReadOnlyList<StatDropOutStudentStatisticsRuledRow> Rows,
    string UniversityResolutionMode,
    string DataSource = "STAT",
    IReadOnlyList<StatDropOutStudentStatisticsDiagnostic>? Diagnostics = null);

public sealed record StatDropOutStudentStatisticsPrepareWriteInput(
    StatDropOutStudentStatisticsBatch Batch,
    bool DryRun);

public sealed record StatDropOutStudentStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StatDropOutStudentStatisticsStageTrace> StageTraces,
    StatDropOutStudentStatisticsCommitResult CommitResult);
