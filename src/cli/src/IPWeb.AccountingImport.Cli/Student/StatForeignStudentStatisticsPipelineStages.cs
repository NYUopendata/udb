using Infrastructure.Contract.Pipeline;
using Infrastructure.Seed.DataPipeline;
using Infrastructure.Seed.Errors.ServiceErrors;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Governance;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public static class StatForeignStudentStatisticsPipelineStages
{
    private const string TableName = "STAT_FOREIGN_STUDENT_STATISTICS";
    private const string ForeignTotalStatus = "ForeignTotal";
    private const string NormalTotalStatus = "NormalTotal";
    private const string ForeignStatus = "Foreign";
    private const string OverseasStatus = "Overseas";
    private const string HkStatus = "Hk";
    private const string ChinaStatus = "China";
    private const string MaleGender = "Male";
    private const string FemaleGender = "Female";
    private const string TotalGender = "-";
    private const string GraduateGrade = "G";

    public static StatForeignStudentStatisticsValidatedSourceWorkbook ValidateSource(
        StatForeignStudentStatisticsSourceWorkbook workbook)
    {
        var headerMap = StatForeignStudentStatisticsHeaderMapBuilder.Build(workbook.Headers);
        var sheetKind = DetermineSheetKind(workbook, headerMap);
        return new StatForeignStudentStatisticsValidatedSourceWorkbook(workbook, headerMap, sheetKind);
    }

    public static StatForeignStudentStatisticsBatch ApplyBusinessRules(
        StatForeignStudentStatisticsValidatedSourceWorkbook validatedWorkbook,
        Func<string, int, string> universityKeyResolver,
        Func<string, string, int, string> reportMasterKeyResolver,
        string universityResolutionMode)
    {
        var rows = new List<StatForeignStudentStatisticsRow>();
        var issues = new List<StatForeignStudentStatisticsValidationIssue>();
        foreach (var worksheetRow in validatedWorkbook.Source.Rows)
        {
            try
            {
                var rawRow = BuildRawRow(validatedWorkbook, worksheetRow);
                var expandedRows = ExpandRows(rawRow, validatedWorkbook.SheetKind, universityKeyResolver, reportMasterKeyResolver);
                rows.AddRange(expandedRows);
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

        return new StatForeignStudentStatisticsBatch(
            rows,
            universityResolutionMode);
    }

    public static StatForeignStudentStatisticsWritePlan PrepareWrite(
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
                    decimal.Round(row.ForeignPercent, 2, MidpointRounding.AwayFromZero),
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
            TableName,
            input.DryRun,
            input.Batch.UniversityResolutionMode,
            writeRows);
    }

    public static StatForeignStudentStatisticsImportOutcome BuildOutcome(
        StatForeignStudentStatisticsSourceWorkbook source,
        StatForeignStudentStatisticsBatch batch,
        StatForeignStudentStatisticsWritePlan writePlan,
        IReadOnlyList<StatForeignStudentStatisticsStageTrace> stageTraces,
        IReadOnlyList<StatForeignStudentStatisticsValidationIssue> issues,
        StatForeignStudentStatisticsPersistenceResult? persistence)
        => new(
            Success: issues.Count == 0,
            TableName,
            SourceRowCount: source.Rows.Count,
            PreparedRowCount: batch.Rows.Count,
            StageTraces: stageTraces,
            Issues: issues,
            Persistence: persistence);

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
            GetOptionalCell(validatedWorkbook, worksheetRow, StatForeignStudentStatisticsField.ChinaFemale));

    private static IReadOnlyList<StatForeignStudentStatisticsRow> ExpandRows(
        StatForeignStudentStatisticsRawRow rawRow,
        StatForeignStudentStatisticsSheetKind sheetKind,
        Func<string, int, string> universityKeyResolver,
        Func<string, string, int, string> reportMasterKeyResolver)
    {
        var common = ResolveCommonValues(rawRow, sheetKind, universityKeyResolver, reportMasterKeyResolver);
        return sheetKind switch
        {
            StatForeignStudentStatisticsSheetKind.CurrentStudents => ExpandCurrentStudents(common, rawRow),
            StatForeignStudentStatisticsSheetKind.GraduateStudentsByNation => ExpandGraduateStudentsByNation(common, rawRow),
            StatForeignStudentStatisticsSheetKind.StudentsByNationAndGrade => ExpandStudentsByNationAndGrade(common, rawRow),
            _ => throw new ArgumentOutOfRangeException(nameof(sheetKind), sheetKind, null),
        };
    }

    private static ForeignStudentCommonValues ResolveCommonValues(
        StatForeignStudentStatisticsRawRow rawRow,
        StatForeignStudentStatisticsSheetKind sheetKind,
        Func<string, int, string> universityKeyResolver,
        Func<string, string, int, string> reportMasterKeyResolver)
    {
        var year = StatForeignStudentStatisticsValueParser.ParseYear(rawRow.Year, rawRow.SourceRowNumber);
        var semester = StatForeignStudentStatisticsValueParser.DefaultSemester;
        var universityId = StatForeignStudentStatisticsValueParser.NormalizeUniversityId(rawRow.UniversityId, rawRow.SourceRowNumber);
        var departmentId = StatForeignStudentStatisticsValueParser.NormalizeRequiredText(
            rawRow.DepartmentId,
            rawRow.SourceRowNumber,
            StatForeignStudentStatisticsField.DepartmentId,
            maxLength: 20);
        var departmentName = StatForeignStudentStatisticsValueParser.NormalizeRequiredText(
            rawRow.DepartmentName,
            rawRow.SourceRowNumber,
            StatForeignStudentStatisticsField.DepartmentName,
            maxLength: 100);
        var dns = StatForeignStudentStatisticsValueParser.NormalizeRequiredText(
            rawRow.Dns,
            rawRow.SourceRowNumber,
            StatForeignStudentStatisticsField.Dns,
            maxLength: 20);
        var level = StatForeignStudentStatisticsValueParser.NormalizeRequiredText(
            rawRow.Level,
            rawRow.SourceRowNumber,
            StatForeignStudentStatisticsField.Level,
            maxLength: 20);

        return new ForeignStudentCommonValues(
            rawRow.SourceRowNumber,
            year,
            semester,
            StatForeignStudentStatisticsValueParser.DefaultDataSource,
            universityId,
            ResolveUniversityKey(universityId, rawRow.SourceRowNumber, universityKeyResolver),
            reportMasterKeyResolver(year, semester, rawRow.SourceRowNumber),
            departmentId,
            departmentName,
            level,
            dns,
            StatForeignStudentStatisticsValueParser.ParseNation(rawRow.Nation, rawRow.SourceRowNumber),
            StatForeignStudentStatisticsValueParser.NormalizeOptionalText(
                rawRow.AreaName,
                rawRow.SourceRowNumber,
                StatForeignStudentStatisticsField.AreaName,
                StatForeignStudentStatisticsValueParser.DefaultAreaName,
                maxLength: 100),
            StatForeignStudentStatisticsValueParser.NormalizeOptionalText(
                rawRow.Admission,
                rawRow.SourceRowNumber,
                StatForeignStudentStatisticsField.Admission,
                StatForeignStudentStatisticsValueParser.DefaultAdmission,
                maxLength: 20),
            string.IsNullOrWhiteSpace(rawRow.Class)
                ? null
                : StatForeignStudentStatisticsValueParser.NormalizeRequiredText(
                    rawRow.Class,
                    rawRow.SourceRowNumber,
                    StatForeignStudentStatisticsField.Class,
                    maxLength: 20),
            StatForeignStudentStatisticsValueParser.ParseOptionalPercent(
                rawRow.ForeignPercent,
                rawRow.SourceRowNumber,
                StatForeignStudentStatisticsField.ForeignPercent),
            sheetKind == StatForeignStudentStatisticsSheetKind.GraduateStudentsByNation
                ? GraduateGrade
                : StatForeignStudentStatisticsValueParser.ParseGrade(rawRow.Grade, rawRow.SourceRowNumber),
            StatForeignStudentStatisticsValueParser.DataTypeFor(sheetKind));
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

    private static IReadOnlyList<StatForeignStudentStatisticsRow> ExpandCurrentStudents(
        ForeignStudentCommonValues common,
        StatForeignStudentStatisticsRawRow rawRow)
    {
        var rows = new List<StatForeignStudentStatisticsRow>();

        var normalTotal = StatForeignStudentStatisticsValueParser.ParseOptionalCount(
            rawRow.NormalTotal,
            rawRow.SourceRowNumber,
            StatForeignStudentStatisticsField.NormalTotal);
        if (normalTotal is not null)
        {
            rows.Add(CreateRow(common, NormalTotalStatus, TotalGender, normalTotal.Value, gradeOverride: StatForeignStudentStatisticsValueParser.DefaultGrade));
        }

        var total = StatForeignStudentStatisticsValueParser.ParseOptionalCount(
            rawRow.Total,
            rawRow.SourceRowNumber,
            StatForeignStudentStatisticsField.Total);
        var male = StatForeignStudentStatisticsValueParser.ParseCount(
            rawRow.Male,
            rawRow.SourceRowNumber,
            StatForeignStudentStatisticsField.Male);
        var female = StatForeignStudentStatisticsValueParser.ParseCount(
            rawRow.Female,
            rawRow.SourceRowNumber,
            StatForeignStudentStatisticsField.Female);
        StatForeignStudentStatisticsValueParser.EnsureTotalMatches(
            total,
            male,
            female,
            rawRow.SourceRowNumber,
            StatForeignStudentStatisticsField.Total);
        rows.Add(CreateRow(common, ForeignTotalStatus, MaleGender, male, gradeOverride: StatForeignStudentStatisticsValueParser.DefaultGrade));
        rows.Add(CreateRow(common, ForeignTotalStatus, FemaleGender, female, gradeOverride: StatForeignStudentStatisticsValueParser.DefaultGrade));

        AppendIdentityRows(
            rows,
            common,
            ForeignStatus,
            rawRow.SourceRowNumber,
            rawRow.Foreign,
            rawRow.ForeignMale,
            rawRow.ForeignFemale,
            StatForeignStudentStatisticsField.Foreign,
            StatForeignStudentStatisticsField.ForeignMale,
            StatForeignStudentStatisticsField.ForeignFemale,
            includeTotalRow: true,
            gradeOverride: StatForeignStudentStatisticsValueParser.DefaultGrade);
        AppendIdentityRows(
            rows,
            common,
            OverseasStatus,
            rawRow.SourceRowNumber,
            rawRow.Overseas,
            rawRow.OverseasMale,
            rawRow.OverseasFemale,
            StatForeignStudentStatisticsField.Overseas,
            StatForeignStudentStatisticsField.OverseasMale,
            StatForeignStudentStatisticsField.OverseasFemale,
            includeTotalRow: true,
            gradeOverride: StatForeignStudentStatisticsValueParser.DefaultGrade);
        AppendIdentityRows(
            rows,
            common,
            HkStatus,
            rawRow.SourceRowNumber,
            rawRow.Hk,
            rawRow.HkMale,
            rawRow.HkFemale,
            StatForeignStudentStatisticsField.Hk,
            StatForeignStudentStatisticsField.HkMale,
            StatForeignStudentStatisticsField.HkFemale,
            includeTotalRow: true,
            gradeOverride: StatForeignStudentStatisticsValueParser.DefaultGrade);
        AppendIdentityRows(
            rows,
            common,
            ChinaStatus,
            rawRow.SourceRowNumber,
            rawRow.China,
            rawRow.ChinaMale,
            rawRow.ChinaFemale,
            StatForeignStudentStatisticsField.China,
            StatForeignStudentStatisticsField.ChinaMale,
            StatForeignStudentStatisticsField.ChinaFemale,
            includeTotalRow: true,
            gradeOverride: StatForeignStudentStatisticsValueParser.DefaultGrade);

        return rows;
    }

    private static IReadOnlyList<StatForeignStudentStatisticsRow> ExpandGraduateStudentsByNation(
        ForeignStudentCommonValues common,
        StatForeignStudentStatisticsRawRow rawRow)
    {
        var rows = new List<StatForeignStudentStatisticsRow>();
        ValidateSummaryTotal(
            rawRow.Total,
            rawRow.Male,
            rawRow.Female,
            rawRow.SourceRowNumber);

        AppendIdentityRows(
            rows,
            common with
            {
                ForeignPercent = 0m,
                Grade = GraduateGrade,
            },
            ForeignStatus,
            rawRow.SourceRowNumber,
            rawRow.Foreign,
            rawRow.ForeignMale,
            rawRow.ForeignFemale,
            StatForeignStudentStatisticsField.Foreign,
            StatForeignStudentStatisticsField.ForeignMale,
            StatForeignStudentStatisticsField.ForeignFemale,
            includeTotalRow: false,
            gradeOverride: GraduateGrade);
        AppendIdentityRows(
            rows,
            common with
            {
                ForeignPercent = 0m,
                Grade = GraduateGrade,
            },
            OverseasStatus,
            rawRow.SourceRowNumber,
            rawRow.Overseas,
            rawRow.OverseasMale,
            rawRow.OverseasFemale,
            StatForeignStudentStatisticsField.Overseas,
            StatForeignStudentStatisticsField.OverseasMale,
            StatForeignStudentStatisticsField.OverseasFemale,
            includeTotalRow: false,
            gradeOverride: GraduateGrade);
        AppendIdentityRows(
            rows,
            common with
            {
                ForeignPercent = 0m,
                Grade = GraduateGrade,
            },
            HkStatus,
            rawRow.SourceRowNumber,
            rawRow.Hk,
            rawRow.HkMale,
            rawRow.HkFemale,
            StatForeignStudentStatisticsField.Hk,
            StatForeignStudentStatisticsField.HkMale,
            StatForeignStudentStatisticsField.HkFemale,
            includeTotalRow: false,
            gradeOverride: GraduateGrade);
        AppendIdentityRows(
            rows,
            common with
            {
                ForeignPercent = 0m,
                Grade = GraduateGrade,
            },
            ChinaStatus,
            rawRow.SourceRowNumber,
            rawRow.China,
            rawRow.ChinaMale,
            rawRow.ChinaFemale,
            StatForeignStudentStatisticsField.China,
            StatForeignStudentStatisticsField.ChinaMale,
            StatForeignStudentStatisticsField.ChinaFemale,
            includeTotalRow: false,
            gradeOverride: GraduateGrade);

        return rows;
    }

    private static IReadOnlyList<StatForeignStudentStatisticsRow> ExpandStudentsByNationAndGrade(
        ForeignStudentCommonValues common,
        StatForeignStudentStatisticsRawRow rawRow)
    {
        var rows = new List<StatForeignStudentStatisticsRow>();
        AppendIdentityRows(
            rows,
            common with { ForeignPercent = 0m },
            ForeignTotalStatus,
            rawRow.SourceRowNumber,
            rawRow.Total,
            rawRow.Male,
            rawRow.Female,
            StatForeignStudentStatisticsField.Total,
            StatForeignStudentStatisticsField.Male,
            StatForeignStudentStatisticsField.Female,
            includeTotalRow: false);

        AppendIdentityRows(
            rows,
            common with { ForeignPercent = 0m },
            ForeignStatus,
            rawRow.SourceRowNumber,
            rawRow.Foreign,
            rawRow.ForeignMale,
            rawRow.ForeignFemale,
            StatForeignStudentStatisticsField.Foreign,
            StatForeignStudentStatisticsField.ForeignMale,
            StatForeignStudentStatisticsField.ForeignFemale,
            includeTotalRow: false);
        AppendIdentityRows(
            rows,
            common with { ForeignPercent = 0m },
            OverseasStatus,
            rawRow.SourceRowNumber,
            rawRow.Overseas,
            rawRow.OverseasMale,
            rawRow.OverseasFemale,
            StatForeignStudentStatisticsField.Overseas,
            StatForeignStudentStatisticsField.OverseasMale,
            StatForeignStudentStatisticsField.OverseasFemale,
            includeTotalRow: false);
        AppendIdentityRows(
            rows,
            common with { ForeignPercent = 0m },
            HkStatus,
            rawRow.SourceRowNumber,
            rawRow.Hk,
            rawRow.HkMale,
            rawRow.HkFemale,
            StatForeignStudentStatisticsField.Hk,
            StatForeignStudentStatisticsField.HkMale,
            StatForeignStudentStatisticsField.HkFemale,
            includeTotalRow: false);
        AppendIdentityRows(
            rows,
            common with { ForeignPercent = 0m },
            ChinaStatus,
            rawRow.SourceRowNumber,
            rawRow.China,
            rawRow.ChinaMale,
            rawRow.ChinaFemale,
            StatForeignStudentStatisticsField.China,
            StatForeignStudentStatisticsField.ChinaMale,
            StatForeignStudentStatisticsField.ChinaFemale,
            includeTotalRow: false);

        return rows;
    }

    private static void AppendIdentityRows(
        ICollection<StatForeignStudentStatisticsRow> rows,
        ForeignStudentCommonValues common,
        string identityStatus,
        int rowNumber,
        string? totalValue,
        string? maleValue,
        string? femaleValue,
        StatForeignStudentStatisticsField totalField,
        StatForeignStudentStatisticsField maleField,
        StatForeignStudentStatisticsField femaleField,
        bool includeTotalRow,
        string? gradeOverride = null)
    {
        var total = StatForeignStudentStatisticsValueParser.ParseOptionalCount(totalValue, rowNumber, totalField);
        var male = StatForeignStudentStatisticsValueParser.ParseOptionalCount(maleValue, rowNumber, maleField);
        var female = StatForeignStudentStatisticsValueParser.ParseOptionalCount(femaleValue, rowNumber, femaleField);

        if (total is null && male is null && female is null)
        {
            return;
        }

        if (male is not null && female is not null)
        {
            StatForeignStudentStatisticsValueParser.EnsureTotalMatches(total, male.Value, female.Value, rowNumber, totalField);
        }

        if (includeTotalRow && total is not null)
        {
            rows.Add(CreateRow(common, identityStatus, TotalGender, total.Value, gradeOverride));
        }

        if (male is not null)
        {
            rows.Add(CreateRow(common, identityStatus, MaleGender, male.Value, gradeOverride));
        }

        if (female is not null)
        {
            rows.Add(CreateRow(common, identityStatus, FemaleGender, female.Value, gradeOverride));
        }
    }

    private static void ValidateSummaryTotal(
        string? totalValue,
        string? maleValue,
        string? femaleValue,
        int rowNumber)
    {
        var total = StatForeignStudentStatisticsValueParser.ParseOptionalCount(
            totalValue,
            rowNumber,
            StatForeignStudentStatisticsField.Total);
        var male = StatForeignStudentStatisticsValueParser.ParseOptionalCount(
            maleValue,
            rowNumber,
            StatForeignStudentStatisticsField.Male);
        var female = StatForeignStudentStatisticsValueParser.ParseOptionalCount(
            femaleValue,
            rowNumber,
            StatForeignStudentStatisticsField.Female);

        if (male is not null && female is not null)
        {
            StatForeignStudentStatisticsValueParser.EnsureTotalMatches(
                total,
                male.Value,
                female.Value,
                rowNumber,
                StatForeignStudentStatisticsField.Total);
        }
    }

    private static StatForeignStudentStatisticsRow CreateRow(
        ForeignStudentCommonValues common,
        string identityStatus,
        string gender,
        int count,
        string? gradeOverride = null)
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
            gradeOverride ?? common.Grade,
            gender,
            count,
            common.DataType);

    private static string GetRequiredCell(
        StatForeignStudentStatisticsValidatedSourceWorkbook validatedWorkbook,
        StatForeignStudentStatisticsWorksheetRow row,
        StatForeignStudentStatisticsField field)
    {
        if (validatedWorkbook.HeaderMap.TryGetValue(field, out var index) && index < row.Cells.Count)
        {
            return row.Cells[index];
        }

        throw new StatForeignStudentStatisticsImportException(
        [
            new("MissingRequiredHeader", $"Missing required header {field}.", row.RowNumber, field.ToString()),
        ]);
    }

    private static string? GetOptionalCell(
        StatForeignStudentStatisticsValidatedSourceWorkbook validatedWorkbook,
        StatForeignStudentStatisticsWorksheetRow row,
        StatForeignStudentStatisticsField field)
        => validatedWorkbook.HeaderMap.TryGetValue(field, out var index) && index < row.Cells.Count
            ? row.Cells[index]
            : null;

    private sealed record ForeignStudentCommonValues(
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
        string Grade,
        string DataType);
}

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

        return StatForeignStudentStatisticsPipelineStages.ValidateSource(input);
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
        var rows = new List<StatForeignStudentStatisticsRow>();
        var issues = new List<StatForeignStudentStatisticsValidationIssue>();
        foreach (var sheet in input)
        {
            try
            {
                rows.AddRange(ApplySheetRules(sheet).Rows);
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

        return new StatForeignStudentStatisticsBusinessRulesResult(rows, universityKeyResolver.Mode);
    }

    private StatForeignStudentStatisticsBusinessRulesResult ApplySheetRules(StatForeignStudentStatisticsValidatedSourceWorkbook input)
    {
        try
        {
            var batch = StatForeignStudentStatisticsPipelineStages.ApplyBusinessRules(
                input,
                universityKeyResolver.Resolve,
                reportMasterKeyResolver.Resolve,
                universityKeyResolver.Mode);
            return new StatForeignStudentStatisticsBusinessRulesResult(batch.Rows, batch.UniversityResolutionMode);
        }
        catch (AccountingImportException ex)
        {
            throw new StatForeignStudentStatisticsImportException(
                ex.Issues.Select(static issue => new StatForeignStudentStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)).ToArray());
        }
    }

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
        => new(input.Rows, input.UniversityResolutionMode);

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
    public StatForeignStudentStatisticsWritePlan Execute(StatForeignStudentStatisticsPrepareWriteInput input)
        => StatForeignStudentStatisticsPipelineStages.PrepareWrite(input);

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
    IReadOnlyList<StatForeignStudentStatisticsRow> Rows,
    string UniversityResolutionMode);

public sealed record StatForeignStudentStatisticsPrepareWriteInput(
    StatForeignStudentStatisticsBatch Batch,
    bool DryRun);

public sealed record StatForeignStudentStatisticsProjectResultInput(
    int SourceRowCount,
    IReadOnlyList<StatForeignStudentStatisticsStageTrace> StageTraces,
    StatForeignStudentStatisticsCommitResult CommitResult);
