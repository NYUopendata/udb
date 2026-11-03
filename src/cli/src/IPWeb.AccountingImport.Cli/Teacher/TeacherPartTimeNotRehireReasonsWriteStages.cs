using System.Data;
using System.Globalization;
using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherPartTimeNotRehireExistingProjection
{
    public int SerialNumber { get; set; }
    public int Year { get; set; }
    public string DataSource { get; set; } = "";
    public string UniversityKey { get; set; } = "";
    public string Reason { get; set; } = "";
    public int Count { get; set; }
    public string Active { get; set; } = "";
}

public sealed class TeacherPartTimeNotRehireOldKeyConflict
{
    public string UniversityId { get; set; } = "";
    public string OldKey { get; set; } = "";
    public int ExistingCount { get; set; }
}

public interface ITeacherPartTimeNotRehireTableGateway
{
    IReadOnlyList<TeacherPartTimeNotRehireOldKeyConflict> ReadOldKeyConflicts(
        IAccountingDbContext context, IReadOnlyList<TeacherPartTimeNotRehireTargetRow> rows);
    IReadOnlyList<TeacherPartTimeNotRehireExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherPartTimeNotRehireTargetRow> rows);
    void Insert(IAccountingDbContext context,
        IReadOnlyList<TeacherPartTimeNotRehireTargetRow> rows, string trxDate);
}

public sealed class TeacherPartTimeNotRehireTableGateway : ITeacherPartTimeNotRehireTableGateway
{
    public const string OldKeySql = """
        SELECT u.UNIVERSITY_ID AS UniversityId, r.university_key AS OldKey,
               COUNT(*) AS ExistingCount
        FROM dbo.SIRD_PART_TIME_TEACHER_NOT_REHIRE_REASONS r WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY = r.university_key
        WHERE r.serial_number = 1 AND r.[year] = 114 AND r.data_source = 'MOE'
          AND u.UNIVERSITY_ID IN @UniversityIds
          AND r.university_key NOT IN @CurrentKeys
        GROUP BY u.UNIVERSITY_ID, r.university_key
        """;

    public const string ExistingSql = """
        SELECT serial_number AS SerialNumber, [year] AS Year,
               data_source AS DataSource, university_key AS UniversityKey,
               reasons AS Reason, [count] AS Count, active AS Active
        FROM dbo.SIRD_PART_TIME_TEACHER_NOT_REHIRE_REASONS WITH (UPDLOCK, HOLDLOCK)
        WHERE serial_number = 1 AND [year] = 114 AND data_source = 'MOE'
          AND university_key IN @UniversityKeys
        """;

    public IReadOnlyList<TeacherPartTimeNotRehireOldKeyConflict> ReadOldKeyConflicts(
        IAccountingDbContext context, IReadOnlyList<TeacherPartTimeNotRehireTargetRow> rows)
    {
        if (rows.Count == 0) return [];
        return context.Connection.Query<TeacherPartTimeNotRehireOldKeyConflict>(OldKeySql,
            new
            {
                UniversityIds = rows.Select(x => x.UniversityId).Distinct(StringComparer.Ordinal).ToArray(),
                CurrentKeys = rows.Select(x => x.UniversityKey).Distinct(StringComparer.Ordinal).ToArray()
            }, context.Transaction).ToArray();
    }

    public IReadOnlyList<TeacherPartTimeNotRehireExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherPartTimeNotRehireTargetRow> rows)
    {
        if (rows.Count == 0) return [];
        return context.Connection.Query<TeacherPartTimeNotRehireExistingProjection>(ExistingSql,
            new { UniversityKeys = rows.Select(x => x.UniversityKey).Distinct(StringComparer.Ordinal).ToArray() },
            context.Transaction).ToArray();
    }

    public void Insert(IAccountingDbContext context,
        IReadOnlyList<TeacherPartTimeNotRehireTargetRow> rows, string trxDate)
    {
        using var data = CreateDataTable(rows, trxDate);
        context.BulkInsert(data);
    }

    public static DataTable CreateDataTable(
        IReadOnlyList<TeacherPartTimeNotRehireTargetRow> rows, string trxDate)
    {
        if (trxDate.Length != 19)
            throw new InvalidDataException("教16交易日期長度不符 varchar(19)。");
        var table = new DataTable("dbo.SIRD_PART_TIME_TEACHER_NOT_REHIRE_REASONS");
        table.Columns.Add("serial_number", typeof(int));
        table.Columns.Add("year", typeof(int));
        table.Columns.Add("data_source", typeof(string));
        table.Columns.Add("university_key", typeof(string));
        table.Columns.Add("reasons", typeof(string));
        table.Columns.Add("count", typeof(int));
        table.Columns.Add("active", typeof(string));
        table.Columns.Add("trx_date", typeof(string));
        table.Columns.Add("trx_user", typeof(string));
        table.Columns.Add("trx_user_serial_key", typeof(int));
        foreach (var row in rows)
        {
            if (row.SerialNumber != 1 || row.Year != 114 || row.DataSource != "MOE"
                || row.UniversityKey.Length != 12
                || !int.TryParse(row.Reason, NumberStyles.None, CultureInfo.InvariantCulture, out var code)
                || code is < 1 or > 18 || row.Count < 0 || row.Active != "N")
                throw new InvalidDataException("教16寫入模型違反正式欄位契約。");
            table.Rows.Add(1, 114, "MOE", row.UniversityKey, row.Reason, row.Count,
                "N", trxDate, "Robot", 1);
        }
        return table;
    }
}

