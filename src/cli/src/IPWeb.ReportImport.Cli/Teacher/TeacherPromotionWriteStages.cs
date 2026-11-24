using System.Data;
using Dapper;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.ReportImport.Cli.Infrastructure.Persistence;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed record TeacherPromotionPreparedRow(TeacherPromotionTargetRow Source, string UniversityKey);
public sealed record TeacherPromotionWriteResult(int InsertedRows, int IgnoredRows, int IgnoredCountDifferences);

public sealed class TeacherPromotionExistingProjection
{
    public int Year { get; set; }
    public string DataSource { get; set; } = "";
    public string UniversityKey { get; set; } = "";
    public string MoeAuthorize { get; set; } = "";
    public string PromotionType { get; set; } = "";
    public string PromotionStatus { get; set; } = "";
    public string Rank { get; set; } = "";
    public int Count { get; set; }
}

public interface ITeacherPromotionTableGateway
{
    IReadOnlyList<TeacherPromotionExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherPromotionPreparedRow> rows);
    void Insert(IAccountingDbContext context, IReadOnlyList<TeacherPromotionPreparedRow> rows,
        string[] keys, string trxDate);
}

public sealed class TeacherPromotionTableGateway : ITeacherPromotionTableGateway
{
    public const string ExistingSql = """
        SELECT [YEAR] AS Year, DATA_SOURCE AS DataSource, UNIVERSITY_KEY AS UniversityKey,
               MOE_AUTHORIZE AS MoeAuthorize, PROMOTION_TYPE AS PromotionType,
               PROMOTION_STATUS AS PromotionStatus, [RANK] AS Rank, [COUNT] AS Count
        FROM dbo.SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS WITH (TABLOCKX, HOLDLOCK)
        WHERE [YEAR] IN @Years AND DATA_SOURCE IN @DataSources
          AND UNIVERSITY_KEY IN @UniversityKeys
        """;

    public IReadOnlyList<TeacherPromotionExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherPromotionPreparedRow> rows)
        => context.Connection.Query<TeacherPromotionExistingProjection>(ExistingSql,
            new { UniversityKeys = rows.Select(r => r.UniversityKey).Distinct().ToArray(),
                Years = rows.Select(r => r.Source.Year).Distinct().ToArray(),
                DataSources = rows.Select(r => r.Source.DataSource).Distinct().ToArray() },
            context.Transaction).ToArray();

    public void Insert(IAccountingDbContext context, IReadOnlyList<TeacherPromotionPreparedRow> rows,
        string[] keys, string trxDate)
    {
        using var data = CreateDataTable(rows, keys, trxDate);
        context.BulkInsert(data);
    }

    public static DataTable CreateDataTable(IReadOnlyList<TeacherPromotionPreparedRow> rows,
        string[] keys, string trxDate)
    {
        if (rows.Count != keys.Length || trxDate.Length != 19)
            throw new InvalidDataException("教7配號數或交易日期不符合契約。");
        var table = new DataTable("dbo.SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS");
        table.Columns.Add("TEACHER_PROMOTION_KEY", typeof(string));
        table.Columns.Add("TEACHER_PROMOTION_SERIAL_KEY", typeof(int));
        table.Columns.Add("YEAR", typeof(int));
        table.Columns.Add("DATA_SOURCE", typeof(string));
        table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        table.Columns.Add("MOE_AUTHORIZE", typeof(string));
        table.Columns.Add("PROMOTION_TYPE", typeof(string));
        table.Columns.Add("PROMOTION_STATUS", typeof(string));
        table.Columns.Add("RANK", typeof(string));
        table.Columns.Add("COUNT", typeof(int));
        table.Columns.Add("HAVE_DATA", typeof(string));
        table.Columns.Add("ACTIVE", typeof(string));
        table.Columns.Add("TRX_DATE", typeof(string));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        for (var i = 0; i < rows.Count; i++)
        {
            var source = rows[i].Source;
            if (keys[i].Length != 12 || rows[i].UniversityKey.Length > 12
                || source.Year <= 0 || source.DataSource is not ("TVEDB" or "HEDB")
                || source.MoeAuthorize is not ("Y" or "N")
                || source.PromotionType.Length > 50 || source.Count < 0)
                throw new InvalidDataException($"教7來源第 {source.OriginalRowNumber} 列寫入計畫無效。");
            table.Rows.Add(keys[i], 1, source.Year, source.DataSource, rows[i].UniversityKey,
                source.MoeAuthorize, source.PromotionType, source.PromotionStatus, source.Rank,
                source.Count, "Y", "N", trxDate, "Robot", 1);
        }
        return table;
    }
}

