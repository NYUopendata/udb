using System.Data;
using System.Globalization;
using Dapper;
using IPWeb.ReportImport.Cli.Infrastructure.Database;

namespace IPWeb.ReportImport.Cli.Teacher;

public sealed class TeacherReducingTeachingHoursExisting
{
    public int SerialNumber { get; set; }
    public string PeriodKey { get; set; } = "";
    public string DataSource { get; set; } = "";
    public string UniversityId { get; set; } = "";
    public string UniversityKey { get; set; } = "";
    public string IscedId { get; set; } = "";
    public string DepartmentName { get; set; } = "";
    public string Class { get; set; } = "";
    public int Reasons { get; set; }
    public decimal Hours { get; set; }
    public string Active { get; set; } = "";
}

public interface ITeacherReducingTeachingHoursTableGateway
{
    void ValidateReferences(IAccountingDbContext context,
        IReadOnlyList<TeacherReducingTeachingHoursProcessRow> rows);
    IReadOnlyList<TeacherReducingTeachingHoursExisting> ReadExisting(IAccountingDbContext context,
        IReadOnlyList<TeacherReducingTeachingHoursTargetRow> rows);
    void Insert(IAccountingDbContext context,
        IReadOnlyList<TeacherReducingTeachingHoursTargetRow> rows, string trxDate);
}

public sealed class TeacherReducingTeachingHoursTableGateway : ITeacherReducingTeachingHoursTableGateway
{
    private sealed class PeriodReference
    {
        public string Year { get; set; } = "";
        public string Semester { get; set; } = "";
        public string PeriodKey { get; set; } = "";
    }
    private sealed class SchoolReference
    {
        public string UniversityId { get; set; } = "";
        public string UniversityKey { get; set; } = "";
    }

    public void ValidateReferences(IAccountingDbContext context,
        IReadOnlyList<TeacherReducingTeachingHoursProcessRow> rows)
    {
        const string periodSql = """
            SELECT CAST([YEAR] AS varchar(4)) AS Year,
                CAST(SEMESTER AS varchar(2)) AS Semester, RPT_MST_KEY AS PeriodKey
            FROM dbo.SYS_RPT_MST WITH (UPDLOCK, HOLDLOCK)
            WHERE [YEAR] IN @Years AND SEMESTER IN (1,2) AND ACTIVE='Y'
            """;
        const string schoolSql = """
            SELECT UNIVERSITY_ID AS UniversityId, UNIVERSITY_KEY AS UniversityKey
            FROM dbo.SYS_B_UNIVERSITY WITH (UPDLOCK, HOLDLOCK)
            WHERE UNIVERSITY_ID IN @Codes AND ACTIVE='Y' AND ISNULL(IS_OLD,'N')<>'Y'
            """;
        var periods = context.Connection.Query<PeriodReference>(periodSql, new { Years = rows.Select(x => (x.Original.FlatCells ?? x.Original.OriginalCells)[0]).Distinct().ToArray() }, transaction: context.Transaction).ToArray();
        var schools = context.Connection.Query<SchoolReference>(schoolSql,
            new { Codes = rows.Select(x => x.Target.UniversityId).Distinct().ToArray() }, context.Transaction).ToArray();
        foreach (var item in rows)
        {
            var row = item.Target;
            var source = item.Original.FlatCells ?? item.Original.OriginalCells;
            var semester = source[1] == "下" ? "2" : source[1] == "上" ? "1" : source[1];
            var expected = (source[0], semester);
            var period = periods.Where(x => (x.Year, x.Semester) == expected).ToArray();
            if (period.Length != 1 || period[0].PeriodKey != row.PeriodKey)
                throw new InvalidDataException("教21-1 交易內期間參照已變更或不唯一。");
            var school = schools.Where(x => x.UniversityId == row.UniversityId).ToArray();
            if (school.Length != 1 || school[0].UniversityKey != row.UniversityKey)
                throw new InvalidDataException("教21-1 交易內現行學校參照已變更或不唯一。");
        }
    }

