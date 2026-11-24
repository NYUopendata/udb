using System.Data;
using System.Globalization;
using Dapper;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed class TeacherPartTimeHourlyFareExistingProjection
{
    public string PeriodKey { get; set; } = "";
    public string DataSource { get; set; } = "";
    public string UniversityKey { get; set; } = "";
    public string Timings { get; set; } = "";
    public string SameAsPublicUniversity { get; set; } = "";
    public string Date { get; set; } = "";
    public string Rank { get; set; } = "";
    public int Salary { get; set; }
    public string Active { get; set; } = "";
}

public interface ITeacherPartTimeHourlyFareTableGateway
{
    IReadOnlyList<TeacherPartTimeHourlyFareExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherPartTimeHourlyFareTargetRow> rows);
    void Insert(IAccountingDbContext context, IReadOnlyList<TeacherPartTimeHourlyFareTargetRow> rows,
        string[] keys, string trxDate);
}

public sealed class TeacherPartTimeHourlyFareTableGateway : ITeacherPartTimeHourlyFareTableGateway
{
    public const string ExistingSql = """
        SELECT PeriodKey, DataSource, UniversityKey, Timings, SameAsPublicUniversity,
               [Date], [Rank], Salary, ACTIVE AS Active
        FROM dbo.SIRD_PART_TIME_TEACHER_HOURLY_FARE WITH (UPDLOCK, HOLDLOCK)
        WHERE PeriodKey = @PeriodKey AND DataSource IN @DataSources
          AND UniversityKey IN @UniversityKeys
        """;

    public IReadOnlyList<TeacherPartTimeHourlyFareExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherPartTimeHourlyFareTargetRow> rows)
    {
        if (rows.Count == 0) return [];
        return context.Connection.Query<TeacherPartTimeHourlyFareExistingProjection>(ExistingSql,
            new { PeriodKey = rows[0].PeriodKey,
                DataSources = rows.Select(x => x.DataSource).Distinct().ToArray(),
                UniversityKeys = rows.Select(x => x.UniversityKey).Distinct().ToArray() },
            context.Transaction).ToArray();
    }

    public void Insert(IAccountingDbContext context, IReadOnlyList<TeacherPartTimeHourlyFareTargetRow> rows,
        string[] keys, string trxDate)
    {
        using var table = CreateDataTable(rows, keys, trxDate);
        context.BulkInsert(table);
    }

    public static DataTable CreateDataTable(IReadOnlyList<TeacherPartTimeHourlyFareTargetRow> rows,
        string[] keys, string trxDate)
    {
        if (rows.Count != keys.Length || trxDate.Length != 19)
            throw new InvalidDataException("教13配號數或交易日期不符契約。");
        var table = new DataTable("dbo.SIRD_PART_TIME_TEACHER_HOURLY_FARE");
        table.Columns.Add("PartTimeTeacherHourlyFareKey", typeof(string));
        table.Columns.Add("PartTimeTeacherHourlyFareSerialKey", typeof(int));
        table.Columns.Add("PeriodKey", typeof(string));
        table.Columns.Add("DataSource", typeof(string));
        table.Columns.Add("UniversityKey", typeof(string));
        table.Columns.Add("Timings", typeof(string));
        table.Columns.Add("SameAsPublicUniversity", typeof(string));
        table.Columns.Add("Date", typeof(string));
        table.Columns.Add("Rank", typeof(string));
        table.Columns.Add("Salary", typeof(int));
        table.Columns.Add("HAVE_DATA", typeof(string));
        table.Columns.Add("ACTIVE", typeof(string));
        table.Columns.Add("TRX_DATE", typeof(string));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            if (keys[i].Length != 12 || row.PeriodKey.Length != 12 || row.UniversityKey.Length != 12
                || row.DataSource is not ("TVEDB" or "HEDB")
                || row.Timings is not ("Day" or "Night")
                || row.SameAsPublicUniversity is not ("Y" or "N" or "-")
                || row.Date.Length > 10 || row.Rank.Length > 20
                || row.HaveData != "Y" || row.Active != "N" || row.SerialKey != 1)
                throw new InvalidDataException("教13寫入計畫欄位或鍵值無效。");
            table.Rows.Add(keys[i], 1, row.PeriodKey, row.DataSource, row.UniversityKey,
                row.Timings, row.SameAsPublicUniversity, row.Date, row.Rank, row.Salary,
                "Y", "N", trxDate, "Robot", 1);
        }
        return table;
    }
}

public sealed record TeacherPartTimeHourlyFareCommitResult(int ExitCode, string TransactionStatus,
    IReadOnlyList<TeacherPartTimeHourlyFareProcessRow> Rows, int Written);

