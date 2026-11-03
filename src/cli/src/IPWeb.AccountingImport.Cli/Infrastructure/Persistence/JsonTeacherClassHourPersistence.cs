using IPWeb.AccountingImport.Cli.Teacher;
using System.Text.Json;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonTeacherClassHourPersistence(string outputPath) : ITeacherClassHourPersistence
{
    public int Commit(TeacherClassHourWritePlan plan)
    {
        if (string.IsNullOrWhiteSpace(outputPath)) throw new ArgumentException("A new JSON output path is required.", nameof(outputPath));
        var fullPath = Path.GetFullPath(outputPath);
        if (File.Exists(fullPath)) throw new IOException("JSON preview output path already exists.");
        var folder = Path.GetDirectoryName(fullPath) ?? throw new IOException("JSON output directory is missing.");
        Directory.CreateDirectory(folder);
        var tempPath = Path.Combine(folder, ".teacher-class-hour-" + Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            using (var stream = new FileStream(tempPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, new
                {
                    schema = "ipweb.teacher.class-hour-preview.v1",
                    tableName = plan.TableName,
                    plan.Year,
                    plan.Semester,
                    plan.DataSource,
                    plan.SourceSha256,
                    sourceSheet = plan.SourceSheet,
                    rows = plan.Rows.Select(r => new
                    {
                        r.OriginalRowNumber,
                        r.UniversityId,
                        r.UniversityKey,
                        r.RptMstKey,
                        r.ClassHour,
                        r.Active,
                        r.Columns
                    }).ToArray()
                }, new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true });
                stream.Flush(flushToDisk: true);
            }
            File.Move(tempPath, fullPath, overwrite: false);
            return 0;
        }
        finally
        {
            if (File.Exists(tempPath)) File.Delete(tempPath);
        }
    }
}
