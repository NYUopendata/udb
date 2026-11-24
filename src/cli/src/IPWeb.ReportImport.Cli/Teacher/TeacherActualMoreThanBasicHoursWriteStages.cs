using System.Data;
using System.Globalization;
using Dapper;
using IPWeb.ReportImport.Cli.Infrastructure.Database;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed class TeacherActualMoreThanBasicHoursExistingProjection
{
    public int SerialNumber { get; set; }
    public string PeriodKey { get; set; } = "";
    public string DataSource { get; set; } = "";
    public string UniversityId { get; set; } = "";
    public string UniversityKey { get; set; } = "";
    public string IsOld { get; set; } = "";
    public string IscedId { get; set; } = "";
    public string DepartmentName { get; set; } = "";
    public string Class { get; set; } = "";
    public string Reasons { get; set; } = "";
    public int Count { get; set; }
    public string Active { get; set; } = "";
}

public sealed record TeacherActualMoreThanBasicHoursDepartmentStorage(
    string TypeName, int MaxLength, string CollationName);

public interface ITeacherActualMoreThanBasicHoursTableGateway
{
    TeacherActualMoreThanBasicHoursDepartmentStorage? ReadDepartmentStorage(IAccountingDbContext context);
    IReadOnlyList<TeacherActualMoreThanBasicHoursIssue> ValidateReferences(
        IAccountingDbContext context, IReadOnlyList<TeacherActualMoreThanBasicHoursProcessGroup> groups);
    IReadOnlyList<TeacherActualMoreThanBasicHoursExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow> rows);
    void Insert(IAccountingDbContext context,
        IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow> rows, string trxDate);
}

public sealed class TeacherActualMoreThanBasicHoursTableGateway : ITeacherActualMoreThanBasicHoursTableGateway
{
    public const string DepartmentStorageSql = """
        SELECT t.name AS TypeName, CAST(c.max_length AS int) AS MaxLength,
               c.collation_name AS CollationName
        FROM sys.columns c
        JOIN sys.types t ON t.user_type_id = c.user_type_id
        WHERE c.object_id = OBJECT_ID('dbo.sird_regular_teacher_teaching_hours_greater_then_rules')
          AND c.name = 'department_name'
        """;

