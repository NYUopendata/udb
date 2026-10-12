using System.Data;
using System.Globalization;
using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherAcademicResearchAdjustmentExistingProjection
{
    public int SerialNumber { get; set; }
    public string PeriodKey { get; set; } = "";
    public string DataSource { get; set; } = "";
    public string UniversityKey { get; set; } = "";
    public string Adjustment { get; set; } = "";
    public string Payment { get; set; } = "";
    public string Agreement { get; set; } = "";
    public string Active { get; set; } = "";
}

public sealed class TeacherAcademicResearchAdjustmentOldKeyConflict
{
    public string UniversityId { get; set; } = "";
    public string PeriodKey { get; set; } = "";
    public string OldKey { get; set; } = "";
    public int ExistingCount { get; set; }
}

public interface ITeacherAcademicResearchAdjustmentTableGateway
{
    IReadOnlyList<TeacherAcademicResearchAdjustmentOldKeyConflict> ReadOldKeyConflicts(
        IAccountingDbContext context, IReadOnlyList<TeacherAcademicResearchAdjustmentTargetRow> rows);
    IReadOnlyList<TeacherAcademicResearchAdjustmentExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherAcademicResearchAdjustmentTargetRow> rows);
    void Insert(IAccountingDbContext context,
        IReadOnlyList<TeacherAcademicResearchAdjustmentTargetRow> rows, string trxDate);
}

public sealed class TeacherAcademicResearchAdjustmentTableGateway : ITeacherAcademicResearchAdjustmentTableGateway
{
    public const string OldKeySql = """
        SELECT u.UNIVERSITY_ID AS UniversityId, r.period_key AS PeriodKey,
               r.university_key AS OldKey, COUNT(*) AS ExistingCount
        FROM dbo.sird_payment_of_academic_research r WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY = r.university_key
        WHERE r.serial_number = 1 AND r.data_source = 'MOE'
          AND r.period_key IN @PeriodKeys AND u.UNIVERSITY_ID IN @UniversityIds
          AND r.university_key NOT IN @CurrentKeys
        GROUP BY u.UNIVERSITY_ID, r.period_key, r.university_key
        """;
    public const string ExistingSql = """
        SELECT serial_number AS SerialNumber, period_key AS PeriodKey,
               data_source AS DataSource, university_key AS UniversityKey,
               adjustment AS Adjustment, payment AS Payment,
               agreement AS Agreement, active AS Active
        FROM dbo.sird_payment_of_academic_research WITH (UPDLOCK, HOLDLOCK)
        WHERE serial_number = 1 AND data_source = 'MOE'
          AND period_key IN @PeriodKeys AND university_key IN @UniversityKeys
        """;

    public IReadOnlyList<TeacherAcademicResearchAdjustmentOldKeyConflict> ReadOldKeyConflicts(
        IAccountingDbContext context, IReadOnlyList<TeacherAcademicResearchAdjustmentTargetRow> rows)
    {
        if (rows.Count == 0) return [];
        return context.Connection.Query<TeacherAcademicResearchAdjustmentOldKeyConflict>(OldKeySql,
            new { PeriodKeys = rows.Select(x => x.PeriodKey).Distinct().ToArray(),
                UniversityIds = rows.Select(x => x.UniversityId).Distinct().ToArray(),
                CurrentKeys = rows.Select(x => x.UniversityKey).Distinct().ToArray() },
            context.Transaction).ToArray();
    }

    public IReadOnlyList<TeacherAcademicResearchAdjustmentExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherAcademicResearchAdjustmentTargetRow> rows)
    {
        if (rows.Count == 0) return [];
        return context.Connection.Query<TeacherAcademicResearchAdjustmentExistingProjection>(ExistingSql,
            new { PeriodKeys = rows.Select(x => x.PeriodKey).Distinct().ToArray(),
                UniversityKeys = rows.Select(x => x.UniversityKey).Distinct().ToArray() },
            context.Transaction).ToArray();
    }

    public void Insert(IAccountingDbContext context,
        IReadOnlyList<TeacherAcademicResearchAdjustmentTargetRow> rows, string trxDate)
    {
        using var data = CreateDataTable(rows, trxDate);
        context.BulkInsert(data);
    }

    public static DataTable CreateDataTable(
        IReadOnlyList<TeacherAcademicResearchAdjustmentTargetRow> rows, string trxDate)
    {
        if (trxDate.Length != 19) throw new InvalidDataException("教17交易日期長度不符 varchar(19)。");
        var table = new DataTable("dbo.sird_payment_of_academic_research");
        table.Columns.Add("serial_number", typeof(int));
        table.Columns.Add("period_key", typeof(string));
        table.Columns.Add("data_source", typeof(string));
        table.Columns.Add("university_key", typeof(string));
        table.Columns.Add("adjustment", typeof(string));
        table.Columns.Add("payment", typeof(string));
        table.Columns.Add("agreement", typeof(string));
        table.Columns.Add("active", typeof(string));
        table.Columns.Add("trx_date", typeof(string));
        table.Columns.Add("trx_user", typeof(string));
        table.Columns.Add("trx_user_serial_key", typeof(int));
        foreach (var row in rows)
        {
            if (row.SerialNumber != 1 || row.PeriodKey.Length != 12 || row.DataSource != "MOE"
                || row.UniversityKey.Length != 12 || row.Adjustment is not ("Y" or "N")
                || row.Payment is not ("h" or "l" or "-")
                || row.Agreement is not ("finished" or "partially_finished" or "-")
                || row.Active != "N")
                throw new InvalidDataException("教17寫入模型違反正式欄位契約。");
            table.Rows.Add(1, row.PeriodKey, "MOE", row.UniversityKey, row.Adjustment,
                row.Payment, row.Agreement, "N", trxDate, "Robot", 1);
        }
        return table;
    }
}

