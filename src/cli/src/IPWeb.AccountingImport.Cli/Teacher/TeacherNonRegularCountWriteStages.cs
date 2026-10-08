using System.Data;
using System.Globalization;
using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed class TeacherNonRegularCountExistingProjection
{
    public string UniversityKey { get; set; } = "";
    public string DataSource { get; set; } = "";
    public string TeacherType { get; set; } = "";
    public int RegularTeacher { get; set; }
    public int NonRegularTeacher { get; set; }
    public int Prof { get; set; }
    public int Ap { get; set; }
    public int AsstProf { get; set; }
    public int Instructor { get; set; }
    public string Ratio { get; set; } = "";
    public int SerialKey { get; set; }
    public string HaveData { get; set; } = "";
}

public interface ITeacherNonRegularCountTableGateway
{
    IReadOnlyList<TeacherNonRegularCountExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherNonRegularCountTargetRow> rows);
    void Insert(IAccountingDbContext context, IReadOnlyList<TeacherNonRegularCountTargetRow> rows,
        string[] keys, string trxDate);
}

public sealed class TeacherNonRegularCountTableGateway : ITeacherNonRegularCountTableGateway
{
    public const string ExistingSql = """
        SELECT UNIVERSITY_KEY AS UniversityKey, DATA_SOURCE AS DataSource,
               TeacherType, REGULAR_TEACHER AS RegularTeacher,
               NON_REGULAR_TEACHER AS NonRegularTeacher, NON_REGULAR_PROF AS Prof,
               NON_REGULAR_AP AS Ap, NON_REGULAR_ASST_PROF AS AsstProf,
               NON_REGULAR_INSTRUCTOR AS Instructor, NON_REGULAR_RATIO AS Ratio,
               NON_REGULAR_TEACHER_SERIAL_KEY AS SerialKey, HAVE_DATA AS HaveData
        FROM dbo.MOE_NON_REGULAR_TEACHER_STATISTICS WITH (UPDLOCK, HOLDLOCK)
        WHERE [YEAR] = 114 AND DATA_SOURCE = 'MOE' AND UNIVERSITY_KEY IN @UniversityKeys
        """;

    public IReadOnlyList<TeacherNonRegularCountExistingProjection> ReadExisting(
        IAccountingDbContext context, IReadOnlyList<TeacherNonRegularCountTargetRow> rows)
    {
        if (rows.Count == 0) return [];
        return context.Connection.Query<TeacherNonRegularCountExistingProjection>(ExistingSql,
            new { UniversityKeys = rows.Select(x => x.UniversityKey).Distinct().ToArray() },
            context.Transaction).ToArray();
    }

    public void Insert(IAccountingDbContext context, IReadOnlyList<TeacherNonRegularCountTargetRow> rows,
        string[] keys, string trxDate)
    {
        using var table = CreateDataTable(rows, keys, trxDate);
        context.BulkInsert(table);
    }

    public static DataTable CreateDataTable(IReadOnlyList<TeacherNonRegularCountTargetRow> rows,
        string[] keys, string trxDate)
    {
        if (rows.Count != keys.Length || trxDate.Length != 19)
            throw new InvalidDataException("教11配號數或交易日期不符合契約。");
        var table = new DataTable("dbo.MOE_NON_REGULAR_TEACHER_STATISTICS");
        table.Columns.Add("NON_REGULAR_TEACHER_KEY", typeof(string));
        table.Columns.Add("NON_REGULAR_TEACHER_SERIAL_KEY", typeof(int));
        table.Columns.Add("YEAR", typeof(int));
        table.Columns.Add("DATA_SOURCE", typeof(string));
        table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        table.Columns.Add("REGULAR_TEACHER", typeof(int));
        table.Columns.Add("NON_REGULAR_PROF", typeof(int));
        table.Columns.Add("NON_REGULAR_AP", typeof(int));
        table.Columns.Add("NON_REGULAR_ASST_PROF", typeof(int));
        table.Columns.Add("NON_REGULAR_INSTRUCTOR", typeof(int));
        table.Columns.Add("NON_REGULAR_TEACHER", typeof(int));
        table.Columns.Add("NON_REGULAR_RATIO", typeof(string));
        table.Columns.Add("HAVE_DATA", typeof(string));
        table.Columns.Add("ACTIVE", typeof(string));
        table.Columns.Add("TRX_DATE", typeof(string));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        table.Columns.Add("TeacherType", typeof(string));
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            if (keys[i].Length != 12 || row.UniversityKey.Length != 12
                || row.DataSource != "MOE"
                || row.TeacherType is not ("Project" or "Technical" or "TechnicalTeacher")
                || row.Ratio.Length > 6)
                throw new InvalidDataException("教11寫入計畫鍵值、分類或比率無效。");
            table.Rows.Add(keys[i], 1, 114, "MOE", row.UniversityKey,
                row.RegularTeacher, row.Prof, row.Ap, row.AsstProf, row.Instructor,
                row.NonRegularTeacher, row.Ratio, "Y", "N", trxDate, "Robot", 1,
                row.TeacherType);
        }
        return table;
    }
}

