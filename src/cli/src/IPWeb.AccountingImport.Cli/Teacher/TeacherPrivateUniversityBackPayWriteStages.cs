using System.Data;
using System.Globalization;
using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherPrivateUniversityBackPayExistingProjection
{
    public int SerialNumber { get; set; }
    public int Year { get; set; }
    public string DataSource { get; set; } = "";
    public string UniversityKey { get; set; } = "";
    public string BackPay { get; set; } = "";
    public string StartDate { get; set; } = "";
    public string LastDate { get; set; } = "";
    public string ImprovementDate { get; set; } = "";
    public string Reason { get; set; } = "";
    public string Active { get; set; } = "";
}

public sealed class TeacherPrivateUniversityBackPayOldKeyConflict
{
    public string UniversityId { get; set; } = "";
    public string OldKey { get; set; } = "";
    public int SerialNumber { get; set; }
    public string BackPay { get; set; } = "";
    public string StartDate { get; set; } = "";
    public string LastDate { get; set; } = "";
    public string ImprovementDate { get; set; } = "";
    public string Reason { get; set; } = "";
}

public interface ITeacherPrivateUniversityBackPayTableGateway
{
    IReadOnlyList<TeacherPrivateUniversityBackPayOldKeyConflict> ReadOldKeyConflicts(
        IAccountingDbContext context, IReadOnlyList<TeacherPrivateUniversityBackPayTargetRow> rows);
    IReadOnlyList<TeacherPrivateUniversityBackPayExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherPrivateUniversityBackPayTargetRow> rows);
    void Insert(IAccountingDbContext context,
        IReadOnlyList<TeacherPrivateUniversityBackPayTargetRow> rows, string trxDate);
}

public sealed class TeacherPrivateUniversityBackPayTableGateway : ITeacherPrivateUniversityBackPayTableGateway
{
    public const string OldKeySql = """
        SELECT u.UNIVERSITY_ID AS UniversityId, r.university_key AS OldKey,
               r.serial_number AS SerialNumber, r.back_pay AS BackPay,
               r.start_date AS StartDate, r.last_date AS LastDate,
               r.improvement_date AS ImprovementDate, r.reason AS Reason
        FROM dbo.sird_private_university_back_pay r WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY = r.university_key
        WHERE r.[year] = 114 AND r.data_source = 'MOE'
          AND u.IS_OLD = 'Y' AND u.UNIVERSITY_ID IN @UniversityIds
        """;
    public const string ExistingSql = """
        SELECT serial_number AS SerialNumber, [year] AS Year, data_source AS DataSource,
               university_key AS UniversityKey, back_pay AS BackPay,
               start_date AS StartDate, last_date AS LastDate,
               improvement_date AS ImprovementDate, reason AS Reason, active AS Active
        FROM dbo.sird_private_university_back_pay WITH (UPDLOCK, HOLDLOCK)
        WHERE [year] = 114 AND data_source = 'MOE' AND university_key IN @UniversityKeys
        """;

    public IReadOnlyList<TeacherPrivateUniversityBackPayOldKeyConflict> ReadOldKeyConflicts(
        IAccountingDbContext context, IReadOnlyList<TeacherPrivateUniversityBackPayTargetRow> rows)
    {
        if (rows.Count == 0) return [];
        return context.Connection.Query<TeacherPrivateUniversityBackPayOldKeyConflict>(OldKeySql,
            new { UniversityIds = rows.Select(x => x.UniversityId).Distinct().ToArray() },
            context.Transaction).ToArray();
    }