public sealed record TeacherPartTimeNotRehireCommitResult(
    int ExitCode, string TransactionStatus,
    IReadOnlyList<TeacherPartTimeNotRehireProcessRow> Rows, int Written);

public sealed class SqlTeacherPartTimeNotRehirePersistence(
    IAccountingDbContextFactory factory,
    ITeacherPartTimeNotRehireTableGateway table,
    Func<DateTime>? clock = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public TeacherPartTimeNotRehireCommitResult Commit(
        IReadOnlyList<TeacherPartTimeNotRehireProcessRow> rows,
        TeacherPartTimeNotRehireReasonsContractBoundary boundary)
    {
        using var context = factory.Create();
        var candidates = rows.Select(row => row.Target).ToArray();
        var oldKeys = table.ReadOldKeyConflicts(context, candidates);
        if (oldKeys.Count > 0)
        {
            var issues = new List<TeacherPartTimeNotRehireIssue>();
            foreach (var conflict in oldKeys.OrderBy(x => x.UniversityId, StringComparer.Ordinal)
                         .ThenBy(x => x.OldKey, StringComparer.Ordinal))
            {
                var matching = rows.First(x => x.Target.UniversityId == conflict.UniversityId);
                var current = matching.Target.UniversityKey;
                try
                {
                    boundary.EnsureNoOldKeyConflict(conflict.UniversityId, current,
                        new Dictionary<string, int> { [conflict.OldKey] = conflict.ExistingCount });
                }
                catch (InvalidDataException ex)
                {
                    issues.Add(new(matching.Original.OriginalRowNumber, conflict.UniversityId,
                        "學校代碼", conflict.UniversityId, ex.Message));
                }
            }
            throw TeacherPartTimeNotRehireValidationError.Create(issues);
        }
        var existing = table.ReadExisting(context, candidates);
        var inputKeys = candidates.Select(Key).ToHashSet();
        var duplicateKeys = existing.GroupBy(Key).Where(group =>
                group.Count() > 1 && inputKeys.Contains(group.Key))
            .Select(group => group.Key).ToHashSet();
        if (duplicateKeys.Count > 0)
            throw TeacherPartTimeNotRehireValidationError.Create(rows
                .Where(row => duplicateKeys.Contains(Key(row.Target)))
                .Select(row => Issue(row, "既存業務鍵重複，整批拒絕")).ToArray());
        var lookup = existing.ToDictionary(Key);
        var planned = rows.Select(row =>
        {
            if (!lookup.TryGetValue(Key(row.Target), out var old)) return row;
            var previous = row.Target with { Count = old.Count, Active = old.Active };
            var state = boundary.ClassifyExisting(row.Target, previous);
            return row with
            {
                Status = state,
                Reason = state == "ignored" ? "同鍵同值，既存全欄保持" : $"既存人數 {old.Count} 與來源 {row.Target.Count} 異值"
            };
        }).ToArray();
        var rejected = planned.Where(row => row.Status == "rejected").ToArray();
        if (rejected.Length > 0)
            throw TeacherPartTimeNotRehireValidationError.Create(rejected
                .Select(row => Issue(row, row.Reason)).ToArray());
        var inserts = planned.Where(row => row.Status == "ready").Select(row => row.Target).ToArray();
        if (inserts.Length > 0)
            table.Insert(context, inserts,
                _clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture));
        context.Commit();
        return new(0, "committed", planned.Select(row => row.Status == "ready"
            ? row with { Status = "written" } : row).ToArray(), inserts.Length);
    }

    private static TeacherPartTimeNotRehireIssue Issue(
        TeacherPartTimeNotRehireProcessRow row, string reason)
        => new(row.Original.OriginalRowNumber, row.Target.UniversityId,
            TeacherPartTimeNotRehireReasonsContractBoundary.Headers[5 + int.Parse(row.Target.Reason, CultureInfo.InvariantCulture)],
            row.Target.Count.ToString(CultureInfo.InvariantCulture), reason);

    private static (int Serial, int Year, string Source, string University, string Reason) Key(
        TeacherPartTimeNotRehireTargetRow row)
        => (row.SerialNumber, row.Year, row.DataSource, row.UniversityKey, row.Reason);

    private static (int Serial, int Year, string Source, string University, string Reason) Key(
        TeacherPartTimeNotRehireExistingProjection row)
        => (row.SerialNumber, row.Year, row.DataSource, row.UniversityKey, row.Reason);
}
