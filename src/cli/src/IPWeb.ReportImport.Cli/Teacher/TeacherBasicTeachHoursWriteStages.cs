using System.Data;
using System.Globalization;
using Dapper;
using IPWeb.ReportImport.Cli.Infrastructure.Database;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed class TeacherBasicTeachHoursExistingProjection
{
    public int SerialNumber { get; set; }
    public string PeriodKey { get; set; } = "";
    public string DataSource { get; set; } = "";
    public string UniversityId { get; set; } = "";
    public string UniversityKey { get; set; } = "";
    public string Class { get; set; } = "";
    public decimal Hours { get; set; }
    public string Active { get; set; } = "";
}

public interface ITeacherBasicTeachHoursTableGateway
{
    IReadOnlyList<TeacherBasicTeachHoursIssue> ValidateReferences(
        IAccountingDbContext context, IReadOnlyList<TeacherBasicTeachHoursProcessRow> rows);
    IReadOnlyList<TeacherBasicTeachHoursExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherBasicTeachHoursTargetRow> rows);
    void Insert(IAccountingDbContext context,
        IReadOnlyList<TeacherBasicTeachHoursTargetRow> rows, string trxDate);
}

public sealed class TeacherBasicTeachHoursTableGateway : ITeacherBasicTeachHoursTableGateway
{
    public const string PeriodSql = """
        SELECT CAST([YEAR] AS varchar(4)) AS Year,
               CAST(SEMESTER AS varchar(2)) AS Semester, RPT_MST_KEY AS PeriodKey
        FROM dbo.SYS_RPT_MST WITH (UPDLOCK, HOLDLOCK)
        WHERE [YEAR] IN @Years AND SEMESTER IN @Semesters AND ACTIVE = 'Y'
        """;
    public const string SchoolSql = """
        SELECT UNIVERSITY_ID AS UniversityId, UNIVERSITY_KEY AS UniversityKey
        FROM dbo.SYS_B_UNIVERSITY WITH (UPDLOCK, HOLDLOCK)
        WHERE UNIVERSITY_ID IN @UniversityIds AND ACTIVE = 'Y'
          AND ISNULL(IS_OLD, 'N') <> 'Y'
        """;
    public const string ExistingSql = """
        SELECT r.serial_number AS SerialNumber, r.period_key AS PeriodKey,
               r.data_source AS DataSource, u.UNIVERSITY_ID AS UniversityId,
               r.university_key AS UniversityKey, r.class AS Class,
               r.hours AS Hours, r.active AS Active
        FROM dbo.sird_regular_teacher_teaching_hours r WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY = r.university_key
        WHERE r.period_key IN @PeriodKeys AND r.data_source IN @DataSources
          AND u.UNIVERSITY_ID IN @UniversityIds
        """;

    public IReadOnlyList<TeacherBasicTeachHoursIssue> ValidateReferences(
        IAccountingDbContext context, IReadOnlyList<TeacherBasicTeachHoursProcessRow> rows)
    {
        var periods = context.Connection.Query<PeriodProjection>(PeriodSql,
            new { Years = rows.Select(x => x.Original.OriginalCells[0]).Distinct().ToArray(), Semesters = new[] { "2", "1" } },
            context.Transaction).ToArray();
        var schools = context.Connection.Query<SchoolProjection>(SchoolSql,
            new { UniversityIds = rows.Select(x => x.Target.UniversityId).Distinct().ToArray() },
            context.Transaction).ToArray();
        var issues = new List<TeacherBasicTeachHoursIssue>();
        foreach (var row in rows)
        {
            var cells = row.Original.OriginalCells;
            var semester = cells[1] == "下" ? "2" : cells[1] == "上" ? "1" : cells[1];
            var period = periods.Where(x => x.Year == cells[0] && x.Semester == semester).ToArray();
            var school = schools.Where(x => x.UniversityId == row.Target.UniversityId).ToArray();
            if (period.Length != 1 || period[0].PeriodKey != row.Target.PeriodKey)
                issues.Add(new(row.Original.OriginalRowNumber, row.Target.DataSource, row.Target.UniversityId,
                    "學年度", cells[0] + "/" + semester, "交易內期間參照已變更或不唯一",
                    "", "", cells));
            if (school.Length != 1 || school[0].UniversityKey != row.Target.UniversityKey)
                issues.Add(new(row.Original.OriginalRowNumber, row.Target.DataSource, row.Target.UniversityId,
                    "學校代碼", row.Target.UniversityId, "交易內現行校參照已變更或不唯一",
                    "", "", cells));
        }
        return issues;
    }

    private sealed class PeriodProjection
    {
        public string Year { get; set; } = "";
        public string Semester { get; set; } = "";
        public string PeriodKey { get; set; } = "";
    }
    private sealed class SchoolProjection
    {
        public string UniversityId { get; set; } = "";
        public string UniversityKey { get; set; } = "";
    }