    public IReadOnlyList<TeacherReducingTeachingHoursExisting> ReadExisting(IAccountingDbContext context,
        IReadOnlyList<TeacherReducingTeachingHoursTargetRow> rows)
    {
        const string sql = """
            SELECT r.serial_number AS SerialNumber,r.period_key AS PeriodKey,r.data_source AS DataSource,
                u.UNIVERSITY_ID AS UniversityId,r.university_key AS UniversityKey,
                r.isced_id AS IscedId,r.department_name AS DepartmentName,r.class AS Class,
                r.reasons AS Reasons,r.hours AS Hours,r.active AS Active
            FROM dbo.sird_regular_teacher_reducing_teaching_hours r WITH (UPDLOCK,HOLDLOCK)
            JOIN dbo.SYS_B_UNIVERSITY u ON u.UNIVERSITY_KEY=r.university_key
            WHERE r.period_key IN @PeriodKeys AND r.data_source IN @DataSources
                AND u.UNIVERSITY_ID IN @UniversityIds
            """;
        var names = TeacherDepartmentStorageComparison.ReadStoredNames(context,
            "dbo.sird_regular_teacher_reducing_teaching_hours", rows.Select(x => x.DepartmentName));
        var sourceNames = TeacherDepartmentStorageComparison.BuildSourceLookup(names, rows.Select(x =>
            new TeacherDepartmentComparisonKey(x.PeriodKey, x.DataSource, x.UniversityId, x.IscedId, x.DepartmentName, x.Class)));
        var existing = context.Connection.Query<TeacherReducingTeachingHoursExisting>(sql,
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
        IReadOnlyList<TeacherReducingTeachingHoursTargetRow> rows, string trxDate)
    {
        using var table = CreateDataTable(rows, trxDate);
        context.BulkInsert(table);
    }

    public static DataTable CreateDataTable(
        IReadOnlyList<TeacherReducingTeachingHoursTargetRow> rows, string trxDate)
    {
        if (trxDate.Length != 19) throw new InvalidDataException("教21-1 交易日期長度不符。");
        var table = new DataTable("dbo.sird_regular_teacher_reducing_teaching_hours");
        table.Columns.Add("serial_number", typeof(int));
        table.Columns.Add("period_key", typeof(string));
        table.Columns.Add("data_source", typeof(string));
        table.Columns.Add("university_key", typeof(string));
        table.Columns.Add("isced_id", typeof(string));
        table.Columns.Add("department_name", typeof(string));
        table.Columns.Add("class", typeof(string));
        table.Columns.Add("reasons", typeof(int));
        table.Columns.Add("hours", typeof(decimal));
        table.Columns.Add("active", typeof(string));
        table.Columns.Add("trx_date", typeof(string));
        table.Columns.Add("trx_user", typeof(string));
        table.Columns.Add("trx_user_serial_key", typeof(int));
        foreach (var x in rows)
        {
            if (x.SerialNumber != 1 || x.PeriodKey.Length != 12
                || x.DataSource is not ("MOE" or "TVEDB" or "HEDB") || x.UniversityKey.Length != 12
                || x.IscedId.Length > 12 || (x.IscedId.Length == 0 && x.DataSource != "HEDB") || x.DepartmentName.Length is < 1 or > 150
                || x.Class is not ("Prof" or "Associate Prof" or "Assistant Prof" or "lecturer")
                || x.Reasons is < 1 or > 8 || x.Hours < 0 || x.Hours > 99999999.99m
                || decimal.Round(x.Hours, 2) != x.Hours || x.Active != "N")
                throw new InvalidDataException("教21-1 寫入模型違反正式欄位契約。");
            table.Rows.Add(1, x.PeriodKey, x.DataSource, x.UniversityKey, x.IscedId,
                x.DepartmentName, x.Class, x.Reasons, x.Hours, "N", trxDate, "Robot", 1);
        }
        return table;
    }
}

public sealed record TeacherReducingTeachingHoursCommitResult(
    IReadOnlyList<TeacherReducingTeachingHoursProcessRow> Rows, int Written);

public sealed class SqlTeacherReducingTeachingHoursPersistence(
    IAccountingDbContextFactory factory,
    ITeacherReducingTeachingHoursTableGateway table,
    Func<DateTime>? clock = null,
    IPWeb.ReportImport.Cli.Infrastructure.Batch.IReportBatchService? batch = null,
    string? sourceManifestPath = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public TeacherReducingTeachingHoursCommitResult Commit(
        IReadOnlyList<TeacherReducingTeachingHoursProcessRow> rows,
        TeacherReducingTeachingHoursContractBoundary boundary)
    {
        using var context = factory.Create();
        var targets = rows.Select(x => x.Target).ToArray();
        table.ValidateReferences(context, rows);
        // 表冊批次：已遷移時每批為完整快照，不與既有資料比對（D1）。
        var batchTargets = targets;
        var batchStart = IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Prepare(batch, context, "sird_regular_teacher_reducing_teaching_hours", batchTargets.Length,
            batchTargets.Select(x => x.PeriodKey).Distinct(StringComparer.Ordinal).Select(k => batch!.ResolveReportPeriod(context, k)),
            batchTargets.Select(x => x.DataSource), sourceManifestPath, allowCrossYear: true);
        var existing = batchStart is not null ? [] : table.ReadExisting(context, targets);
        var status = new Dictionary<(string, string, string, string, string, string), string>();
        var issues = new List<TeacherReducingTeachingHoursIssue>();
        foreach (var group in rows.GroupBy(x => (x.Target.PeriodKey, x.Target.DataSource,
                     x.Target.UniversityId, x.Target.IscedId, x.Target.DepartmentName, x.Target.Class)))
        {
            var key = group.Key;
            var old = existing.Where(x => x.PeriodKey == key.PeriodKey
                && x.DataSource == key.DataSource && x.UniversityId == key.UniversityId
                && x.IscedId == key.IscedId && x.DepartmentName == key.DepartmentName
                && x.Class == key.Class).ToArray();
            var current = old.Where(x => x.UniversityKey == group.First().Target.UniversityKey)
                .Select(ToTarget).ToArray();
            var legacy = old.Where(x => x.UniversityKey != group.First().Target.UniversityKey)
                .Select(ToTarget).ToArray();
            var state = boundary.ClassifyExistingGroup(group.Select(x => x.Target).ToArray(), legacy, current);
            status.Add(key, state);
            if (state == "rejected")
                issues.AddRange((group.First().Originals ?? [group.First().Original]).Select(original => new TeacherReducingTeachingHoursIssue(original.OriginalRowNumber, key.DataSource, key.UniversityId,
                    "hours", string.Join("|", group.OrderBy(x => x.Target.Reasons).Select(x => x.Target.Hours)),
                    "既存八原因缺筆、異值或舊校鍵歧義", original.OriginalCells,
                    string.Join("|", key.PeriodKey, key.DataSource, key.UniversityId, key.IscedId,
                        key.DepartmentName, key.Class),
                    string.Join(";", old.OrderBy(x => x.UniversityKey).ThenBy(x => x.Reasons)
                        .Select(x => x.UniversityKey + ":" + x.Reasons + "=" + x.Hours)))));
        }
        if (issues.Count > 0) throw TeacherReducingTeachingHoursValidationError.Create(issues);
        var planned = rows.Select(x => x with { Status = status[(x.Target.PeriodKey, x.Target.DataSource,
            x.Target.UniversityId, x.Target.IscedId, x.Target.DepartmentName, x.Target.Class)] }).ToArray();
        var inserts = planned.Where(x => x.Status == "inserted").Select(x => x.Target).ToArray();
        if (inserts.Length > 0)
        {
            var batchTrxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
            table.Insert(context, inserts, batchTrxDate);
            var batchHandle = IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.BeginAndStampByFilter(batch, context, batchStart, "sird_regular_teacher_reducing_teaching_hours",
                "period_key IN @Periods AND data_source IN @Sources AND trx_date = @TrxDate",
                new { Periods = inserts.Select(x => x.PeriodKey).Distinct().ToArray(), Sources = inserts.Select(x => x.DataSource).Distinct().ToArray(), TrxDate = batchTrxDate },
                inserts.Length);
            IPWeb.ReportImport.Cli.Infrastructure.Batch.ReportBatchScope.Complete(batch, context, batchHandle, inserts.Length);
        }
        context.Commit();
        return new(planned.Select(x => x.Status == "inserted" ? x with { Status = "written" } : x).ToArray(),
            inserts.Length);
    }

    private static TeacherReducingTeachingHoursTargetRow ToTarget(TeacherReducingTeachingHoursExisting x)
        => new(x.SerialNumber, x.PeriodKey, x.DataSource, x.UniversityId, x.UniversityKey,
            x.IscedId, x.DepartmentName, x.Class, x.Reasons, x.Hours, x.Active);
}