public sealed class SqlTeacherPartTimeHourlyFarePersistence(
    IAccountingDbContextFactory factory, ISysSequenceService sequence,
    ITeacherPartTimeHourlyFareTableGateway table, Func<DateTime>? clock = null,
    IPWeb.ReportImport.Cli.Infrastructure.Batch.IReportBatchService? batch = null,
    string? sourceManifestPath = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public TeacherPartTimeHourlyFareCommitResult Commit(
        IReadOnlyList<TeacherPartTimeHourlyFareProcessRow> rows,
        TeacherPartTimeHourlyFareContractBoundary boundary)
    {
        var candidates = rows.Select(x => x.Target).ToArray();
        using var context = factory.Create();
        TeacherPartTimeHourlyFareProcessRow[]? planned = null;
        try
        {
            // 表冊批次：已遷移時每批為完整快照，不與既有資料比對（D1）。
            var batchStart = IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Prepare(batch, context,
                "SIRD_PART_TIME_TEACHER_HOURLY_FARE", candidates.Length,
                candidates.Select(x => x.PeriodKey).Distinct(StringComparer.Ordinal).Select(k => batch!.ResolveReportPeriod(context, k)),
                candidates.Select(x => x.DataSource), sourceManifestPath);
            var existing = batchStart is null ? table.ReadExisting(context, candidates) : [];
            var candidateKeys = candidates.Select(x =>
                (x.PeriodKey, x.DataSource, x.UniversityKey, x.Timings, x.Rank)).ToHashSet();
            var duplicateKeys = existing.GroupBy(x =>
                    (x.PeriodKey, x.DataSource, x.UniversityKey, x.Timings, x.Rank))
                .Where(group => group.Count() > 1 && candidateKeys.Contains(group.Key))
                .Select(group => group.Key).ToHashSet();
            if (duplicateKeys.Count > 0)
            {
                var rejected = rows.Select(row =>
                {
                    var t = row.Target;
                    var key = (t.PeriodKey, t.DataSource, t.UniversityKey, t.Timings, t.Rank);
                    return row with { Status = "rejected", Reason = duplicateKeys.Contains(key)
                        ? $"既存業務鍵重複，{row.Original.SourceId}:{row.Original.OriginalRowNumber} 無法決定唯一既存列"
                        : "同批既存業務鍵重複，整批拒絕" };
                }).ToArray();
                return new(2, "rejected", rejected, 0);
            }
            var lookup = existing.ToDictionary(x =>
                (x.PeriodKey, x.DataSource, x.UniversityKey, x.Timings, x.Rank));
            planned = rows.Select(row =>
            {
                var t = row.Target;
                if (!lookup.TryGetValue((t.PeriodKey, t.DataSource, t.UniversityKey, t.Timings, t.Rank), out var old))
                    return row;
                var previous = t with { SameAsPublicUniversity = old.SameAsPublicUniversity,
                    Date = old.Date, Salary = old.Salary, Active = old.Active };
                var classification = boundary.ClassifyExisting(t, previous);
                return row with { Status = classification,
                    Reason = classification == "ignored" ? "業務鍵與旗標、日期、薪額同值，保留既存全欄"
                        : $"既存值異於候選：旗標 {old.SameAsPublicUniversity}/{t.SameAsPublicUniversity}、日期 {old.Date}/{t.Date}、薪額 {old.Salary}/{t.Salary}" };
            }).ToArray();
            if (planned.Any(x => x.Status == "rejected"))
                return new(2, "rejected", planned.Select(x => x.Status == "ready"
                    ? x with { Status = "rejected", Reason = "同批既存業務值衝突，整批拒絕" }
                    : x).ToArray(), 0);
            var inserts = planned.Where(x => x.Status == "ready").Select(x => x.Target).ToArray();
            if (inserts.Length > 0)
            {
                var keys = sequence.GetsysKey(context, "SEQ_RPT", inserts.Length);
                if (keys.Length != inserts.Length) throw new InvalidOperationException("教13 SEQ_RPT 配號數不符。");
                table.Insert(context, inserts, keys,
                    _clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture));
                var handle = IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.BeginAndStampByKeys(batch, context, batchStart,
                    "SIRD_PART_TIME_TEACHER_HOURLY_FARE", "PartTimeTeacherHourlyFareKey", keys);
                IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Complete(batch, context, handle, inserts.Length);
            }
            context.Commit();
            return new(0, "committed", planned.Select(x => x.Status == "ready"
                ? x with { Status = "written" } : x).ToArray(), inserts.Length);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            var failed = (planned ?? rows).Select(x => x.Status == "ready"
                ? x with { Status = "rolled_back", Reason = "SQL 故障後完整回滾：" + ex.Message }
                : x).ToArray();
            return new(2, "rolled_back", failed, 0);
        }
    }
}
