using System.Globalization;
using System.Text.Json;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.School;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlSchoolFeesPersistence(IAccountingDbContextFactory factory, ISysSequenceService sequences) : ISchoolFeesPersistence
{
    public SchoolFeesPersistenceResult Commit(SchoolFeesWritePlan plan, ImportRequest request)
    {
        using var context = factory.Create();
        var keys = sequences.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        var rows = plan.Rows.Select((r, i) => new SchoolFeesDataModel(r.RptSeq, keys[i], r.ChargesStandardsSerialKey, r.Year,
            r.DataSource, r.UniversityKey, r.IscedId, r.DepartmentName, r.SystemId,
            r.SchoolFees, r.MiscellaneousFees, r.Remark, r.HaveData, r.Active, r.TrxDate, r.TrxUserKey, r.TrxUserSerialKey));
        using var table = SchoolFeesDataTable.Create(rows);
        context.BulkInsert(table);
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
