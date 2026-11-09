using System.Text.Json;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Student;

internal static class StudentInternshipSituationDiagnostics
{
    public static StudentInternshipSituationImportOutcome Complete(StudentInternshipSituationImportOutcome outcome,StudentInternshipSituationSeedPipelineContext context)
    {
        var rows=context.Source?.Rows.ToDictionary(row=>row.RowNumber);
        foreach(var issue in outcome.Issues)
        {
            if(issue.SourceRowNumber is not int number || rows is null || !rows.TryGetValue(number,out var row))continue;
            var original=context.Source!.OriginalRows.GetValueOrDefault(number);
            context.Diagnostics.Add(new(number,issue.Field,issue.Code+": "+issue.Message,row.Cells,
                original?.Path,original?.Sheet,original?.RowNumber,original?.Cells));
        }
        string? path=null;
        if(context.Diagnostics.Count>0)
        {
            path=Path.GetFullPath(context.Request.FilePath)+$".diagnostics.{DateTime.UtcNow:yyyyMMddHHmmssfff}.{Guid.NewGuid():N}.json";
            try
            {
                using var stream=new FileStream(path,FileMode.CreateNew);
                JsonSerializer.Serialize(stream,new{schema="ipweb.student.internship-situation.diagnostics.v1",sourcePath=context.Request.FilePath,
                    manifestPath=context.Request.SourceManifestPath,rows=context.Diagnostics},new JsonSerializerOptions(JsonSerializerDefaults.Web){WriteIndented=true});
            }
            catch(Exception ex) when(ex is IOException or UnauthorizedAccessException)
            {
                return outcome with{Success=false,DiagnosticCount=context.Diagnostics.Count,SourceGroups=context.SourceGroups,
                    Issues=outcome.Issues.Concat([new StudentInternshipSituationValidationIssue("DiagnosticExportFailed",ex.Message,null,null)]).ToArray()};
            }
        }
        return outcome with{DiagnosticCount=context.Diagnostics.Count,DiagnosticArtifactPath=path,SourceGroups=context.SourceGroups};
    }
}