    public IReadOnlyList<TeacherPrivateUniversityBackPayExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherPrivateUniversityBackPayTargetRow> rows)
    {
        if (rows.Count == 0) return [];
        return context.Connection.Query<TeacherPrivateUniversityBackPayExistingProjection>(ExistingSql,
            new { UniversityKeys = rows.Select(x => x.UniversityKey).Distinct().ToArray() },
            context.Transaction).ToArray();
    }

    public void Insert(IAccountingDbContext context,
        IReadOnlyList<TeacherPrivateUniversityBackPayTargetRow> rows, string trxDate)
    {
        using var data = CreateDataTable(rows, trxDate);
        context.BulkInsert(data);
    }

    public static DataTable CreateDataTable(
        IReadOnlyList<TeacherPrivateUniversityBackPayTargetRow> rows, string trxDate)
    {
        if (trxDate.Length != 19) throw new InvalidDataException("教18交易日期長度不符 varchar(19)。");
        var table = new DataTable("dbo.sird_private_university_back_pay");
        table.Columns.Add("serial_number", typeof(int));
        table.Columns.Add("year", typeof(int));
        table.Columns.Add("data_source", typeof(string));
        table.Columns.Add("university_key", typeof(string));
        table.Columns.Add("back_pay", typeof(string));
        table.Columns.Add("start_date", typeof(string));
        table.Columns.Add("last_date", typeof(string));
        table.Columns.Add("improvement_date", typeof(string));
        table.Columns.Add("reason", typeof(string));
        table.Columns.Add("active", typeof(string));
        table.Columns.Add("trx_date", typeof(string));
        table.Columns.Add("trx_user", typeof(string));
        table.Columns.Add("trx_user_serial_key", typeof(int));
        foreach (var row in rows)
        {
            if (row.SerialNumber != 1 || row.Year != 114 || row.DataSource != "MOE"
                || row.UniversityKey.Length != 12 || row.BackPay is not ("Y" or "N")
                || row.StartDate.Length < 1 || !TeacherPrivateUniversityBackPayContractBoundary.FitsSqlVarchar(row.StartDate, 19)
                || row.LastDate.Length < 1 || !TeacherPrivateUniversityBackPayContractBoundary.FitsSqlVarchar(row.LastDate, 19)
                || row.ImprovementDate.Length < 1 || !TeacherPrivateUniversityBackPayContractBoundary.FitsSqlVarchar(row.ImprovementDate, 19)
                || row.Reason.Length < 1 || !TeacherPrivateUniversityBackPayContractBoundary.FitsSqlVarchar(row.Reason, 400)
                || row.Active != "N")
                throw new InvalidDataException("教18寫入模型違反正式欄位契約。");
            table.Rows.Add(1, 114, "MOE", row.UniversityKey, row.BackPay, row.StartDate,
                row.LastDate, row.ImprovementDate, row.Reason, "N", trxDate, "Robot", 1);
        }
        return table;
    }
}

public sealed record TeacherPrivateUniversityBackPayCommitResult(int ExitCode, string TransactionStatus,
    IReadOnlyList<TeacherPrivateUniversityBackPayProcessRow> Rows, int Written);

