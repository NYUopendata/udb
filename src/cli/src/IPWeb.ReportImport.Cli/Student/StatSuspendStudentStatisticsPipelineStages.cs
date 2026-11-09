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
public sealed class StatSuspendStudentStatisticsReadSourceStage(
    StatSuspendStudentStatisticsWorksheetReader reader,
    StatSuspendStudentStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<StatSuspendStudentStatisticsImportRequest, StatSuspendStudentStatisticsSourceWorkbook>
{
    public StatSuspendStudentStatisticsSourceWorkbook Execute(StatSuspendStudentStatisticsImportRequest input)
        => reader.Read(input);

    ErrorCollection<StatSuspendStudentStatisticsSourceWorkbook> IStage<StatSuspendStudentStatisticsImportRequest, ErrorCollection<StatSuspendStudentStatisticsSourceWorkbook>>.Execute(StatSuspendStudentStatisticsImportRequest input)
        => StatSuspendStudentStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private StatSuspendStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class StatSuspendStudentStatisticsValidateStage(
    StatSuspendStudentStatisticsSeedPipelineContext? context = null)
    : IValidateStage<StatSuspendStudentStatisticsSourceWorkbook, StatSuspendStudentStatisticsValidatedSourceWorkbook>
{
    public StatSuspendStudentStatisticsValidatedSourceWorkbook Execute(StatSuspendStudentStatisticsSourceWorkbook input)
    {
        var issues = new List<StatSuspendStudentStatisticsValidationIssue>();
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
            throw new StatSuspendStudentStatisticsImportException(issues);
        }

        return new StatSuspendStudentStatisticsValidatedSourceWorkbook(
            input,
            StatSuspendStudentStatisticsHeaderMapBuilder.Build(input.Headers));
    }

    ErrorCollection<StatSuspendStudentStatisticsValidatedSourceWorkbook> IStage<StatSuspendStudentStatisticsSourceWorkbook, ErrorCollection<StatSuspendStudentStatisticsValidatedSourceWorkbook>>.Execute(StatSuspendStudentStatisticsSourceWorkbook input)
        => StatSuspendStudentStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private StatSuspendStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StatSuspendStudentStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IStatSuspendStudentStatisticsPeriodKeyResolver periodKeyResolver,
    StatSuspendStudentStatisticsSeedPipelineContext? context = null,
    IStatStudentEducationSystemResolver? educationSystemResolver = null)
    : IApplyBusinessRulesStage<StatSuspendStudentStatisticsValidatedSourceWorkbook, StatSuspendStudentStatisticsBusinessRulesResult>
{
    private static readonly StatSuspendStudentStatisticsField[] SuspendReasonFields =
    [
        StatSuspendStudentStatisticsField.SelfInjuries,
        StatSuspendStudentStatisticsField.SelfEconomy,
        StatSuspendStudentStatisticsField.SelfExpectation,
        StatSuspendStudentStatisticsField.SelfStudies,
        StatSuspendStudentStatisticsField.SelfWork,
        StatSuspendStudentStatisticsField.SelfPregnant,
        StatSuspendStudentStatisticsField.SelfParental,
        StatSuspendStudentStatisticsField.SelfConscript,
        StatSuspendStudentStatisticsField.SelfAbroad,
        StatSuspendStudentStatisticsField.SelfDissertation,
        StatSuspendStudentStatisticsField.SelfEnvironment,
        StatSuspendStudentStatisticsField.SelfFamily,
        StatSuspendStudentStatisticsField.SelfExam,
        StatSuspendStudentStatisticsField.SelfOther,
        StatSuspendStudentStatisticsField.OrderedViolate,
        StatSuspendStudentStatisticsField.OrderedOther,
    ];

    public StatSuspendStudentStatisticsBusinessRulesResult Execute(StatSuspendStudentStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<StatSuspendStudentStatisticsRuledRow>();
        var issues = new List<StatSuspendStudentStatisticsValidationIssue>();
        var diagnostics = new List<StatSuspendStudentStatisticsDiagnostic>();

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
                EnsureSuspendTotalMatches(
                    measureCounts[StatSuspendStudentStatisticsField.SuspendTotal],
                    SuspendReasonFields.Select(field => measureCounts[field]).ToArray(),
                    raw.SourceRowNumber);

                var periodKey = periodKeyResolver.Resolve(year, semester, raw.SourceRowNumber);
                var departmentId = NormalizeDepartmentId(raw.DepartmentId, raw.SourceRowNumber);
                var departmentName = NormalizeDepartmentName(raw.DepartmentName, raw.SourceRowNumber);
                var (resolvedDns, resolvedLevel) = StatStudentEducationSystemResolverSupport.ResolveDimensions(
                    educationSystemResolver, raw.Dns, raw.Level, raw.EducationSystemName, raw.SourceRowNumber);
                var dns = NormalizeDns(resolvedDns, raw.SourceRowNumber);
                var level = NormalizeLevel(resolvedLevel, raw.SourceRowNumber);
                var gender = ParseGender(raw.Gender, raw.SourceRowNumber);

                rows.Add(new StatSuspendStudentStatisticsRuledRow(
                    raw.SourceRowNumber, year, semester, universityId, universityKey,
                    departmentId, departmentName, level, dns, gender, null, periodKey,
                    new System.Collections.ObjectModel.ReadOnlyDictionary<StatSuspendStudentStatisticsField, int>(measureCounts)));
            }
            catch (StatSuspendStudentStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new StatSuspendStudentStatisticsValidationIssue(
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
            throw new StatSuspendStudentStatisticsImportException(issues);
        }

        return new StatSuspendStudentStatisticsBusinessRulesResult(
            rows,
            universityKeyResolver.Mode,
            context?.Request.DataSource ?? "STAT",
            Diagnostics: diagnostics);
    }

    private static Dictionary<StatSuspendStudentStatisticsField, int> ParseMeasures(StatSuspendStudentStatisticsRawRow raw)
        => new()
        {
            [StatSuspendStudentStatisticsField.StudentTotal] = ParseCount(raw.StudentTotal, raw.SourceRowNumber, StatSuspendStudentStatisticsField.StudentTotal),
            [StatSuspendStudentStatisticsField.SuspendTotal] = ParseCount(raw.SuspendTotal, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SuspendTotal),
            [StatSuspendStudentStatisticsField.SelfInjuries] = ParseCount(raw.SelfInjuries, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfInjuries),
            [StatSuspendStudentStatisticsField.SelfEconomy] = ParseCount(raw.SelfEconomy, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfEconomy),
            [StatSuspendStudentStatisticsField.SelfExpectation] = ParseCount(raw.SelfExpectation, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfExpectation),
            [StatSuspendStudentStatisticsField.SelfStudies] = ParseCount(raw.SelfStudies, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfStudies),
            [StatSuspendStudentStatisticsField.SelfWork] = ParseCount(raw.SelfWork, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfWork),
            [StatSuspendStudentStatisticsField.SelfPregnant] = ParseCount(raw.SelfPregnant, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfPregnant),
            [StatSuspendStudentStatisticsField.SelfParental] = ParseCount(raw.SelfParental, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfParental),
            [StatSuspendStudentStatisticsField.SelfConscript] = ParseCount(raw.SelfConscript, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfConscript),
            [StatSuspendStudentStatisticsField.SelfAbroad] = ParseCount(raw.SelfAbroad, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfAbroad),
            [StatSuspendStudentStatisticsField.SelfDissertation] = ParseCount(raw.SelfDissertation, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfDissertation),
            [StatSuspendStudentStatisticsField.SelfEnvironment] = ParseCount(raw.SelfEnvironment, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfEnvironment),
            [StatSuspendStudentStatisticsField.SelfFamily] = ParseCount(raw.SelfFamily, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfFamily),
            [StatSuspendStudentStatisticsField.SelfExam] = ParseCount(raw.SelfExam, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfExam),
            [StatSuspendStudentStatisticsField.SelfOther] = ParseCount(raw.SelfOther, raw.SourceRowNumber, StatSuspendStudentStatisticsField.SelfOther),
            [StatSuspendStudentStatisticsField.OrderedViolate] = ParseCount(raw.OrderedViolate, raw.SourceRowNumber, StatSuspendStudentStatisticsField.OrderedViolate),
            [StatSuspendStudentStatisticsField.OrderedOther] = ParseCount(raw.OrderedOther, raw.SourceRowNumber, StatSuspendStudentStatisticsField.OrderedOther),
        };

    private static StatSuspendStudentStatisticsRawRow ReadRawRow(
        StatSuspendStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatSuspendStudentStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, StatSuspendStudentStatisticsField.Year),
            GetOptional(row, map, StatSuspendStudentStatisticsField.Semester),
            GetRequired(row, map, StatSuspendStudentStatisticsField.UniversityId),
            GetRequired(row, map, StatSuspendStudentStatisticsField.DepartmentId),
            GetRequired(row, map, StatSuspendStudentStatisticsField.DepartmentName),
            GetOptional(row, map, StatSuspendStudentStatisticsField.Dns),
            GetOptional(row, map, StatSuspendStudentStatisticsField.Level),
            GetRequired(row, map, StatSuspendStudentStatisticsField.Gender),
            GetRequired(row, map, StatSuspendStudentStatisticsField.StudentTotal),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SuspendTotal),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfInjuries),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfEconomy),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfExpectation),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfStudies),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfWork),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfPregnant),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfParental),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfConscript),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfAbroad),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfDissertation),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfEnvironment),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfFamily),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfExam),
            GetRequired(row, map, StatSuspendStudentStatisticsField.SelfOther),
            GetRequired(row, map, StatSuspendStudentStatisticsField.OrderedViolate),
            GetRequired(row, map, StatSuspendStudentStatisticsField.OrderedOther),
            GetOptional(row, map, StatSuspendStudentStatisticsField.EducationSystemName));

    private static string GetRequired(
        StatSuspendStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatSuspendStudentStatisticsField, int> map,
        StatSuspendStudentStatisticsField field)
    {
        var value = map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new StatSuspendStudentStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string? GetOptional(
        StatSuspendStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatSuspendStudentStatisticsField, int> map,
        StatSuspendStudentStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;

    ErrorCollection<StatSuspendStudentStatisticsBusinessRulesResult> IStage<StatSuspendStudentStatisticsValidatedSourceWorkbook, ErrorCollection<StatSuspendStudentStatisticsBusinessRulesResult>>.Execute(StatSuspendStudentStatisticsValidatedSourceWorkbook input)
        => StatSuspendStudentStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private StatSuspendStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");

    private const string DefaultSemester = "2";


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
            StatSuspendStudentStatisticsField.Year);
    }

    private static string ParseSemester(string? value, int sourceRowNumber)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return DefaultSemester;
        }

        var trimmed = value.Trim();
        if (trimmed == DefaultSemester)
        {
            return trimmed;
        }

        throw ValidationError(
            "InvalidSemester",
            $"學13 suspend statistics only supports semester '{DefaultSemester}', but got '{value}'.",
            sourceRowNumber,
            StatSuspendStudentStatisticsField.Semester);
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
            StatSuspendStudentStatisticsField.UniversityId);
    }

    private static string NormalizeDepartmentId(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatSuspendStudentStatisticsField.DepartmentId, maxLength: 12);

    private static string NormalizeDepartmentName(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatSuspendStudentStatisticsField.DepartmentName, maxLength: 100)
            .Normalize(NormalizationForm.FormKC);

    private static string NormalizeDns(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatSuspendStudentStatisticsField.Dns, maxLength: 12);

    private static string NormalizeLevel(string value, int sourceRowNumber)
        => NormalizeRequiredText(value, sourceRowNumber, StatSuspendStudentStatisticsField.Level, maxLength: 12);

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
                StatSuspendStudentStatisticsField.Gender),
        };
    }

    private static int ParseCount(string value, int sourceRowNumber, StatSuspendStudentStatisticsField field)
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

    private static void EnsureSuspendTotalMatches(int suspendTotal, IReadOnlyList<int> reasonCounts, int sourceRowNumber)
    {
        var sum = reasonCounts.Sum(static count => (long)count);
        if (suspendTotal != sum)
        {
            throw ValidationError(
                "SuspendTotalMismatch",
                $"Suspend total '{suspendTotal}' does not match reason subtotal '{sum}'.",
                sourceRowNumber,
                StatSuspendStudentStatisticsField.SuspendTotal);
        }
    }

    private static string NormalizeRequiredText(
        string value,
        int sourceRowNumber,
        StatSuspendStudentStatisticsField field,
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

    private static StatSuspendStudentStatisticsImportException ValidationError(
        string code,
        string message,
        int sourceRowNumber,
        StatSuspendStudentStatisticsField field)
        => new(
        [
            new(code, message, sourceRowNumber, field.ToString()),
        ]);

}

