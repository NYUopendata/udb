using System.Data;
using System.Globalization;
using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherUnqualifiedAcadDirectorExistingProjection
{
    public string UniversityKey { get; set; } = "";
    public string DataSource { get; set; } = "";
    public string UnitName { get; set; } = "";
    public string ManagerType { get; set; } = "";
    public string? Comment { get; set; }
    public int SerialKey { get; set; }
    public string HaveData { get; set; } = "";
}

public interface ITeacherUnqualifiedAcadDirectorTableGateway
{
    IReadOnlyList<TeacherUnqualifiedAcadDirectorExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherUnqualifiedAcadDirectorTargetRow> rows);
    void Insert(IAccountingDbContext context, IReadOnlyList<TeacherUnqualifiedAcadDirectorTargetRow> rows,
        string[] keys, string trxDate);
}

public sealed class TeacherUnqualifiedAcadDirectorTableGateway : ITeacherUnqualifiedAcadDirectorTableGateway
{
    public const string ExistingSql = """
        SELECT UNIVERSITY_KEY AS UniversityKey, DATA_SOURCE AS DataSource,
               UNIT_NAME AS UnitName, MANAGER_TYPE AS ManagerType,
               COMMENT AS Comment, UNQUALIFIED_DIRECTOR_SERIAL_KEY AS SerialKey,
               HAVE_DATA AS HaveData
        FROM dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR WITH (UPDLOCK, HOLDLOCK)
        WHERE [YEAR] = 114 AND DATA_SOURCE = 'MOE' AND UNIVERSITY_KEY IN @UniversityKeys
        """;

    public IReadOnlyList<TeacherUnqualifiedAcadDirectorExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherUnqualifiedAcadDirectorTargetRow> rows)
    {
        if (rows.Count == 0) return [];
        return context.Connection.Query<TeacherUnqualifiedAcadDirectorExistingProjection>(ExistingSql,
            new { UniversityKeys = rows.Select(x => x.UniversityKey).Distinct().ToArray() },
            context.Transaction).ToArray();
    }

    public void Insert(IAccountingDbContext context, IReadOnlyList<TeacherUnqualifiedAcadDirectorTargetRow> rows,
        string[] keys, string trxDate)
    {
        using var table = CreateDataTable(rows, keys, trxDate);
        context.BulkInsert(table);
    }

    public static DataTable CreateDataTable(IReadOnlyList<TeacherUnqualifiedAcadDirectorTargetRow> rows,
        string[] keys, string trxDate)
    {
        if (rows.Count != keys.Length || trxDate.Length != 19)
            throw new InvalidDataException("教12配號數或交易日期不符契約。");
        var table = new DataTable("dbo.SIRD_UNQUALIFIED_ACAD_DIRECTOR");
        table.Columns.Add("UNQUALIFIED_DIRECTOR_KEY", typeof(string));
        table.Columns.Add("UNQUALIFIED_DIRECTOR_SERIAL_KEY", typeof(int));
        table.Columns.Add("YEAR", typeof(int));
        table.Columns.Add("DATA_SOURCE", typeof(string));
        table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        table.Columns.Add("UNIT_NAME", typeof(string));
        table.Columns.Add("MANAGER_TYPE", typeof(string));
        table.Columns.Add("HAVE_DATA", typeof(string));
        table.Columns.Add("ACTIVE", typeof(string));
        table.Columns.Add("TRX_DATE", typeof(string));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        table.Columns.Add("COMMENT", typeof(string));
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            if (keys[i].Length != 12 || row.UniversityKey.Length != 12
                || row.DataSource != "MOE" || row.ManagerType is not ("Col" or "Dept" or "Div")
                || row.Comment is null || row.Comment.Length > 200 || row.UnitName.Length > 200
                || row.SerialKey != 1 || row.HaveData != "Y" || row.Active != "N")
                throw new InvalidDataException("教12寫入計畫鍵值或欄位無效。");
            table.Rows.Add(keys[i], 1, 114, "MOE", row.UniversityKey, row.UnitName,
                row.ManagerType, "Y", "N", trxDate, "Robot", 1, row.Comment);
        }
        return table;
    }
}

public sealed record TeacherUnqualifiedAcadDirectorCommitResult(
    int ExitCode, string TransactionStatus,
    IReadOnlyList<TeacherUnqualifiedAcadDirectorProcessRow> Rows, int Written);

public sealed class SqlTeacherUnqualifiedAcadDirectorPersistence(
    IAccountingDbContextFactory factory, ISysSequenceService sequence,
    ITeacherUnqualifiedAcadDirectorTableGateway table,
    Func<DateTime>? clock = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public TeacherUnqualifiedAcadDirectorCommitResult Commit(
        IReadOnlyList<TeacherUnqualifiedAcadDirectorProcessRow> rows,
        TeacherUnqualifiedAcadDirectorContractBoundary boundary)
    {
        var candidates = rows.Where(x => x.Target is not null).Select(x => x.Target!).ToArray();
        using var context = factory.Create();
        TeacherUnqualifiedAcadDirectorProcessRow[]? planned = null;
        try
        {
            var existing = table.ReadExisting(context, candidates);
            var lookup = existing.ToDictionary(x => (x.UniversityKey, x.DataSource, x.UnitName, x.ManagerType));
            planned = rows.Select(row =>
            {
                if (row.Target is null) return row;
                var key = (row.Target.UniversityKey, row.Target.DataSource,
                    row.Target.UnitName, row.Target.ManagerType);
                if (!lookup.TryGetValue(key, out var old)) return row;
                var previous = row.Target with { Comment = old.Comment,
                    SerialKey = old.SerialKey, HaveData = old.HaveData };
                var result = boundary.ClassifyExisting(row.Target, previous);
                return row with { Status = result,
                    Reason = result == "ignored" ? "自然鍵與業務值相同，保留既存列全欄"
                        : DifferenceReason(row.Target, old) };
            }).ToArray();
            if (planned.Any(x => x.Status == "rejected"))
                return new(2, "rejected", planned.Select(x => x.Status == "ready"
                    ? x with { Status = "rejected", Reason = "同批既存業務值衝突，整批拒絕" }
                    : x).ToArray(), 0);
            var inserts = planned.Where(x => x.Status == "ready").Select(x => x.Target!).ToArray();
            if (inserts.Length > 0)
            {
                var keys = sequence.GetsysKey(context, "SEQ_RPT", inserts.Length);
                if (keys.Length != inserts.Length)
                    throw new InvalidOperationException("教12 SEQ_RPT 配號數不符。");
                table.Insert(context, inserts, keys,
                    _clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture));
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

    private static string DifferenceReason(TeacherUnqualifiedAcadDirectorTargetRow incoming,
        TeacherUnqualifiedAcadDirectorExistingProjection old)
    {
        var parts = new List<string>();
        if (incoming.Comment != old.Comment)
            parts.Add($"COMMENT: 既存={(old.Comment is null ? "<NULL>" : old.Comment)}, 候選={incoming.Comment}");
        if (incoming.SerialKey != old.SerialKey)
            parts.Add($"UNQUALIFIED_DIRECTOR_SERIAL_KEY: 既存={old.SerialKey}, 候選={incoming.SerialKey}");
        if (incoming.HaveData != old.HaveData)
            parts.Add($"HAVE_DATA: 既存={old.HaveData}, 候選={incoming.HaveData}");
        return "自然鍵已存在但業務值不同，整批拒絕；" + string.Join("；", parts);
    }
}