    public TeacherActualMoreThanBasicHoursDepartmentStorage? ReadDepartmentStorage(
        IAccountingDbContext context)
        => context.Connection.QuerySingleOrDefault<TeacherActualMoreThanBasicHoursDepartmentStorage>(
            DepartmentStorageSql, transaction: context.Transaction);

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
               r.university_key AS UniversityKey, ISNULL(u.IS_OLD, 'N') AS IsOld,
               r.isced_id AS IscedId, r.department_name AS DepartmentName,
               r.class AS Class, r.reasons AS Reasons, r.[count] AS [Count], r.active AS Active
        FROM dbo.sird_regular_teacher_teaching_hours_greater_then_rules r WITH (UPDLOCK, HOLDLOCK)
        JOIN dbo.SYS_B_UNIVERSITY u WITH (UPDLOCK, HOLDLOCK) ON u.UNIVERSITY_KEY = r.university_key
        WHERE r.period_key IN @PeriodKeys AND r.data_source IN @DataSources
          AND u.UNIVERSITY_ID IN @UniversityIds
        """;

    public IReadOnlyList<TeacherActualMoreThanBasicHoursIssue> ValidateReferences(
        IAccountingDbContext context, IReadOnlyList<TeacherActualMoreThanBasicHoursProcessGroup> groups)
    {
        var periods = context.Connection.Query<PeriodProjection>(PeriodSql,
            new { Years = groups.SelectMany(x => x.Originals).Select(x => x.OriginalCells[0]).Distinct().ToArray(), Semesters = new[] { "2", "1" } },
            context.Transaction).ToArray();
        var schools = context.Connection.Query<SchoolProjection>(SchoolSql,
            new { UniversityIds = groups.Select(x => x.Targets[0].UniversityId).Distinct().ToArray() },
            context.Transaction).ToArray();
        var issues = new List<TeacherActualMoreThanBasicHoursIssue>();
        foreach (var group in groups)
        {
            var target = group.Targets[0];
            foreach (var source in group.Originals)
            {
                var cells = source.OriginalCells;
                var semester = cells[1] == "下" ? "2" : cells[1] == "上" ? "1" : cells[1];
                var period = periods.Where(x => x.Year == cells[0] && x.Semester == semester).ToArray();
                var school = schools.Where(x => x.UniversityId == target.UniversityId).ToArray();
                if (period.Length != 1 || period[0].PeriodKey != target.PeriodKey)
                    issues.Add(new(source.OriginalRowNumber, source.DataSource, "學年度",
                        cells[0] + "/" + semester, "交易內期間參照已變更或不唯一", cells));
                if (school.Length != 1 || school[0].UniversityKey != target.UniversityKey)
                    issues.Add(new(source.OriginalRowNumber, source.DataSource, "學校代碼",
                        target.UniversityId, "交易內現行校參照已變更或不唯一", cells));
            }
        }
        return issues;
    }

    public IReadOnlyList<TeacherActualMoreThanBasicHoursExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow> rows)
    {
        if (rows.Count == 0) return [];
        var names = TeacherDepartmentStorageComparison.ReadStoredNames(context,
            "dbo.sird_regular_teacher_teaching_hours_greater_then_rules", rows.Select(x => x.DepartmentName));
        var sourceNames = TeacherDepartmentStorageComparison.BuildSourceLookup(names, rows.Select(x =>
            new TeacherDepartmentComparisonKey(x.PeriodKey, x.DataSource, x.UniversityId, x.IscedId, x.DepartmentName, x.Class)));
        var existing = context.Connection.Query<TeacherActualMoreThanBasicHoursExistingProjection>(ExistingSql,
            new { PeriodKeys = rows.Select(x => x.PeriodKey).Distinct().ToArray(),
                DataSources = rows.Select(x => x.DataSource).Distinct().ToArray(),
                UniversityIds = rows.Select(x => x.UniversityId).Distinct().ToArray() },
            context.Transaction).ToArray();
        foreach (var item in existing)
        {
            var key = new TeacherDepartmentComparisonKey(item.PeriodKey, item.DataSource, item.UniversityId,
                item.IscedId, item.DepartmentName, item.Class);
            item.DepartmentName = sourceNames.GetValueOrDefault(key) ?? item.DepartmentName;
        }
        return existing;
    }

    public void Insert(IAccountingDbContext context,
        IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow> rows, string trxDate)
    {
        using var data = CreateDataTable(rows, trxDate);
        context.BulkInsert(data);
    }

    public static DataTable CreateDataTable(
        IReadOnlyList<TeacherActualMoreThanBasicHoursTargetRow> rows, string trxDate)
    {
        if (trxDate.Length != 19) throw new InvalidDataException("教20-1交易日期長度不符 varchar(19)。");
        var table = new DataTable("dbo.sird_regular_teacher_teaching_hours_greater_then_rules");
        table.Columns.Add("serial_number", typeof(int));
        table.Columns.Add("period_key", typeof(string));
        table.Columns.Add("data_source", typeof(string));
        table.Columns.Add("university_key", typeof(string));
        table.Columns.Add("isced_id", typeof(string));
        table.Columns.Add("department_name", typeof(string));
        table.Columns.Add("class", typeof(string));
        table.Columns.Add("reasons", typeof(string));
        var count = table.Columns.Add("count", typeof(int));
        count.AllowDBNull = false;
        table.Columns.Add("active", typeof(string));
        table.Columns.Add("trx_date", typeof(string));
        table.Columns.Add("trx_user", typeof(string));
        table.Columns.Add("trx_user_serial_key", typeof(int));
        foreach (var row in rows)
        {
            if (row.SerialNumber != 1 || row.PeriodKey.Length != 12
                || row.DataSource is not ("TVEDB" or "MOE" or "HEDB") || row.UniversityKey.Length != 12
                || row.IscedId.Length is < 1 or > 12 || row.DepartmentName.Length is < 1 or > 150
                || row.Class is not ("Prof" or "Associate Prof" or "Assistant Prof" or "Lecturer")
                || row.Reason is < 1 or > 4 || row.Count < 0 || row.Active != "N")
                throw new InvalidDataException("教20-1寫入模型違反正式欄位契約。");
            table.Rows.Add(1, row.PeriodKey, row.DataSource, row.UniversityKey, row.IscedId,
                row.DepartmentName, row.Class, row.Reason.ToString(CultureInfo.InvariantCulture),
                row.Count, "N", trxDate, "Robot", 1);
        }
        return table;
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
}

public sealed record TeacherActualMoreThanBasicHoursCommitResult(int ExitCode,
    string TransactionStatus, IReadOnlyList<TeacherActualMoreThanBasicHoursProcessGroup> Groups, int Written);

public sealed class SqlTeacherActualMoreThanBasicHoursPersistence(
    IAccountingDbContextFactory factory,
    ITeacherActualMoreThanBasicHoursTableGateway table,
    Func<DateTime>? clock = null,
    IPWeb.ReportImport.Cli.Infrastructure.Batch.IReportBatchService? batch = null,
    string? sourceManifestPath = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public TeacherActualMoreThanBasicHoursCommitResult Commit(
        IReadOnlyList<TeacherActualMoreThanBasicHoursProcessGroup> groups,
        TeacherActualMoreThanBasicHoursContractBoundary boundary)
    {
        using var context = factory.Create();
        var referenceIssues = table.ValidateReferences(context, groups);
        if (referenceIssues.Count > 0)
            throw TeacherActualMoreThanBasicHoursValidationError.Create(referenceIssues);
        // 表冊批次：已遷移時每批為完整快照，不與既有資料比對（D1）。
        var batchTargets = groups.SelectMany(x => x.Targets).ToArray();
        var batchStart = IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Prepare(batch, context, "sird_regular_teacher_teaching_hours_greater_then_rules", batchTargets.Length,
            batchTargets.Select(x => x.PeriodKey).Distinct(StringComparer.Ordinal).Select(k => batch!.ResolveReportPeriod(context, k)),
            batchTargets.Select(x => x.DataSource), sourceManifestPath, allowCrossYear: true);
        var existing = batchStart is not null ? [] : table.ReadExisting(context, groups.SelectMany(x => x.Targets).ToArray());
        var planned = new List<TeacherActualMoreThanBasicHoursProcessGroup>(groups.Count);
        var issues = new List<TeacherActualMoreThanBasicHoursIssue>();
        foreach (var group in groups)
        {
            var target = group.Targets[0];
            var matched = existing.Where(x => x.PeriodKey == target.PeriodKey
                && x.DataSource == target.DataSource && x.UniversityId == target.UniversityId
                && x.IscedId == target.IscedId && x.DepartmentName == target.DepartmentName
                && x.Class == target.Class).ToArray();
            var current = matched.Where(x => x.UniversityKey == target.UniversityKey).ToArray();
            var old = matched.Where(x => x.UniversityKey != target.UniversityKey).ToArray();
            var validOld = target.UniversityId == "0007" && old.All(x => x.IsOld == "Y"
                && x.UniversityId == "0007");
            var malformed = matched.Any(x => !int.TryParse(x.Reasons, NumberStyles.None,
                CultureInfo.InvariantCulture, out var reason) || reason is < 1 or > 4);
            var state = malformed || (old.Length > 0 && !validOld) ? "rejected"
                : boundary.ClassifyOldKeyGroup(target.UniversityId, group.Targets,
                    old.Select(ToTarget).ToArray(), current.Select(ToTarget).ToArray());
            if (state == "rejected")
                issues.AddRange(group.Originals.Select(x => new TeacherActualMoreThanBasicHoursIssue(
                    x.OriginalRowNumber, x.DataSource, "count", "",
                    "既存四原因不完整、異值或校碼舊鍵歧義", x.OriginalCells)));
            else planned.Add(group with { Status = state,
                Reason = state == "ignored_legacy_key" ? "完整同值舊鍵保留"
                    : state == "ignored" ? "同鍵同值，既存列保持" : "待新增" });
        }
        if (issues.Count > 0) throw TeacherActualMoreThanBasicHoursValidationError.Create(issues);
        var inserts = planned.Where(x => x.Status == "inserted").SelectMany(x => x.Targets).ToArray();
        if (inserts.Length > 0)
        {
            var batchTrxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
            table.Insert(context, inserts, batchTrxDate);
            var batchHandle = IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.BeginAndStampByFilter(batch, context, batchStart, "sird_regular_teacher_teaching_hours_greater_then_rules",
                "period_key IN @Periods AND data_source IN @Sources AND trx_date = @TrxDate",
                new { Periods = inserts.Select(x => x.PeriodKey).Distinct().ToArray(), Sources = inserts.Select(x => x.DataSource).Distinct().ToArray(), TrxDate = batchTrxDate },
                inserts.Length);
            IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Complete(batch, context, batchHandle, inserts.Length);
        }
        context.Commit();
        return new(0, "committed", planned.Select(x => x.Status == "inserted"
            ? x with { Status = "written", Reason = "已新增 ACTIVE=N" } : x).ToArray(), inserts.Length);
    }

    private static TeacherActualMoreThanBasicHoursTargetRow ToTarget(
        TeacherActualMoreThanBasicHoursExistingProjection x)
        => new(x.SerialNumber, x.PeriodKey, x.DataSource, x.UniversityId, x.UniversityKey,
            x.IscedId, x.DepartmentName, x.Class,
            int.Parse(x.Reasons, CultureInfo.InvariantCulture), x.Count, x.Active);
}
