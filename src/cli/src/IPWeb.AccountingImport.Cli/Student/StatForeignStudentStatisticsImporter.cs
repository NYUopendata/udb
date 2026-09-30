using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Student;

public sealed class StatForeignStudentStatisticsImporter(
    StatForeignStudentStatisticsWorksheetReader reader,
    IUniversityKeyResolver universityKeyResolver,
    IStatForeignStudentStatisticsRptMstKeyResolver reportMasterKeyResolver,
    IStatForeignStudentStatisticsPersistence persistence)
{
    private static readonly string[] SupportedSheetNames =
    [
        "學3-1~4",
        "學3-5",
        "學3-7",
    ];

    public static StatForeignStudentStatisticsImporter CreateDefault(
        IStatForeignStudentStatisticsPersistence persistence,
        IUniversityKeyResolver universityKeyResolver,
        IStatForeignStudentStatisticsRptMstKeyResolver reportMasterKeyResolver)
        => new(
            new StatForeignStudentStatisticsWorksheetReader(),
            universityKeyResolver,
            reportMasterKeyResolver,
            persistence);

    public StatForeignStudentStatisticsImportOutcome Import(StatForeignStudentStatisticsImportRequest request)
    {
        var stageTraces = new List<StatForeignStudentStatisticsStageTrace>();
        var issues = new List<StatForeignStudentStatisticsValidationIssue>();
        var allRows = new List<StatForeignStudentStatisticsRow>();
        var sourceRowCount = 0;

        foreach (var sheetName in ResolveSheetNames(request))
        {
            try
            {
                var sheetRequest = request with { SheetName = sheetName };
                var source = reader.Read(sheetRequest);
                sourceRowCount += source.Rows.Count;
                stageTraces.Add(new StatForeignStudentStatisticsStageTrace($"ReadSource[{sheetName}]", 1, source.Rows.Count));

                var validated = StatForeignStudentStatisticsPipelineStages.ValidateSource(source);
                stageTraces.Add(new StatForeignStudentStatisticsStageTrace($"Validate[{sheetName}]", source.Rows.Count, validated.Source.Rows.Count));

                var sheetBatch = StatForeignStudentStatisticsPipelineStages.ApplyBusinessRules(
                    validated,
                    universityKeyResolver.Resolve,
                    reportMasterKeyResolver.Resolve,
                    universityKeyResolver.Mode);
                allRows.AddRange(sheetBatch.Rows);
                stageTraces.Add(new StatForeignStudentStatisticsStageTrace($"ApplyBusinessRules[{sheetName}]", validated.Source.Rows.Count, sheetBatch.Rows.Count));
            }
            catch (StatForeignStudentStatisticsImportException ex)
            {
                issues.AddRange(ex.Issues);
            }
            catch (AccountingImportException ex)
            {
                issues.AddRange(ex.Issues.Select(static issue => new StatForeignStudentStatisticsValidationIssue(
                    issue.Code,
                    issue.Message,
                    issue.SourceRowNumber,
                    issue.Field)));
            }
        }

        if (issues.Count > 0)
        {
            return new StatForeignStudentStatisticsImportOutcome(
                Success: false,
                TableName: "STAT_FOREIGN_STUDENT_STATISTICS",
                SourceRowCount: sourceRowCount,
                PreparedRowCount: 0,
                StageTraces: stageTraces,
                Issues: issues,
                Persistence: null);
        }

        var batch = new StatForeignStudentStatisticsBatch(allRows, universityKeyResolver.Mode);
        stageTraces.Add(new StatForeignStudentStatisticsStageTrace("ShapeTarget", allRows.Count, allRows.Count));

        var writePlan = StatForeignStudentStatisticsPipelineStages.PrepareWrite(new StatForeignStudentStatisticsPrepareWriteInput(
            batch,
            request.Target == StatForeignStudentStatisticsPersistenceTarget.Json));
        stageTraces.Add(new StatForeignStudentStatisticsStageTrace("PrepareWrite", batch.Rows.Count, writePlan.Rows.Count));

        var persistenceResult = persistence.Commit(writePlan, request);
        stageTraces.Add(new StatForeignStudentStatisticsStageTrace("Commit", writePlan.Rows.Count, writePlan.Rows.Count));

        var outcome = new StatForeignStudentStatisticsImportOutcome(
            Success: true,
            TableName: writePlan.TableName,
            SourceRowCount: sourceRowCount,
            PreparedRowCount: writePlan.Rows.Count,
            StageTraces: stageTraces,
            Issues: [],
            Persistence: persistenceResult);
        stageTraces.Add(new StatForeignStudentStatisticsStageTrace("ProjectResult", writePlan.Rows.Count, outcome.PreparedRowCount));
        return outcome with { StageTraces = stageTraces.ToArray() };
    }

    private static IReadOnlyList<string> ResolveSheetNames(StatForeignStudentStatisticsImportRequest request)
    {
        if (!string.IsNullOrWhiteSpace(request.SheetName))
        {
            return [request.SheetName.Trim()];
        }

        var workbookSheets = ReadSheetNames(request.FilePath);
        var supportedSheets = workbookSheets
            .Where(static sheet => SupportedSheetNames.Contains(sheet, StringComparer.Ordinal))
            .ToArray();

        if (supportedSheets.Length > 0)
        {
            return supportedSheets;
        }

        if (workbookSheets.Length == 0)
        {
            throw new StatForeignStudentStatisticsImportException(
            [
                new("MissingWorksheet", "Workbook has no worksheets.", null, null),
            ]);
        }

        return [workbookSheets[0]];
    }

    private static string[] ReadSheetNames(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return [];
        }

        using var document = SpreadsheetDocument.Open(filePath, false);
        return document.WorkbookPart?.Workbook?.Sheets?.Elements<Sheet>()
            .Select(static sheet => sheet.Name?.Value?.Trim())
            .Where(static name => !string.IsNullOrWhiteSpace(name))
            .Cast<string>()
            .ToArray()
            ?? [];
    }
}
