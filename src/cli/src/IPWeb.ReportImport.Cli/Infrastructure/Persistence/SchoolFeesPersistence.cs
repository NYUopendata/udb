using System.Globalization;
using System.Text.Json;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public sealed class SqlSchoolFeesPersistence(IAccountingDbContextFactory factory, ISysSequenceService sequences,
    IPWeb.ReportImport.Cli.Infrastructure.Batch.IReportBatchService? batch = null) : ISchoolFeesPersistence
{
    public SchoolFeesPersistenceResult Commit(SchoolFeesWritePlan plan, ImportRequest request)
    {
        using var context = factory.Create();
        // 表冊批次：學年為整年期別（D8），寫入後以 CHARGES_STANDARDS_KEY 補蓋批號。
        var batchStart = IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Prepare(batch, context,
            "SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS", plan.Rows.Count,
            plan.Rows.Select(r => r.Year).Distinct(StringComparer.Ordinal).Select(y => (int.Parse(y, CultureInfo.InvariantCulture), (int?)null)),
            plan.Rows.Select(r => r.DataSource), request.SourceManifestPath);
        var keys = sequences.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        var rows = plan.Rows.Select((r, i) => new SchoolFeesDataModel(r.RptSeq, keys[i], r.ChargesStandardsSerialKey, r.Year,
            r.DataSource, r.UniversityKey, r.IscedId, r.DepartmentName, r.SystemId,
            r.SchoolFees, r.MiscellaneousFees, r.Remark, r.HaveData, r.Active, r.TrxDate, r.TrxUserKey, r.TrxUserSerialKey));
        using var table = SchoolFeesDataTable.Create(rows);
        context.BulkInsert(table);
        var handle = IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.BeginAndStampByKeys(batch, context, batchStart,
            "SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS", "CHARGES_STANDARDS_KEY", keys);
        IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Complete(batch, context, handle, plan.Rows.Count);
        context.Commit();
        return new("mssql", plan.Rows.Count, plan.Rows.Count, null, true);
    }
}

public sealed class JsonSchoolFeesPersistence : ISchoolFeesPersistence
{
    public SchoolFeesPersistenceResult Commit(SchoolFeesWritePlan plan, ImportRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OutputPath)) throw new ArgumentException("Output path required.");
        var path = Path.GetFullPath(request.OutputPath);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var result = new SchoolFeesPersistenceResult("json", plan.Rows.Count, 0, path, false);
        using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        JsonSerializer.Serialize(stream, new { schema = "ipweb.school.fees-charges-standards.v1", persistence = result, writePlan = plan },
            new JsonSerializerOptions(JsonSerializerDefaults.Web) { WriteIndented = true });
        return result;
    }
}