public sealed record TeacherAcademicResearchAdjustmentCommitResult(int ExitCode, string TransactionStatus,
    IReadOnlyList<TeacherAcademicResearchAdjustmentProcessRow> Rows, int Written);

public sealed class SqlTeacherAcademicResearchAdjustmentPersistence(
    IAccountingDbContextFactory factory,
    ITeacherAcademicResearchAdjustmentTableGateway table,
    Func<DateTime>? clock = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public TeacherAcademicResearchAdjustmentCommitResult Commit(
        IReadOnlyList<TeacherAcademicResearchAdjustmentProcessRow> rows,
        TeacherAcademicResearchAdjustmentContractBoundary boundary)
    {
        using var context = factory.Create();
        var candidates = rows.Select(x => x.Target).ToArray();
        var oldKeys = table.ReadOldKeyConflicts(context, candidates);
        if (oldKeys.Count > 0)
        {
            var issues = new List<TeacherAcademicResearchAdjustmentIssue>();
            foreach (var conflict in oldKeys)
            {
                var matches = rows.Where(x => x.Target.UniversityId == conflict.UniversityId
                    && x.Target.PeriodKey == conflict.PeriodKey);
                foreach (var row in matches)
                {
                    string reason;
                    try { boundary.EnsureNoOldKeyConflict(conflict.UniversityId, row.Target.UniversityKey,
                        new Dictionary<string, int> { [conflict.OldKey] = conflict.ExistingCount });
                        continue; }
                    catch (InvalidDataException ex) { reason = ex.Message; }
                    issues.Add(new(row.Original.OriginalRowNumber, conflict.UniversityId,
                        "學校代碼", conflict.UniversityId, reason,
                        Key(row.Target) + "|" + conflict.OldKey,
                        $"old_key={conflict.OldKey};count={conflict.ExistingCount}"));
                }
            }
            throw TeacherAcademicResearchAdjustmentValidationError.Create(issues);
        }
        var existing = table.ReadExisting(context, candidates);
        var inputKeys = candidates.Select(Key).ToHashSet();
        var duplicateKeys = existing.GroupBy(Key).Where(x => x.Count() > 1 && inputKeys.Contains(x.Key))
            .Select(x => x.Key).ToHashSet();
        if (duplicateKeys.Count > 0)
            throw TeacherAcademicResearchAdjustmentValidationError.Create(rows
                .Where(x => duplicateKeys.Contains(Key(x.Target)))
                .Select(x => Issue(x, "既存業務鍵重複", "database", "multiple rows")).ToArray());
        var lookup = existing.ToDictionary(Key);
        var planned = rows.Select(row =>
        {
            if (!lookup.TryGetValue(Key(row.Target), out var old)) return row;
            var previous = row.Target with { Adjustment = old.Adjustment, Payment = old.Payment,
                Agreement = old.Agreement, Active = old.Active };
            var state = boundary.ClassifyExisting(row.Target, previous);
            return row with { Status = state,
                Reason = state == "ignored" ? "同鍵同值，既存全部欄位保持" : "既存三欄與來源異值" };
        }).ToArray();
        var issuesChanged = new List<TeacherAcademicResearchAdjustmentIssue>();
        foreach (var row in planned.Where(x => x.Status == "rejected"))
        {
            var old = lookup[Key(row.Target)];
            if (row.Target.Adjustment != old.Adjustment)
                issuesChanged.Add(Issue(row, "既存異值", "是否調整", old.Adjustment));
            if (row.Target.Payment != old.Payment)
                issuesChanged.Add(Issue(row, "既存異值", "支給數額調整情形", old.Payment));
            if (row.Target.Agreement != old.Agreement)
                issuesChanged.Add(Issue(row, "既存異值", "經教師協議同意調整", old.Agreement));
        }
        if (issuesChanged.Count > 0) throw TeacherAcademicResearchAdjustmentValidationError.Create(issuesChanged);
        var inserts = planned.Where(x => x.Status == "ready").Select(x => x.Target).ToArray();
        if (inserts.Length > 0)
            table.Insert(context, inserts, _clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture));
        context.Commit();
        return new(0, "committed", planned.Select(x => x.Status == "ready"
            ? x with { Status = "written" } : x).ToArray(), inserts.Length);
    }

    private static TeacherAcademicResearchAdjustmentIssue Issue(
        TeacherAcademicResearchAdjustmentProcessRow row, string reason,
        string column, string existing)
    {
        var raw = column switch
        {
            "是否調整" => row.Original.OriginalCells[6],
            "支給數額調整情形" => row.Original.OriginalCells[7],
            "經教師協議同意調整" => row.Original.OriginalCells[8],
            _ => ""
        };
        return new(row.Original.OriginalRowNumber, row.Target.UniversityId,
            column, raw, reason, Key(row.Target), existing);
    }

    private static string Key(TeacherAcademicResearchAdjustmentTargetRow row)
        => string.Join("|", row.PeriodKey, row.DataSource, row.UniversityKey);
    private static string Key(TeacherAcademicResearchAdjustmentExistingProjection row)
        => string.Join("|", row.PeriodKey, row.DataSource, row.UniversityKey);
}