    public IReadOnlyList<TeacherBasicTeachHoursExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherBasicTeachHoursTargetRow> rows)
    {
        if (rows.Count == 0) return [];
        return context.Connection.Query<TeacherBasicTeachHoursExistingProjection>(ExistingSql,
            new { PeriodKeys = rows.Select(x => x.PeriodKey).Distinct().ToArray(),
                DataSources = rows.Select(x => x.DataSource).Distinct().ToArray(),
                UniversityIds = rows.Select(x => x.UniversityId).Distinct().ToArray() },
            context.Transaction).ToArray();
    }

    public void Insert(IAccountingDbContext context,
        IReadOnlyList<TeacherBasicTeachHoursTargetRow> rows, string trxDate)
    {
        using var data = CreateDataTable(rows, trxDate);
        context.BulkInsert(data);
    }

    public static DataTable CreateDataTable(
        IReadOnlyList<TeacherBasicTeachHoursTargetRow> rows, string trxDate)
    {
        if (trxDate.Length != 19) throw new InvalidDataException("教19交易日期長度不符 varchar(19)。");
        var table = new DataTable("dbo.sird_regular_teacher_teaching_hours");
        table.Columns.Add("serial_number", typeof(int));
        table.Columns.Add("period_key", typeof(string));
        table.Columns.Add("data_source", typeof(string));
        table.Columns.Add("university_key", typeof(string));
        table.Columns.Add("class", typeof(string));
        var hoursColumn = table.Columns.Add("hours", typeof(decimal));
        hoursColumn.AllowDBNull = false;
        table.Columns.Add("active", typeof(string));
        table.Columns.Add("trx_date", typeof(string));
        table.Columns.Add("trx_user", typeof(string));
        table.Columns.Add("trx_user_serial_key", typeof(int));
        foreach (var row in rows)
        {
            if (row.SerialNumber != 1 || row.PeriodKey.Length != 12
                || row.DataSource is not ("TVEDB" or "MOE" or "HEDB") || row.UniversityKey.Length != 12
                || !TeacherBasicTeachHoursContractBoundary.Classes.Contains(row.Class, StringComparer.Ordinal)
                || row.Hours < 0 || row.Hours > 99999999.99m || decimal.Round(row.Hours, 2) != row.Hours
                || row.Active != "N")
                throw new InvalidDataException("教19寫入模型違反正式欄位契約。");
            table.Rows.Add(1, row.PeriodKey, row.DataSource, row.UniversityKey, row.Class,
                row.Hours, "N", trxDate, "Robot", 1);
        }
        return table;
    }
}

public sealed record TeacherBasicTeachHoursCommitResult(int ExitCode, string TransactionStatus,
    IReadOnlyList<TeacherBasicTeachHoursProcessRow> Rows, int Written);

public sealed class SqlTeacherBasicTeachHoursPersistence(
    IAccountingDbContextFactory factory,
    ITeacherBasicTeachHoursTableGateway table,
    Func<DateTime>? clock = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public TeacherBasicTeachHoursCommitResult Commit(
        IReadOnlyList<TeacherBasicTeachHoursProcessRow> rows,
        TeacherBasicTeachHoursContractBoundary boundary)
    {
        using var context = factory.Create();
        var referenceIssues = table.ValidateReferences(context, rows);
        if (referenceIssues.Count > 0)
            throw TeacherBasicTeachHoursValidationError.Create(referenceIssues);
        var existing = table.ReadExisting(context, rows.Select(x => x.Target).ToArray());
        var planned = new List<TeacherBasicTeachHoursProcessRow>(rows.Count);
        var issues = new List<TeacherBasicTeachHoursIssue>();
        foreach (var group in rows.GroupBy(x => (x.Target.PeriodKey, x.Target.DataSource, x.Target.UniversityId)))
        {
            var incoming = group.Select(x => x.Target).ToArray();
            var old = existing.Where(x => x.PeriodKey == group.Key.PeriodKey
                && x.DataSource == group.Key.DataSource && x.UniversityId == group.Key.UniversityId).ToArray();
            var current = old.Where(x => x.UniversityKey == incoming[0].UniversityKey)
                .Select(ToTarget).ToArray();
            var oldKey = old.Where(x => x.UniversityKey != incoming[0].UniversityKey)
                .Select(ToTarget).ToArray();
            var state = oldKey.Length > 0 && group.Key.UniversityId != "0007" ? "rejected"
                : boundary.ClassifyOldKeyGroup(group.Key.UniversityId, incoming, oldKey, current);
            if (state == "rejected")
            {
                var detail = string.Join(";", old.Select(x => $"{x.UniversityKey}/{x.Class}/{x.Hours.ToString(CultureInfo.InvariantCulture)}/{x.Active}"));
                issues.AddRange(group.Select(x => new TeacherBasicTeachHoursIssue(
                    x.Original.OriginalRowNumber, x.Original.DataSource, x.Target.UniversityId,
                    "hours", x.Target.Hours.ToString(CultureInfo.InvariantCulture),
                    "既存職級不完整、異值或校碼舊鍵歧義", Key(x.Target), detail,
                    x.Original.OriginalCells)));
            }
            else
                planned.AddRange(group.Select(x => x with { Status = state,
                    Reason = state == "ignored_legacy_key" ? "完整同值舊鍵保留"
                        : state == "ignored" ? "同鍵同值，既存列保持" : "待新增" }));
        }
        if (issues.Count > 0) throw TeacherBasicTeachHoursValidationError.Create(issues);
        var inserts = planned.Where(x => x.Status == "inserted").Select(x => x.Target).ToArray();
        if (inserts.Length > 0)
            table.Insert(context, inserts, _clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture));
        context.Commit();
        return new(0, "committed", planned.Select(x => x.Status == "inserted"
            ? x with { Status = "written", Reason = "已新增 ACTIVE=N" } : x).ToArray(), inserts.Length);
    }

    private static TeacherBasicTeachHoursTargetRow ToTarget(TeacherBasicTeachHoursExistingProjection x)
        => new(x.SerialNumber, x.PeriodKey, x.DataSource, x.UniversityId,
            x.UniversityKey, x.Class, x.Hours, x.Active);
    private static string Key(TeacherBasicTeachHoursTargetRow x)
        => string.Join("|", x.SerialNumber, x.PeriodKey, x.DataSource, x.UniversityKey, x.Class);
}