[Stage("ShapeTarget")]
public sealed class StatSuspendStudentStatisticsShapeTargetStage(
    StatSuspendStudentStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<StatSuspendStudentStatisticsBusinessRulesResult, StatSuspendStudentStatisticsBatch>
{
    private const string NormalIdentityStatus = "Normal";
    private const string SuspendIdentityStatus = "Suspend";
    private const string StudentInitiatedSuspendStatus = "StudentInitiatedSuspend";
    private const string UniversityOrderedSuspendStatus = "UniversityOrderedSuspend";
    private const string TotalTerm = "TOTAL";
    private const string DefaultTerm = "-";
    private const string DefaultFactor = "-";
    private const string DefaultSuspendStatus = "-";

    private static readonly MeasureSpec[] PersistedMeasures =
    [
        new(StatSuspendStudentStatisticsField.StudentTotal, NormalIdentityStatus, DefaultSuspendStatus, DefaultTerm, DefaultFactor),
        new(StatSuspendStudentStatisticsField.SelfInjuries, SuspendIdentityStatus, StudentInitiatedSuspendStatus, TotalTerm, "N001"),
        new(StatSuspendStudentStatisticsField.SelfEconomy, SuspendIdentityStatus, StudentInitiatedSuspendStatus, TotalTerm, "N002"),
        new(StatSuspendStudentStatisticsField.SelfExpectation, SuspendIdentityStatus, StudentInitiatedSuspendStatus, TotalTerm, "N003"),
        new(StatSuspendStudentStatisticsField.SelfStudies, SuspendIdentityStatus, StudentInitiatedSuspendStatus, TotalTerm, "N004"),
        new(StatSuspendStudentStatisticsField.SelfWork, SuspendIdentityStatus, StudentInitiatedSuspendStatus, TotalTerm, "N005"),
        new(StatSuspendStudentStatisticsField.SelfPregnant, SuspendIdentityStatus, StudentInitiatedSuspendStatus, TotalTerm, "N006"),
        new(StatSuspendStudentStatisticsField.SelfParental, SuspendIdentityStatus, StudentInitiatedSuspendStatus, TotalTerm, "N007"),
        new(StatSuspendStudentStatisticsField.SelfConscript, SuspendIdentityStatus, StudentInitiatedSuspendStatus, TotalTerm, "N008"),
        new(StatSuspendStudentStatisticsField.SelfAbroad, SuspendIdentityStatus, StudentInitiatedSuspendStatus, TotalTerm, "N009"),
        new(StatSuspendStudentStatisticsField.SelfDissertation, SuspendIdentityStatus, StudentInitiatedSuspendStatus, TotalTerm, "N010"),
        new(StatSuspendStudentStatisticsField.SelfEnvironment, SuspendIdentityStatus, StudentInitiatedSuspendStatus, TotalTerm, "N011"),
        new(StatSuspendStudentStatisticsField.SelfFamily, SuspendIdentityStatus, StudentInitiatedSuspendStatus, TotalTerm, "N012"),
        new(StatSuspendStudentStatisticsField.SelfExam, SuspendIdentityStatus, StudentInitiatedSuspendStatus, TotalTerm, "N013"),
        new(StatSuspendStudentStatisticsField.SelfOther, SuspendIdentityStatus, StudentInitiatedSuspendStatus, TotalTerm, "N014"),
        new(StatSuspendStudentStatisticsField.OrderedViolate, SuspendIdentityStatus, UniversityOrderedSuspendStatus, TotalTerm, "N015"),
        new(StatSuspendStudentStatisticsField.OrderedOther, SuspendIdentityStatus, UniversityOrderedSuspendStatus, TotalTerm, "N014"),
    ];


    public StatSuspendStudentStatisticsBatch Execute(StatSuspendStudentStatisticsBusinessRulesResult input)
    {
        var rows = input.Rows.SelectMany(raw => PersistedMeasures.Select(measure => new StatSuspendStudentStatisticsRow(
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
            measure.Term,
            measure.Factor,
            measure.IdentityStatus,
            measure.SuspendStatus,
            raw.Measures[measure.Field]))).ToArray();
        var universityRows = rows
            .GroupBy(static row => new
            {
                row.PeriodKey,
                row.DataSource,
                row.UniversityKey,
                row.Level,
                row.Dns,
                row.Term,
                row.Factor,
                row.IdentityStatus,
                row.Gender,
                row.SuspendStatus,
            })
            .OrderBy(static group => group.Key.PeriodKey, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.DataSource, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.UniversityKey, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Level, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Dns, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Term, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Factor, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.IdentityStatus, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.Gender, StringComparer.Ordinal)
            .ThenBy(static group => group.Key.SuspendStatus, StringComparer.Ordinal)
            .Select(group => new StatSuspendStudentStatisticsUniversityRow(
                PeriodKey: group.Key.PeriodKey,
                DataSource: group.Key.DataSource,
                UniversityKey: group.Key.UniversityKey,
                Level: group.Key.Level,
                Dns: group.Key.Dns,
                Term: group.Key.Term,
                Factor: group.Key.Factor,
                IdentityStatus: group.Key.IdentityStatus,
                Gender: group.Key.Gender,
                SuspendStatus: group.Key.SuspendStatus,
                Count: CheckedSummaryCount(group.Sum(static row => (long)row.Count), group.First().SourceRowNumber)))
            .ToArray();
        return new(rows, universityRows, input.UniversityResolutionMode, input.Diagnostics);
    }

    private static int CheckedSummaryCount(long count, int sourceRowNumber)
    {
        if (count is < int.MinValue or > int.MaxValue)
            throw new StatSuspendStudentStatisticsImportException([new("SummaryCountOutOfRange", "University summary count exceeds the target Int32 range.", sourceRowNumber, "Count")]);
        return (int)count;
    }

    private sealed record MeasureSpec(
        StatSuspendStudentStatisticsField Field,
        string IdentityStatus,
        string SuspendStatus,
        string Term,
        string Factor);


    ErrorCollection<StatSuspendStudentStatisticsBatch> IStage<StatSuspendStudentStatisticsBusinessRulesResult, ErrorCollection<StatSuspendStudentStatisticsBatch>>.Execute(StatSuspendStudentStatisticsBusinessRulesResult input)
        => StatSuspendStudentStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count + output.UniversityRows.Count);

    private StatSuspendStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class StatSuspendStudentStatisticsPrepareWriteStage(
    StatSuspendStudentStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<StatSuspendStudentStatisticsBatch, StatSuspendStudentStatisticsWritePlan>
{
    private const string DetailTableName = "STAT_SUSPEND_STUDENT_STATISTICS";
    private const string UniversityTableName = "STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS";

    public StatSuspendStudentStatisticsWritePlan Execute(StatSuspendStudentStatisticsPrepareWriteInput input)
    {
        var detailRows = input.Batch.Rows.Select((row, index) => new StatSuspendStudentStatisticsWritePlanDetailRow(
            RptSeq: index,
            TemporarySuspendKey: $"DRYRUN-STAT-SUSPEND-DETAIL-{index + 1:000000}",
            SuspendSerialKey: 1,
            RptMstKey: row.PeriodKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            Level: row.Level,
            Dns: row.Dns,
            Term: row.Term,
            Factor: row.Factor,
            Gender: row.Gender,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1,
            Class: row.Class,
            IdentityStatus: row.IdentityStatus,
            SuspendStatus: row.SuspendStatus)).ToArray();

        var universityRows = input.Batch.UniversityRows
            .Select((row, index) => new StatSuspendStudentStatisticsWritePlanUniversityRow(
                RptSeq: index,
                TemporarySuspendKey: $"DRYRUN-STAT-SUSPEND-UNIVERSITY-{index + 1:000000}",
                SuspendSerialKey: 1,
                RptMstKey: row.PeriodKey,
                DataSource: row.DataSource,
                UniversityKey: row.UniversityKey,
                Level: row.Level,
                Dns: row.Dns,
                Term: row.Term,
                Factor: row.Factor,
                IdentityStatus: row.IdentityStatus,
                Gender: row.Gender,
                SuspendStatus: row.SuspendStatus,
                Count: row.Count,
                HaveData: "Y",
                Active: "N",
                TransactionUserKey: "Robot",
                TransactionUserSerialKey: 1))
            .ToArray();

        return new StatSuspendStudentStatisticsWritePlan(
            DetailTableName,
            UniversityTableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            detailRows,
            universityRows,
            input.Batch.Diagnostics);
    }

    ErrorCollection<StatSuspendStudentStatisticsWritePlan> IStage<StatSuspendStudentStatisticsBatch, ErrorCollection<StatSuspendStudentStatisticsWritePlan>>.Execute(StatSuspendStudentStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return StatSuspendStudentStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new StatSuspendStudentStatisticsPrepareWriteInput(
                input,
                pipelineContext.Request.Target == StatSuspendStudentStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count + source.Batch.UniversityRows.Count,
            static output => output.DetailRows.Count + output.UniversityRows.Count);
    }

    private StatSuspendStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatSuspendStudentStatisticsCommitStage(
    IStatSuspendStudentStatisticsPersistence persistence,
    StatSuspendStudentStatisticsSeedPipelineContext? context = null)
    : ICommitStage<StatSuspendStudentStatisticsWritePlan, StatSuspendStudentStatisticsCommitResult>
{
    public StatSuspendStudentStatisticsCommitResult Execute(StatSuspendStudentStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<StatSuspendStudentStatisticsCommitResult> IStage<StatSuspendStudentStatisticsWritePlan, ErrorCollection<StatSuspendStudentStatisticsCommitResult>>.Execute(StatSuspendStudentStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return StatSuspendStudentStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new StatSuspendStudentStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.DetailRows.Count + source.WritePlan.UniversityRows.Count,
            static output => output.WritePlan.DetailRows.Count + output.WritePlan.UniversityRows.Count);
    }

    private StatSuspendStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class StatSuspendStudentStatisticsProjectResultStage(
    StatSuspendStudentStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<StatSuspendStudentStatisticsCommitResult, StatSuspendStudentStatisticsImportOutcome>
{
    public StatSuspendStudentStatisticsImportOutcome Execute(StatSuspendStudentStatisticsProjectResultInput input)
        => Project(input);

    private static StatSuspendStudentStatisticsImportOutcome Project(
        StatSuspendStudentStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.DetailTableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence,
            Diagnostics: input.CommitResult.WritePlan.Diagnostics ?? []);

    StatSuspendStudentStatisticsImportOutcome IStage<StatSuspendStudentStatisticsCommitResult, StatSuspendStudentStatisticsImportOutcome>.Execute(StatSuspendStudentStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new StatSuspendStudentStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess(
            "ProjectResult",
            input.WritePlan.DetailRows.Count + input.WritePlan.UniversityRows.Count,
            outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private StatSuspendStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record StatSuspendStudentStatisticsBusinessRulesResult(
    IReadOnlyList<StatSuspendStudentStatisticsRuledRow> Rows,
    string UniversityResolutionMode,
    string DataSource = "STAT",
    IReadOnlyList<StatSuspendStudentStatisticsDiagnostic>? Diagnostics = null);

public sealed record StatSuspendStudentStatisticsPrepareWriteInput(
    StatSuspendStudentStatisticsBatch Batch,
    bool DryRun);

public sealed record StatSuspendStudentStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StatSuspendStudentStatisticsStageTrace> StageTraces,
    StatSuspendStudentStatisticsCommitResult CommitResult);