public sealed class SqlTeacherPromotionPersistence(
    IAccountingDbContextFactory factory, ISysSequenceService sequence,
    ITeacherPromotionTableGateway table, TeacherPromotionContractBoundary boundary,
    Func<DateTime>? clock = null,
    IPWeb.ReportImport.Cli.Infrastructure.Batch.IReportBatchService? batch = null,
    IReadOnlyDictionary<string, string>? sourceManifests = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public TeacherPromotionWriteResult Commit(IReadOnlyList<TeacherPromotionPreparedRow> rows)
    {
        if (rows.Count == 0 || rows.Any(r => string.IsNullOrWhiteSpace(r.UniversityKey)))
            throw new InvalidDataException("教7批次寫入計畫為空或缺學校鍵。");
        boundary.ValidatePreparedNaturalKeys(rows);
        using var context = factory.Create();
        // 表冊批次：已遷移時每批為完整快照，不與既有資料比對略過（D1）；高教、技專各自成批（D7）。
        var batchStarts = rows.GroupBy(r => r.Source.DataSource, StringComparer.Ordinal).ToDictionary(g => g.Key,
            g => IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Prepare(batch, context,
                "SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS", g.Count(), g.Select(r => (r.Source.Year, (int?)null)),
                [g.Key], sourceManifests?.GetValueOrDefault(g.Key)), StringComparer.Ordinal);
        var migrated = batchStarts.Values.Any(v => v is not null);
        var existing = migrated ? [] : table.ReadExisting(context, rows);
        var codeBySourceAndKey = rows.GroupBy(r => (r.Source.DataSource, r.UniversityKey))
            .ToDictionary(g => g.Key, g => g.First().Source.UniversityId);
        var selected = existing.Where(r => codeBySourceAndKey.ContainsKey((r.DataSource, r.UniversityKey)))
            .Select(r => new TeacherPromotionExistingRow(r.Year, r.DataSource,
                codeBySourceAndKey[(r.DataSource, r.UniversityKey)], r.MoeAuthorize, r.PromotionType,
                r.PromotionStatus, r.Rank, r.Count)).ToArray();
        var plan = boundary.PlanAgainstExisting(rows.Select(r => r.Source).ToArray(), selected);
        if (plan.Inserted.Count + plan.Ignored.Count != rows.Count)
            throw new InvalidDataException("教7新增／忽略筆數不守恆。");
        if (plan.Inserted.Count > 0)
        {
            var bySource = rows.ToDictionary(r => r.Source);
            var inserts = plan.Inserted.Select(r => bySource[r]).ToArray();
            var keys = sequence.GetsysKey(context, "SEQ_RPT", inserts.Length);
            if (keys.Length != inserts.Length)
                throw new InvalidOperationException("教7 SEQ_RPT 配號數不符。");
            var date = _clock().ToString("yyyy/MM/dd HH:mm:ss",
                System.Globalization.CultureInfo.InvariantCulture);
            table.Insert(context, inserts, keys, date);
            foreach (var source in inserts.Select(x => x.Source.DataSource).Distinct(StringComparer.Ordinal).ToArray())
            {
                var groupKeys = inserts.Select((x, j) => (x, j)).Where(t => t.x.Source.DataSource == source).Select(t => keys[t.j]).ToArray();
                var handle = IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.BeginAndStampByKeys(batch, context,
                    batchStarts.GetValueOrDefault(source), "SIRD_REGULAR_TEACHER_PROMOTION_STATISTICS", "TEACHER_PROMOTION_KEY", groupKeys);
                IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Complete(batch, context, handle, groupKeys.Length);
            }
        }
        context.Commit();
        return new(plan.Inserted.Count, plan.Ignored.Count, plan.IgnoredCountDifferences);
    }
}
