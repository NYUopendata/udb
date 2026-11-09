using System.Globalization;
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
public sealed class StatStudentStatisticsReadSourceStage(
    StatStudentStatisticsWorksheetReader reader,
    StatStudentStatisticsSeedPipelineContext? context = null)
    : IReadSourceStage<StatStudentStatisticsImportRequest, StatStudentStatisticsSourceWorkbook>
{
    public StatStudentStatisticsSourceWorkbook Execute(StatStudentStatisticsImportRequest input) => reader.Read(input);

    ErrorCollection<StatStudentStatisticsSourceWorkbook> IStage<StatStudentStatisticsImportRequest, ErrorCollection<StatStudentStatisticsSourceWorkbook>>.Execute(StatStudentStatisticsImportRequest input)
        => StatStudentStatisticsSeedStageExecution.Execute(
            "ReadSource",
            Execute,
            input,
            RequiredContext(),
            static _ => 1,
            static output => output.Rows.Count,
            output => RequiredContext().SetSourceRowCount(output.Rows.Count));

    private StatStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Validate")]
public sealed class StatStudentStatisticsValidateStage(StatStudentStatisticsSeedPipelineContext? context = null)
    : IValidateStage<StatStudentStatisticsSourceWorkbook, StatStudentStatisticsValidatedSourceWorkbook>
{
    public StatStudentStatisticsValidatedSourceWorkbook Execute(StatStudentStatisticsSourceWorkbook input)
    {
        var issues = new List<StatStudentStatisticsValidationIssue>();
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
            throw new StatStudentStatisticsImportException(issues);
        }

        return new StatStudentStatisticsValidatedSourceWorkbook(
            input,
            StatStudentStatisticsHeaderMapBuilder.Build(input.Headers, out var sliceMode),
            sliceMode);
    }

    ErrorCollection<StatStudentStatisticsValidatedSourceWorkbook> IStage<StatStudentStatisticsSourceWorkbook, ErrorCollection<StatStudentStatisticsValidatedSourceWorkbook>>.Execute(StatStudentStatisticsSourceWorkbook input)
        => StatStudentStatisticsSeedStageExecution.Execute(
            "Validate",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Source.Rows.Count);

    private StatStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ApplyBusinessRules", StageBoundary.Effect)]
public sealed class StatStudentStatisticsApplyBusinessRulesStage(
    IUniversityKeyResolver universityKeyResolver,
    IStatStudentStatisticsPeriodKeyResolver periodKeyResolver,
    StatStudentStatisticsSeedPipelineContext? context = null,
    IStatStudentEducationSystemResolver? educationSystemResolver = null)
    : IApplyBusinessRulesStage<StatStudentStatisticsValidatedSourceWorkbook, StatStudentStatisticsBusinessRulesResult>
{
    public StatStudentStatisticsBusinessRulesResult Execute(StatStudentStatisticsValidatedSourceWorkbook input)
    {
        var rows = new List<StatStudentStatisticsRuledRow>();
        var issues = new List<StatStudentStatisticsValidationIssue>();
        var diagnostics = new List<StatStudentStatisticsDiagnostic>();

        foreach (var row in input.Source.Rows)
        {
            try
            {
                if (input.SliceMode == StatStudentStatisticsSliceMode.Graduate)
                {
                    ApplyGraduateRules(row, input, rows);
                    continue;
                }

                var raw = ReadRawRow(row, input.HeaderMap);
                var year = ParseYear(raw.Year, raw.SourceRowNumber);
                var semester = ParseSemester(raw.Semester, raw.SourceRowNumber, input.SliceMode);
                var universityId = NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
                var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
                if (string.IsNullOrWhiteSpace(universityKey))
                {
                    diagnostics.Add(new("UniversityNotFoundSkipped", raw.SourceRowNumber, "UniversityId",
                        $"學校代碼 {universityId} 查無有效學校（ACTIVE 且非舊校），本列未匯入。"));
                    continue;
                }

                var periodKey = periodKeyResolver.Resolve(year, semester, raw.SourceRowNumber);
                var departmentId = NormalizeRequiredText(raw.DepartmentId, raw.SourceRowNumber, StatStudentStatisticsField.DepartmentId);
                var departmentName = NormalizeRequiredText(raw.DepartmentName, raw.SourceRowNumber, StatStudentStatisticsField.DepartmentName);
                var (resolvedDns, resolvedLevel) = StatStudentEducationSystemResolverSupport.ResolveDimensions(
                    educationSystemResolver, raw.Dns, raw.Level, raw.EducationSystemName, raw.SourceRowNumber);
                var dns = NormalizeRequiredText(resolvedDns, raw.SourceRowNumber, StatStudentStatisticsField.Dns);
                var level = NormalizeRequiredText(resolvedLevel, raw.SourceRowNumber, StatStudentStatisticsField.Level);
                var male = ParseCount(raw.Male, raw.SourceRowNumber, StatStudentStatisticsField.Male);
                var female = ParseCount(raw.Female, raw.SourceRowNumber, StatStudentStatisticsField.Female);
                var total = string.IsNullOrWhiteSpace(raw.Total)
                    ? (int?)null
                    : ParseCount(raw.Total, raw.SourceRowNumber, StatStudentStatisticsField.Total);
                EnsureTotalMatches(total, male, female, raw.SourceRowNumber, StatStudentStatisticsField.Total);

                rows.Add(new StatStudentStatisticsRuledRow(raw.SourceRowNumber, year, semester,
                    universityId, universityKey, periodKey, departmentId, departmentName, level, dns,
                    [new(StatStudentStatisticsCountKind.Normal, male, female)],
                    string.IsNullOrWhiteSpace(raw.Class) ? null : raw.Class.Trim()));
            }
            catch (StatStudentStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new StatStudentStatisticsValidationIssue(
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
            throw new StatStudentStatisticsImportException(issues);
        }

        return new StatStudentStatisticsBusinessRulesResult(
            rows,
            universityKeyResolver.Mode,
            context?.Request.DataSource ?? "STAT",
            Diagnostics: diagnostics);

        void ApplyGraduateRules(
            StatStudentStatisticsWorksheetRow row,
            StatStudentStatisticsValidatedSourceWorkbook validated,
            ICollection<StatStudentStatisticsRuledRow> outputRows)
        {
            var raw = ReadGraduateRawRow(row, validated.HeaderMap);
            var year = ParseYear(raw.Year, raw.SourceRowNumber);
            var semester = ParseSemester(raw.Semester, raw.SourceRowNumber, validated.SliceMode);
            var universityId = NormalizeUniversityId(raw.UniversityId, raw.SourceRowNumber);
            var universityKey = universityKeyResolver.Resolve(universityId, raw.SourceRowNumber);
            if (string.IsNullOrWhiteSpace(universityKey))
            {
                diagnostics.Add(new("UniversityNotFoundSkipped", raw.SourceRowNumber, "UniversityId",
                    $"學校代碼 {universityId} 查無有效學校（ACTIVE 且非舊校），本列未匯入。"));
                return;
            }

            var periodKey = periodKeyResolver.Resolve(year, semester, raw.SourceRowNumber);
            var departmentId = NormalizeRequiredText(raw.DepartmentId, raw.SourceRowNumber, StatStudentStatisticsField.DepartmentId);
            var departmentName = NormalizeRequiredText(raw.DepartmentName, raw.SourceRowNumber, StatStudentStatisticsField.DepartmentName);
            var (resolvedDns, resolvedLevel) = StatStudentEducationSystemResolverSupport.ResolveDimensions(
                educationSystemResolver, raw.Dns, raw.Level, raw.EducationSystemName, raw.SourceRowNumber);
            var dns = NormalizeRequiredText(resolvedDns, raw.SourceRowNumber, StatStudentStatisticsField.Dns);
            var level = NormalizeRequiredText(resolvedLevel, raw.SourceRowNumber, StatStudentStatisticsField.Level);
            if (ShouldExcludeIntegratedSevenYearGraduate(level))
            {
                return;
            }

            var graduateMale = ParseCount(raw.GraduateMale, raw.SourceRowNumber, StatStudentStatisticsField.GraduateMale);
            var graduateFemale = ParseCount(raw.GraduateFemale, raw.SourceRowNumber, StatStudentStatisticsField.GraduateFemale);
            var graduateTotal = ParseOptionalCount(raw.GraduateTotal, raw.SourceRowNumber, StatStudentStatisticsField.GraduateTotal);
            EnsureTotalMatches(graduateTotal, graduateMale, graduateFemale, raw.SourceRowNumber, StatStudentStatisticsField.GraduateTotal);

            var minorMale = ParseCount(raw.MinorGraduateMale, raw.SourceRowNumber, StatStudentStatisticsField.MinorGraduateMale);
            var minorFemale = ParseCount(raw.MinorGraduateFemale, raw.SourceRowNumber, StatStudentStatisticsField.MinorGraduateFemale);
            var minorTotal = ParseOptionalCount(raw.MinorGraduateTotal, raw.SourceRowNumber, StatStudentStatisticsField.MinorGraduateTotal);
            EnsureTotalMatches(minorTotal, minorMale, minorFemale, raw.SourceRowNumber, StatStudentStatisticsField.MinorGraduateTotal);

            var doubleMajorMale = ParseCount(raw.DoubleMajorGraduateMale, raw.SourceRowNumber, StatStudentStatisticsField.DoubleMajorGraduateMale);
            var doubleMajorFemale = ParseCount(raw.DoubleMajorGraduateFemale, raw.SourceRowNumber, StatStudentStatisticsField.DoubleMajorGraduateFemale);
            var doubleMajorTotal = ParseOptionalCount(raw.DoubleMajorGraduateTotal, raw.SourceRowNumber, StatStudentStatisticsField.DoubleMajorGraduateTotal);
            EnsureTotalMatches(doubleMajorTotal, doubleMajorMale, doubleMajorFemale, raw.SourceRowNumber, StatStudentStatisticsField.DoubleMajorGraduateTotal);

            outputRows.Add(new StatStudentStatisticsRuledRow(raw.SourceRowNumber, year, semester,
                universityId, universityKey, periodKey, departmentId, departmentName, level, dns,
                [
                    new(StatStudentStatisticsCountKind.Graduate, graduateMale, graduateFemale),
                    new(StatStudentStatisticsCountKind.Minor, minorMale, minorFemale),
                    new(StatStudentStatisticsCountKind.DoubleMajor, doubleMajorMale, doubleMajorFemale),
                ], string.IsNullOrWhiteSpace(raw.Class) ? null : raw.Class.Trim()));
        }
    }

    private static string ParseYear(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Replace("學年度", string.Empty, StringComparison.Ordinal).Trim();
        if (int.TryParse(normalized, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
        {
            return normalized;
        }

        throw new StatStudentStatisticsImportException(
        [
            new("InvalidYear", $"Invalid year '{rawValue}'.", rowNumber, StatStudentStatisticsField.Year.ToString()),
        ]);
    }

    private static string ParseSemester(string? rawValue, int rowNumber, StatStudentStatisticsSliceMode sliceMode)
    {
        var normalized = rawValue?.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return sliceMode == StatStudentStatisticsSliceMode.Graduate
                ? "2"
                : "1";
        }

        return normalized switch
        {
            "上" => "1",
            "下" => "2",
            "1" => "1",
            "2" => "2",
            _ => throw new StatStudentStatisticsImportException(
            [
                new("InvalidSemester", $"Invalid semester '{rawValue}'.", rowNumber, StatStudentStatisticsField.Semester.ToString()),
            ]),
        };
    }

    private static string NormalizeUniversityId(string rawValue, int rowNumber)
    {
        var normalized = rawValue.Trim();
        if (string.IsNullOrWhiteSpace(normalized))
        {
            throw new StatStudentStatisticsImportException(
            [
                new("MissingUniversityId", "University id is required.", rowNumber, StatStudentStatisticsField.UniversityId.ToString()),
            ]);
        }

        return UniversityCode.FromText(normalized);
    }

    private static string NormalizeRequiredText(string rawValue, int rowNumber, StatStudentStatisticsField field)
    {
        var normalized = rawValue.Trim();
        if (!string.IsNullOrWhiteSpace(normalized))
        {
            return normalized;
        }

        throw new StatStudentStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", rowNumber, field.ToString()),
        ]);
    }

    private static int ParseCount(string rawValue, int rowNumber, StatStudentStatisticsField field)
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

        throw new StatStudentStatisticsImportException(
        [
            new("InvalidCount", $"Invalid count '{rawValue}'.", rowNumber, field.ToString()),
        ]);
    }

    private static void EnsureTotalMatches(int? total, int male, int female, int rowNumber, StatStudentStatisticsField field)
    {
        if (total is null || total.Value == male + female)
        {
            return;
        }

        throw new StatStudentStatisticsImportException(
        [
            new("TotalMismatch", $"Total {total.Value} does not equal male + female {male + female}.", rowNumber, field.ToString()),
        ]);
    }

    private static StatStudentStatisticsRawRow ReadRawRow(
        StatStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatStudentStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, StatStudentStatisticsField.Year),
            GetOptional(row, map, StatStudentStatisticsField.Semester),
            GetRequired(row, map, StatStudentStatisticsField.UniversityId),
            GetRequired(row, map, StatStudentStatisticsField.DepartmentId),
            GetRequired(row, map, StatStudentStatisticsField.DepartmentName),
            GetOptional(row, map, StatStudentStatisticsField.Dns),
            GetOptional(row, map, StatStudentStatisticsField.Level),
            GetOptional(row, map, StatStudentStatisticsField.Class),
            GetOptional(row, map, StatStudentStatisticsField.CountyName),
            GetOptional(row, map, StatStudentStatisticsField.Total),
            GetRequired(row, map, StatStudentStatisticsField.Male),
            GetRequired(row, map, StatStudentStatisticsField.Female),
            GetOptional(row, map, StatStudentStatisticsField.EducationSystemName));

    private static StatStudentStatisticsGraduateRawRow ReadGraduateRawRow(
        StatStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatStudentStatisticsField, int> map)
        => new(
            row.RowNumber,
            GetRequired(row, map, StatStudentStatisticsField.Year),
            GetOptional(row, map, StatStudentStatisticsField.Semester),
            GetRequired(row, map, StatStudentStatisticsField.UniversityId),
            GetRequired(row, map, StatStudentStatisticsField.DepartmentId),
            GetRequired(row, map, StatStudentStatisticsField.DepartmentName),
            GetOptional(row, map, StatStudentStatisticsField.Dns),
            GetOptional(row, map, StatStudentStatisticsField.Level),
            GetOptional(row, map, StatStudentStatisticsField.Class),
            GetOptional(row, map, StatStudentStatisticsField.CountyName),
            GetOptional(row, map, StatStudentStatisticsField.GraduateTotal),
            GetRequired(row, map, StatStudentStatisticsField.GraduateMale),
            GetRequired(row, map, StatStudentStatisticsField.GraduateFemale),
            GetOptional(row, map, StatStudentStatisticsField.MinorGraduateTotal),
            GetRequired(row, map, StatStudentStatisticsField.MinorGraduateMale),
            GetRequired(row, map, StatStudentStatisticsField.MinorGraduateFemale),
            GetOptional(row, map, StatStudentStatisticsField.DoubleMajorGraduateTotal),
            GetRequired(row, map, StatStudentStatisticsField.DoubleMajorGraduateMale),
            GetRequired(row, map, StatStudentStatisticsField.DoubleMajorGraduateFemale),
            GetOptional(row, map, StatStudentStatisticsField.EducationSystemName));

    private static string GetRequired(
        StatStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatStudentStatisticsField, int> map,
        StatStudentStatisticsField field)
    {
        var value = map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : null;
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        throw new StatStudentStatisticsImportException(
        [
            new("MissingCellValue", $"Missing required value for {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string GetOptional(
        StatStudentStatisticsWorksheetRow row,
        IReadOnlyDictionary<StatStudentStatisticsField, int> map,
        StatStudentStatisticsField field)
        => map.TryGetValue(field, out var index) && index < row.Cells.Count ? row.Cells[index].Trim() : string.Empty;

    private static int? ParseOptionalCount(string? rawValue, int rowNumber, StatStudentStatisticsField field)
        => string.IsNullOrWhiteSpace(rawValue)
            ? null
            : ParseCount(rawValue, rowNumber, field);

    private static bool ShouldExcludeIntegratedSevenYearGraduate(string level)
        => string.Equals(level, "7", StringComparison.Ordinal);

    ErrorCollection<StatStudentStatisticsBusinessRulesResult> IStage<StatStudentStatisticsValidatedSourceWorkbook, ErrorCollection<StatStudentStatisticsBusinessRulesResult>>.Execute(StatStudentStatisticsValidatedSourceWorkbook input)
        => StatStudentStatisticsSeedStageExecution.Execute(
            "ApplyBusinessRules",
            Execute,
            input,
            RequiredContext(),
            static source => source.Source.Rows.Count,
            static output => output.Rows.Count);

    private StatStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ShapeTarget")]
public sealed class StatStudentStatisticsShapeTargetStage(StatStudentStatisticsSeedPipelineContext? context = null)
    : IShapeTargetStage<StatStudentStatisticsBusinessRulesResult, StatStudentStatisticsBatch>
{
    public StatStudentStatisticsBatch Execute(StatStudentStatisticsBusinessRulesResult input)
    {
        var rows = new List<StatStudentStatisticsRow>();
        foreach (var source in input.Rows)
        {
            foreach (var pair in source.Counts)
            {
                var status = pair.Kind switch
                {
                    StatStudentStatisticsCountKind.Normal => "Normal",
                    StatStudentStatisticsCountKind.Graduate => "Graduate",
                    StatStudentStatisticsCountKind.Minor => "MinorGraduate",
                    StatStudentStatisticsCountKind.DoubleMajor => "DoubleMajorGraduate",
                    _ => throw new ArgumentOutOfRangeException(nameof(input), pair.Kind, "Unknown student count kind."),
                };
                rows.Add(Target(source, status, "Male", pair.Male, input.DataSource));
                rows.Add(Target(source, status, "Female", pair.Female, input.DataSource));
            }
        }
        return new(rows, input.UniversityResolutionMode, input.Diagnostics);
    }

    private static StatStudentStatisticsRow Target(StatStudentStatisticsRuledRow source, string status, string gender, int count, string dataSource)
        => new(source.SourceRowNumber, source.Year, source.Semester, dataSource, source.UniversityId,
            source.UniversityKey, source.PeriodKey, source.DepartmentId, source.DepartmentName,
            source.Level, source.Dns, status, 0, gender, "-", count, source.Class);

    ErrorCollection<StatStudentStatisticsBatch> IStage<StatStudentStatisticsBusinessRulesResult, ErrorCollection<StatStudentStatisticsBatch>>.Execute(StatStudentStatisticsBusinessRulesResult input)
        => StatStudentStatisticsSeedStageExecution.Execute(
            "ShapeTarget",
            Execute,
            input,
            RequiredContext(),
            static source => source.Rows.Count,
            static output => output.Rows.Count);

    private StatStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("PrepareWrite")]
public sealed class StatStudentStatisticsPrepareWriteStage(StatStudentStatisticsSeedPipelineContext? context = null)
    : IPrepareWriteStage<StatStudentStatisticsBatch, StatStudentStatisticsWritePlan>
{
    private const string TableName = "STAT_STUDENT_STATISTICS";

    public StatStudentStatisticsWritePlan Execute(StatStudentStatisticsPrepareWriteInput input)
    {
        var rows = input.Batch.Rows.Select((row, index) => new StatStudentStatisticsWritePlanRow(
            RptSeq: index,
            TemporaryStatStudentKey: $"DRYRUN-STAT-STUDENT-{index + 1:000000}",
            StatStudentSerialKey: 1,
            RptMstKey: row.PeriodKey,
            DataSource: row.DataSource,
            UniversityKey: row.UniversityKey,
            DepartmentId: row.DepartmentId,
            DepartmentName: row.DepartmentName,
            Level: row.Level,
            Dns: row.Dns,
            Status: row.Status,
            Grade: row.Grade,
            Gender: row.Gender,
            CountyId: row.CountyId,
            Count: row.Count,
            HaveData: "Y",
            Active: "N",
            TransactionUserKey: "Robot",
            TransactionUserSerialKey: 1,
            Class: row.Class)).ToArray();

        return new StatStudentStatisticsWritePlan(
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            rows,
            input.Batch.Diagnostics);
    }

    ErrorCollection<StatStudentStatisticsWritePlan> IStage<StatStudentStatisticsBatch, ErrorCollection<StatStudentStatisticsWritePlan>>.Execute(StatStudentStatisticsBatch input)
    {
        var pipelineContext = RequiredContext();
        return StatStudentStatisticsSeedStageExecution.Execute(
            "PrepareWrite",
            Execute,
            new StatStudentStatisticsPrepareWriteInput(input, pipelineContext.Request.Target == StatStudentStatisticsPersistenceTarget.Json),
            pipelineContext,
            static source => source.Batch.Rows.Count,
            static output => output.Rows.Count);
    }

    private StatStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("Commit", StageBoundary.Effect)]
public sealed class StatStudentStatisticsCommitStage(
    IStatStudentStatisticsPersistence persistence,
    StatStudentStatisticsSeedPipelineContext? context = null)
    : ICommitStage<StatStudentStatisticsWritePlan, StatStudentStatisticsCommitResult>
{
    public StatStudentStatisticsCommitResult Execute(StatStudentStatisticsCommitInput input)
        => new(persistence.Commit(input.WritePlan, input.Request), input.WritePlan);

    ErrorCollection<StatStudentStatisticsCommitResult> IStage<StatStudentStatisticsWritePlan, ErrorCollection<StatStudentStatisticsCommitResult>>.Execute(StatStudentStatisticsWritePlan input)
    {
        var pipelineContext = RequiredContext();
        return StatStudentStatisticsSeedStageExecution.Execute(
            "Commit",
            Execute,
            new StatStudentStatisticsCommitInput(input, pipelineContext.Request),
            pipelineContext,
            static source => source.WritePlan.Rows.Count,
            static output => output.WritePlan.Rows.Count);
    }

    private StatStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

[Stage("ProjectResult")]
public sealed class StatStudentStatisticsProjectResultStage(StatStudentStatisticsSeedPipelineContext? context = null)
    : IProjectResultStage<StatStudentStatisticsCommitResult, StatStudentStatisticsImportOutcome>
{
    public StatStudentStatisticsImportOutcome Execute(StatStudentStatisticsProjectResultInput input)
        => Project(input);

    private static StatStudentStatisticsImportOutcome Project(StatStudentStatisticsProjectResultInput input)
        => new(
            Success: true,
            TableName: input.CommitResult.WritePlan.TableName,
            SourceRowCount: input.SourceRowCount,
            PreparedRowCount: input.CommitResult.Persistence.PreparedRowCount,
            StageTraces: input.StageTraces,
            Issues: [],
            Persistence: input.CommitResult.Persistence,
            Diagnostics: input.CommitResult.WritePlan.Diagnostics ?? []);

    StatStudentStatisticsImportOutcome IStage<StatStudentStatisticsCommitResult, StatStudentStatisticsImportOutcome>.Execute(StatStudentStatisticsCommitResult input)
    {
        var pipelineContext = RequiredContext();
        var outcome = Project(new StatStudentStatisticsProjectResultInput(
            pipelineContext.SourceRowCount,
            pipelineContext.SnapshotStageTraces(),
            input));
        pipelineContext.RecordSuccess("ProjectResult", input.WritePlan.Rows.Count, outcome.PreparedRowCount);
        return outcome with { StageTraces = pipelineContext.SnapshotStageTraces() };
    }

    private StatStudentStatisticsSeedPipelineContext RequiredContext()
        => context ?? throw new InvalidOperationException("Seed pipeline context is required for direct Seed execution.");
}

public sealed record StatStudentStatisticsBusinessRulesResult(
    IReadOnlyList<StatStudentStatisticsRuledRow> Rows,
    string UniversityResolutionMode,
    string DataSource = "STAT",
    IReadOnlyList<StatStudentStatisticsDiagnostic>? Diagnostics = null);

public sealed record StatStudentStatisticsPrepareWriteInput(
    StatStudentStatisticsBatch Batch,
    bool DryRun);

public sealed record StatStudentStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StatStudentStatisticsStageTrace> StageTraces,
    StatStudentStatisticsCommitResult CommitResult);