public sealed class SqlTeacherPrivateUniversityBackPayPersistence(
    IAccountingDbContextFactory factory,
    ITeacherPrivateUniversityBackPayTableGateway table,
    Func<DateTime>? clock = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public TeacherPrivateUniversityBackPayCommitResult Commit(
        IReadOnlyList<TeacherPrivateUniversityBackPayProcessRow> rows,
        TeacherPrivateUniversityBackPayContractBoundary boundary)
    {
        using var context = factory.Create();
        var candidates = rows.Select(x => x.Target).ToArray();
        var oldKeys = table.ReadOldKeyConflicts(context, candidates);
        if (oldKeys.Count > 0)
        {
            var issues = new List<TeacherPrivateUniversityBackPayIssue>();
            foreach (var conflict in oldKeys)
            {
                foreach (var row in rows.Where(x => x.Target.UniversityId == conflict.UniversityId))
                {
                    string reason;
                    try { boundary.EnsureNoOldKeyConflict(conflict.UniversityId,
                        row.Target.UniversityKey, new Dictionary<string, int> { [conflict.OldKey] = 1 });
                        continue; }
                    catch (InvalidDataException ex) { reason = ex.Message; }
                    issues.Add(new(row.Original.OriginalRowNumber, row.Original.OriginalCells,
                        "學校代碼", reason, Key(row.Target) + "|old=" + conflict.OldKey,
                        $"serial={conflict.SerialNumber};back_pay={conflict.BackPay};start={conflict.StartDate};last={conflict.LastDate};improvement={conflict.ImprovementDate};reason={conflict.Reason}"));
                }
            }
            throw TeacherPrivateUniversityBackPayValidationError.Create(issues);
        }
        var existing = table.ReadExisting(context, candidates);
        var inputKeys = candidates.Select(Key).ToHashSet();
        var duplicateKeys = existing.GroupBy(Key).Where(x => x.Count() > 1 && inputKeys.Contains(x.Key))
            .Select(x => x.Key).ToHashSet();
        if (duplicateKeys.Count > 0)
            throw TeacherPrivateUniversityBackPayValidationError.Create(rows
                .Where(x => duplicateKeys.Contains(Key(x.Target)))
                .Select(x => Issue(x, "database", "既存業務鍵重複", "multiple rows")).ToArray());
        var lookup = existing.ToDictionary(Key);
        var planned = rows.Select(row =>
        {
            if (!lookup.TryGetValue(Key(row.Target), out var old)) return row;
            if (old.SerialNumber != 1) return row with { Status = "rejected", Reason = "既存業務流水鍵與本批不同" };
            var previous = row.Target with { BackPay = old.BackPay, StartDate = old.StartDate,
                LastDate = old.LastDate, ImprovementDate = old.ImprovementDate,
                Reason = old.Reason, Active = old.Active };
            var state = boundary.ClassifyExisting(row.Target, previous);
            return row with { Status = state,
                Reason = state == "ignored" ? "同鍵同值，既存全部欄位保持" : "既存五欄與來源異值" };
        }).ToArray();
        var issuesChanged = new List<TeacherPrivateUniversityBackPayIssue>();
        foreach (var row in planned.Where(x => x.Status == "rejected"))
        {
            var old = lookup[Key(row.Target)];
            if (old.SerialNumber != 1) issuesChanged.Add(Issue(row, "serial_number", "既存業務流水鍵衝突", old.SerialNumber.ToString(CultureInfo.InvariantCulture)));
            if (row.Target.BackPay != old.BackPay) issuesChanged.Add(Issue(row, "是否積欠專任教師薪資情形", "既存異值", old.BackPay));
            if (row.Target.StartDate != old.StartDate) issuesChanged.Add(Issue(row, "開始積欠時間", "既存異值", old.StartDate));
            if (row.Target.LastDate != old.LastDate) issuesChanged.Add(Issue(row, "最後積欠時間", "既存異值", old.LastDate));
            if (row.Target.ImprovementDate != old.ImprovementDate) issuesChanged.Add(Issue(row, "完成改善時間", "既存異值", old.ImprovementDate));
            if (row.Target.Reason != old.Reason) issuesChanged.Add(Issue(row, "欠薪理由", "既存異值", old.Reason));
        }
        if (issuesChanged.Count > 0) throw TeacherPrivateUniversityBackPayValidationError.Create(issuesChanged);
        var inserts = planned.Where(x => x.Status == "ready").Select(x => x.Target).ToArray();
        if (inserts.Length > 0)
            table.Insert(context, inserts, _clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture));
        context.Commit();
        return new(0, "committed", planned.Select(x => x.Status == "ready"
            ? x with { Status = "written" } : x).ToArray(), inserts.Length);
    }

    private static TeacherPrivateUniversityBackPayIssue Issue(
        TeacherPrivateUniversityBackPayProcessRow row, string column,
        string reason, string existing)
        => new(row.Original.OriginalRowNumber, row.Original.OriginalCells,
            column, reason, Key(row.Target), existing);
    private static string Key(TeacherPrivateUniversityBackPayTargetRow row)
        => string.Join("|", row.Year, row.DataSource, row.UniversityKey);
    private static string Key(TeacherPrivateUniversityBackPayExistingProjection row)
        => string.Join("|", row.Year, row.DataSource, row.UniversityKey);
}
