using System.Data;
using Dapper;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed class TeacherProfessionalCounselorPersistence(IAccountingDbContextFactory factory, ISysSequenceService sequence,
    IPWeb.ReportImport.Cli.Infrastructure.Batch.IReportBatchService? batch = null, string? sourceManifestPath = null)
{
    public void Commit(IReadOnlyList<ProfessionalCounselorRow> rows)
    {
        var candidates = rows.Where(r => r.Status == "ready" && r.Target is not null).ToArray();
        if (candidates.Length == 0) return;
        using var context = factory.Create();
        // 表冊批次：已遷移時每批為完整快照，不與既有資料比對（D1）。
        var batchStart = IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Prepare(batch, context, "SIRD_PROFESSIONAL_COUNSELOR",
            candidates.Length, candidates.Select(r => r.Target!.PeriodKey).Distinct(StringComparer.Ordinal).Select(k => batch!.ResolveReportPeriod(context, k)),
            candidates.Select(r => r.Target!.DataSource), sourceManifestPath);
        // 鎖住新表的讀取與新增，防止兩批同時通過唯一鍵檢查。
        var existing = batchStart is not null ? new Dictionary<(string, string, string), ProfessionalCounselorTarget>() : context.Connection.Query<ProfessionalCounselorTarget>("""
            SELECT DATA_SOURCE DataSource, 0 Year, '' UniversityId,
                   FULL_TIME_COUNT FullTimeCount, PART_TIME_EQUIVALENT_COUNT PartTimeEquivalentCount,
                   RPT_MST_KEY PeriodKey, UNIVERSITY_KEY UniversityKey
            FROM dbo.SIRD_PROFESSIONAL_COUNSELOR WITH (TABLOCKX,HOLDLOCK)
            WHERE DATA_SOURCE IN @Sources AND RPT_MST_KEY IN @Periods
            """, new { Sources = candidates.Select(r => r.Target!.DataSource).Distinct(),
                Periods = candidates.Select(r => r.Target!.PeriodKey).Distinct() }, context.Transaction)
            .ToDictionary(r => (r.DataSource, r.PeriodKey, r.UniversityKey));
        foreach (var row in candidates)
        {
            var target = row.Target!;
            if (target.PeriodKey.Length != 12 || target.UniversityKey.Length != 12 ||
                target.DataSource is not ("HEDB" or "TVEDB") || target.FullTimeCount < 0 || target.PartTimeEquivalentCount < 0)
                throw new InvalidDataException("Invalid prepared professional counselor row.");
            if (!existing.TryGetValue((target.DataSource, target.PeriodKey, target.UniversityKey), out var stored)) continue;
            if (stored.FullTimeCount == target.FullTimeCount && stored.PartTimeEquivalentCount == target.PartTimeEquivalentCount)
                row.Status = "ignored";
            else row.Issue("專任人數/兼任折抵人數", $"{target.FullTimeCount}/{target.PartTimeEquivalentCount}",
                $"既有值衝突：{stored.FullTimeCount}/{stored.PartTimeEquivalentCount}；保留既有資料");
        }
        var inserts = candidates.Where(r => r.Status == "ready").ToArray();
        try
        {
            if (inserts.Length > 0)
            {
                var keys = sequence.GetsysKey(context, "SEQ_RPT", inserts.Length);
                if (keys.Length != inserts.Length) throw new InvalidOperationException("Sequence allocation count mismatch.");
                using var table = CreateTable(inserts, keys, DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture));
                context.BulkInsert(table);
                var handle = IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.BeginAndStampByKeys(batch, context, batchStart,
                    "SIRD_PROFESSIONAL_COUNSELOR", "PROFESSIONAL_COUNSELOR_KEY", keys);
                IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Complete(batch, context, handle, inserts.Length);
            }
            context.Commit();
            foreach (var row in inserts) row.Status = "written";
        }
        catch
        {
            foreach (var row in inserts) row.Status = "not_committed";
            throw;
        }
    }

    private static DataTable CreateTable(ProfessionalCounselorRow[] rows, string[] keys, string date)
    {
        var table = new DataTable("dbo.SIRD_PROFESSIONAL_COUNSELOR");
        foreach (var column in new[] { "PROFESSIONAL_COUNSELOR_KEY", "PROFESSIONAL_COUNSELOR_SERIAL_KEY", "DATA_SOURCE",
                     "RPT_MST_KEY", "UNIVERSITY_KEY", "FULL_TIME_COUNT", "PART_TIME_EQUIVALENT_COUNT", "HAVE_DATA",
                     "ACTIVE", "TRX_DATE", "TRX_USER_KEY", "TRX_USER_SERIAL_KEY" })
            table.Columns.Add(column, column.EndsWith("SERIAL_KEY") || column.EndsWith("COUNT") ? typeof(int) : typeof(string));
        for (var i = 0; i < rows.Length; i++)
        {
            var r = rows[i].Target!;
            table.Rows.Add(keys[i], 1, r.DataSource, r.PeriodKey, r.UniversityKey,
                r.FullTimeCount, r.PartTimeEquivalentCount, "Y", "N", date, "Robot", 1);
        }
        return table;
    }
}
