using System.Data;
using System.Globalization;
using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherWorkingAfterRetirementExistingProjection
{
    public int SerialNumber { get; set; }
    public int Year { get; set; }
    public string DataSource { get; set; } = "";
    public string UniversityKey { get; set; } = "";
    public string Position { get; set; } = "";
    public int Count { get; set; }
    public string Active { get; set; } = "";
}

public interface ITeacherWorkingAfterRetirementTableGateway
{
    IReadOnlyList<TeacherWorkingAfterRetirementExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherWorkingAfterRetirementTargetRow> rows);
    void Insert(IAccountingDbContext context,
        IReadOnlyList<TeacherWorkingAfterRetirementTargetRow> rows, string trxDate);
}

public sealed class TeacherWorkingAfterRetirementTableGateway
    : ITeacherWorkingAfterRetirementTableGateway
{
    public const string ExistingSql = """
        SELECT serial_number AS SerialNumber, [year] AS Year,
               data_source AS DataSource, university_key AS UniversityKey,
               position AS Position, [count] AS Count, active AS Active
        FROM dbo.SIRD_WORKING_AFTER_RETIREMENT WITH (UPDLOCK, HOLDLOCK)
        WHERE serial_number = 1 AND [year] = 114 AND data_source = 'MOE'
          AND university_key IN @UniversityKeys
        """;

    public IReadOnlyList<TeacherWorkingAfterRetirementExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherWorkingAfterRetirementTargetRow> rows)
    {
        if (rows.Count == 0) return [];
        return context.Connection.Query<TeacherWorkingAfterRetirementExistingProjection>(ExistingSql,
            new { UniversityKeys = rows.Select(row => row.UniversityKey).Distinct().ToArray() },
            context.Transaction).ToArray();
    }

    public void Insert(IAccountingDbContext context,
        IReadOnlyList<TeacherWorkingAfterRetirementTargetRow> rows, string trxDate)
    {
        using var data = CreateDataTable(rows, trxDate);
        context.BulkInsert(data);
    }

    public static DataTable CreateDataTable(
        IReadOnlyList<TeacherWorkingAfterRetirementTargetRow> rows, string trxDate)
    {
        if (trxDate.Length != 19)
            throw new InvalidDataException("教14交易日期長度不符 varchar(19)。");
        var table = new DataTable("dbo.SIRD_WORKING_AFTER_RETIREMENT");
        table.Columns.Add("serial_number", typeof(int));
        table.Columns.Add("year", typeof(int));
        table.Columns.Add("data_source", typeof(string));
        table.Columns.Add("university_key", typeof(string));
        table.Columns.Add("position", typeof(string));
        table.Columns.Add("count", typeof(int));
        table.Columns.Add("active", typeof(string));
        table.Columns.Add("trx_date", typeof(string));
        table.Columns.Add("trx_user", typeof(string));
        table.Columns.Add("trx_user_serial_key", typeof(int));
        foreach (var row in rows)
        {
            if (row.SerialNumber != 1 || row.Year != 114 || row.DataSource != "MOE"
                || row.UniversityKey.Length != 12 || row.Position is not ("regular" or "vocational" or "research")
                || row.Count < 0 || row.Active != "N")
                throw new InvalidDataException("教14寫入模型違反正式欄位契約。");
            table.Rows.Add(1, 114, "MOE", row.UniversityKey, row.Position, row.Count,
                "N", trxDate, "Robot", 1);
        }
        return table;
    }
}

public sealed record TeacherWorkingAfterRetirementCommitResult(
    int ExitCode, string TransactionStatus,
    IReadOnlyList<TeacherWorkingAfterRetirementProcessRow> Rows, int Written);

public sealed class SqlTeacherWorkingAfterRetirementPersistence(
    IAccountingDbContextFactory factory,
    ITeacherWorkingAfterRetirementTableGateway table,
    Func<DateTime>? clock = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public TeacherWorkingAfterRetirementCommitResult Commit(
        IReadOnlyList<TeacherWorkingAfterRetirementProcessRow> rows,
        TeacherWorkingAfterRetirementContractBoundary boundary)
    {
        using var context = factory.Create();
        TeacherWorkingAfterRetirementProcessRow[]? planned = null;
        try
        {
            var candidates = rows.Select(row => row.Target).ToArray();
            var existing = table.ReadExisting(context, candidates);
            var inputKeys = candidates.Select(Key).ToHashSet();
            var duplicates = existing.GroupBy(Key).Where(group =>
                    group.Count() > 1 && inputKeys.Contains(group.Key))
                .Select(group => group.Key).ToHashSet();
            if (duplicates.Count > 0)
                return new(2, "rejected", rows.Select(row => row with
                {
                    Status = "rejected",
                    Reason = "既存業務鍵重複，整批拒絕"
                }).ToArray(), 0);
            var lookup = existing.ToDictionary(Key);
            planned = rows.Select(row =>
            {
                var target = row.Target;
                if (!lookup.TryGetValue(Key(target), out var old)) return row;
                var previous = target with { Count = old.Count, Active = old.Active };
                var state = boundary.ClassifyExisting(target, previous);
                return row with
                {
                    Status = state,
                    Reason = state == "ignored"
                        ? "業務鍵與人數同值，保留既存全欄"
                        : $"既存人數 {old.Count} 與來源 {target.Count} 異值"
                };
            }).ToArray();
            if (planned.Any(row => row.Status == "rejected"))
                return new(2, "rejected", planned.Select(row => row.Status == "ready"
                    ? row with { Status = "rejected", Reason = "同批既存值衝突，整批拒絕" }
                    : row).ToArray(), 0);
            var inserts = planned.Where(row => row.Status == "ready")
                .Select(row => row.Target).ToArray();
            if (inserts.Length > 0)
                table.Insert(context, inserts,
                    _clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture));
            context.Commit();
            return new(0, "committed", planned.Select(row => row.Status == "ready"
                ? row with { Status = "written" } : row).ToArray(), inserts.Length);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            var failed = (planned ?? rows).Select(row => row.Status == "ready"
                ? row with { Status = "rolled_back", Reason = "SQL 故障後完整回滾：" + ex.Message }
                : row).ToArray();
            return new(2, "rolled_back", failed, 0);
        }
    }

    private static (int Serial, int Year, string Source, string University, string Position) Key(
        TeacherWorkingAfterRetirementTargetRow row)
        => (row.SerialNumber, row.Year, row.DataSource, row.UniversityKey, row.Position);

    private static (int Serial, int Year, string Source, string University, string Position) Key(
        TeacherWorkingAfterRetirementExistingProjection row)
        => (row.SerialNumber, row.Year, row.DataSource, row.UniversityKey, row.Position);
}