public sealed record TeacherNonRegularCountCommitResult(
    int ExitCode, string TransactionStatus,
    IReadOnlyList<TeacherNonRegularCountProcessRow> Rows, int Written);

public sealed class SqlTeacherNonRegularCountPersistence(
    IAccountingDbContextFactory factory, ISysSequenceService sequence,
    ITeacherNonRegularCountTableGateway table,
    Func<DateTime>? clock = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public TeacherNonRegularCountCommitResult Commit(
        IReadOnlyList<TeacherNonRegularCountProcessRow> rows,
        TeacherNonRegularCountContractBoundary boundary)
    {
        var candidates = rows.Where(x => x.Target is not null).Select(x => x.Target!).ToArray();
        if (candidates.Length == 0) return new(0, "committed", rows, 0);
        using var context = factory.Create();
        TeacherNonRegularCountProcessRow[]? planned = null;
        try
        {
            var existing = table.ReadExisting(context, candidates);
            var lookup = existing.ToDictionary(x => (x.UniversityKey, x.DataSource, x.TeacherType));
            planned = rows.Select(row =>
            {
                if (row.Target is null) return row;
                if (!lookup.TryGetValue((row.Target.UniversityKey, row.Target.DataSource,
                        row.Target.TeacherType), out var old)) return row;
                var comparison = old.SerialKey == 1 && old.HaveData == "Y"
                    ? boundary.ClassifyExisting(row.Target, new(row.Target.UniversityId,
                        old.UniversityKey, old.DataSource, old.TeacherType, old.RegularTeacher,
                        old.NonRegularTeacher, old.Prof, old.Ap, old.AsstProf, old.Instructor,
                        old.Ratio)) : "rejected";
                return row with { Status = comparison,
                    Reason = comparison == "ignored" ? "正式自然鍵已存在且業務值相同，保留既存列"
                        : DifferenceReason(row.Target, old) };
            }).ToArray();
            if (planned.Any(x => x.Status == "rejected"))
                return new(2, "rejected", planned, 0);
            var inserts = planned.Where(x => x.Status == "ready")
                .Select(x => x.Target!).ToArray();
            if (inserts.Length > 0)
            {
                var keys = sequence.GetsysKey(context, "SEQ_RPT", inserts.Length);
                if (keys.Length != inserts.Length)
                    throw new InvalidOperationException("教11 SEQ_RPT 配號數不符。");
                var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss", CultureInfo.InvariantCulture);
                table.Insert(context, inserts, keys, trxDate);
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

    private static string DifferenceReason(TeacherNonRegularCountTargetRow incoming,
        TeacherNonRegularCountExistingProjection existing)
    {
        var differences = new List<string>();
        static void Add<T>(List<string> output, string name, T oldValue, T newValue)
        {
            if (!EqualityComparer<T>.Default.Equals(oldValue, newValue))
                output.Add($"{name}: 既存={oldValue}, 候選={newValue}");
        }
        Add(differences, "REGULAR_TEACHER", existing.RegularTeacher, incoming.RegularTeacher);
        Add(differences, "NON_REGULAR_TEACHER", existing.NonRegularTeacher, incoming.NonRegularTeacher);
        Add(differences, "NON_REGULAR_PROF", existing.Prof, incoming.Prof);
        Add(differences, "NON_REGULAR_AP", existing.Ap, incoming.Ap);
        Add(differences, "NON_REGULAR_ASST_PROF", existing.AsstProf, incoming.AsstProf);
        Add(differences, "NON_REGULAR_INSTRUCTOR", existing.Instructor, incoming.Instructor);
        if (!decimal.TryParse(existing.Ratio, NumberStyles.Number, CultureInfo.InvariantCulture, out var oldRatio)
            || !decimal.TryParse(incoming.Ratio, NumberStyles.Number,
                CultureInfo.InvariantCulture, out var newRatio) || oldRatio != newRatio)
            differences.Add($"NON_REGULAR_RATIO: 既存={existing.Ratio}, 候選={incoming.Ratio}");
        Add(differences, "NON_REGULAR_TEACHER_SERIAL_KEY", existing.SerialKey, 1);
        Add(differences, "HAVE_DATA", existing.HaveData, "Y");
        return "正式自然鍵已存在但值不同，整批拒絕；" + string.Join("；", differences);
    }
}
