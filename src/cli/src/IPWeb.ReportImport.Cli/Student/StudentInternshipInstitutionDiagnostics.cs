using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

internal static class StudentInternshipInstitutionDiagnostics
{
    public static StudentInternshipInstitutionImportOutcome Complete(StudentInternshipInstitutionImportOutcome outcome, StudentInternshipInstitutionSeedPipelineContext context)
    {
        var rows = context.Source?.Rows.ToDictionary(row => row.RowNumber);
        foreach (var issue in outcome.Issues)
        {
            if (issue.SourceRowNumber is not { } number || rows is null || !rows.TryGetValue(number, out var row)) continue;
            var value = Enum.TryParse<StudentInternshipInstitutionField>(issue.Field, out var field) && (int)field < row.Cells.Count ? row.Cells[(int)field] : "";
            context.Diagnostics.Add(new(number, issue.Field, value, null, issue.Code + ": " + issue.Message, "error", row.Cells.ToArray()));
        }
        for (var index = 0; index < context.Diagnostics.Count; index++)
        {
            var diagnostic = context.Diagnostics[index];
            if (context.Source?.OriginalRows.TryGetValue(diagnostic.SourceRowNumber, out var original) == true)
                context.Diagnostics[index] = diagnostic with { OriginalSourcePath = original.Path, OriginalSourceSheet = original.Sheet,
                    OriginalSourceRowNumber = original.RowNumber, OriginalSourceCells = original.Cells };
        }
        string? artifact = null;
        if (context.Diagnostics.Count > 0)
        {
            artifact = Path.GetFullPath(context.Request.FilePath) + $".diagnostics.{DateTime.UtcNow:yyyyMMddHHmmssfff}.{Guid.NewGuid():N}.json";
            try
            {
                File.WriteAllText(artifact, JsonSerializer.Serialize(new
                {
                    schema = "ipweb.student.internship-institution.diagnostics.v1",
                    sourcePath = context.Request.FilePath,
                    sheet = context.Source?.SheetName,
                    manifestPath = context.Request.SourceManifestPath,
                    rowCoordinate = "input workbook; use external adaptation ledger to restore original source columns",
                    headers = context.Source?.Headers,
                    rows = context.Diagnostics
                }, new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true }));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                return outcome with { Success = false, DiagnosticCount = context.Diagnostics.Count, SourceGroups = context.SourceGroups,
                    Issues = outcome.Issues.Concat([new StudentInternshipInstitutionValidationIssue("DiagnosticExportFailed", ex.Message, null, null)]).ToArray() };
            }
        }
        return outcome with { DiagnosticCount = context.Diagnostics.Count, DiagnosticArtifactPath = artifact, SourceGroups = context.SourceGroups };
    }
}
