using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Teacher;
using IPWeb.AccountingImport.Cli.Accounting;
using System.Text.Json;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class JsonStatTeacherIntegrationPersistence(Func<DateTime>? clock = null) : IStatTeacherIntegrationPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);
    public StatTeacherIntegrationPersistenceResult Commit(StatTeacherIntegrationWritePlan plan, ImportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OutputPath))
            throw new AccountingImportException([new("MissingOutputPath", "JSON output is required.", null, null)]);
        var path = Path.GetFullPath(request.OutputPath);
        var date = _clock().ToString("yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        var rows = plan.Rows.Select(r => new StatTeacherIntegrationDataModel(r.RptSeq, r.TeacherKey, r.Serial,
            r.Data.PeriodKey, r.Data.DataSource, r.Data.UniversityKey, r.Data.DepartmentId, r.Data.DepartmentName,
            r.Data.NationId, r.Data.Appointment, r.Data.Age, r.Data.Employment, r.Data.Education, r.Data.TeacherType,
            r.Data.Rank, r.Data.Gender, r.Data.Count, r.HaveData, r.Active, date, r.User, r.UserSerial)).ToArray();
        var result = new StatTeacherIntegrationPersistenceResult("json", rows.Length, rows.Length, false, path);
        var bytes = JsonSerializer.SerializeToUtf8Bytes(new { schema = "ipweb.teacher.stat-teacher-integration.persistence-artifact.v1", persistence = result, writePlan = new { tableName = plan.TableName, dryRun = plan.DryRun, rows } }, new JsonSerializerOptions { WriteIndented = true });
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        stream.Write(bytes);
        return result;
    }
}
