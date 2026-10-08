using System.Data;
using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
using IPWeb.AccountingImport.Cli.Queries;

namespace IPWeb.AccountingImport.Cli.Teacher;

public sealed record TeacherGrowthRatePreparedRow(TeacherGrowthRateTargetRow Source, string UniversityKey);
public sealed record TeacherGrowthRateWritePlan(string SourceSha256, IReadOnlyList<TeacherGrowthRatePreparedRow> Rows);

public sealed class TeacherGrowthRatePrepareWriteStage(IUniversityQueryService universities)
{
    public TeacherGrowthRateWritePlan Execute(IReadOnlyList<TeacherGrowthRateTargetRow> rows, string sourceSha256)
    {
        if (rows.Count == 0) throw new InvalidDataException("教6 write plan is empty.");
        var resolved = new List<TeacherGrowthRatePreparedRow>(rows.Count);
        var seenKeys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            UniversityKeyDto? university;
            try { university = universities.GetUniversityKey(row.UniversityId); }
            catch (InvalidOperationException ex)
            { throw new InvalidDataException($"教6來源第 {row.OriginalRowNumber} 列學校代碼非唯一。", ex); }
            if (string.IsNullOrWhiteSpace(university?.UNIVERSITY_KEY))
                throw new InvalidDataException($"教6來源第 {row.OriginalRowNumber} 列學校代碼查無唯一來源主檔。");
            if (!seenKeys.Add(university.UNIVERSITY_KEY))
                throw new InvalidDataException($"教6來源第 {row.OriginalRowNumber} 列重複對應同一來源主檔學校。");
            resolved.Add(new(row, university.UNIVERSITY_KEY));
        }
        return new(sourceSha256, resolved);
    }
}

public interface ITeacherGrowthRateTableGateway
{
    bool AnyExisting(IAccountingDbContext context, IReadOnlyList<TeacherGrowthRatePreparedRow> rows);
    void Insert(IAccountingDbContext context, IReadOnlyList<TeacherGrowthRatePreparedRow> rows, string[] keys, string trxDate);
}

public sealed class TeacherGrowthRateTableGateway : ITeacherGrowthRateTableGateway
{
    public const string AnyExistingSql = """
        SELECT TOP (1) 1
        FROM dbo.STAT_REGULAR_TEACHER_GROWTH_RATE WITH (TABLOCKX, HOLDLOCK)
        WHERE [YEAR] = @Year AND DATA_SOURCE = @DataSource AND REGULAR = @Regular
          AND UNIVERSITY_KEY IN @UniversityKeys
        """;

    public bool AnyExisting(IAccountingDbContext context, IReadOnlyList<TeacherGrowthRatePreparedRow> rows)
        => context.Connection.ExecuteScalar<int?>(AnyExistingSql,
            new { Year = 114, DataSource = "STAT", Regular = "Full",
                UniversityKeys = rows.Select(r => r.UniversityKey).ToArray() },
            context.Transaction) is not null;

    public void Insert(IAccountingDbContext context, IReadOnlyList<TeacherGrowthRatePreparedRow> rows,
        string[] keys, string trxDate)
    {
        using var data = CreateDataTable(rows, keys, trxDate);
        context.BulkInsert(data);
    }

    public static DataTable CreateDataTable(IReadOnlyList<TeacherGrowthRatePreparedRow> rows,
        string[] keys, string trxDate)
    {
        if (rows.Count != keys.Length) throw new InvalidDataException("教6 sequence key count differs from row count.");
        if (trxDate.Length != 19) throw new InvalidDataException("教6 TRX_DATE format is invalid.");
        var table = new DataTable("dbo.STAT_REGULAR_TEACHER_GROWTH_RATE");
        table.Columns.Add("TEACHER_GROWTH_RATE_KEY", typeof(string));
        table.Columns.Add("TEACHER_GROWTH_RATE_SERIAL_KEY", typeof(int));
        table.Columns.Add("YEAR", typeof(int));
        table.Columns.Add("DATA_SOURCE", typeof(string));
        table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        table.Columns.Add("REGULAR", typeof(string));
        table.Columns.Add("CURRENT_TEACHER_COUNT", typeof(int));
        table.Columns.Add("NEARLY_1_TEACHER_COUNT", typeof(int));
        table.Columns.Add("NEARLY_2_TEACHER_COUNT", typeof(int));
        table.Columns.Add("NEARLY_3_TEACHER_COUNT", typeof(int));
        table.Columns.Add("CURRENT_GROWTH_RATE", typeof(decimal));
        table.Columns.Add("NEARLY_1_GROWTH_RATE", typeof(decimal));
        table.Columns.Add("NEARLY_2_GROWTH_RATE", typeof(decimal));
        table.Columns.Add("HAVE_DATA", typeof(string));
        table.Columns.Add("ACTIVE", typeof(string));
        table.Columns.Add("TRX_DATE", typeof(string));
        table.Columns.Add("TRX_USER_KEY", typeof(string));
        table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        for (var i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            var source = row.Source;
            if (string.IsNullOrWhiteSpace(keys[i]) || keys[i].Length > 12
                || string.IsNullOrWhiteSpace(row.UniversityKey) || row.UniversityKey.Length > 12
                || source.Year != 114 || source.DataSource != "STAT" || source.Regular != "Full"
                || source.HaveData != "Y" || source.Active != "N")
                throw new InvalidDataException($"教6來源第 {source.OriginalRowNumber} 列寫入計畫無效。");
            table.Rows.Add(keys[i], 1, source.Year, source.DataSource, row.UniversityKey, source.Regular,
                source.CurrentCount, source.Nearly1Count, source.Nearly2Count, source.Nearly3Count,
                source.CurrentRate, source.Nearly1Rate, source.Nearly2Rate,
                "Y", "N", trxDate, "Robot", 1);
        }
        return table;
    }
}

public sealed class SqlTeacherGrowthRatePersistence(
    IAccountingDbContextFactory factory, ISysSequenceService sequence,
    ITeacherGrowthRateTableGateway table, Func<DateTime>? clock = null)
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public int Commit(TeacherGrowthRateWritePlan plan)
    {
        if (plan.Rows.Count == 0 || plan.Rows.Any(r => r.Source.Year != 114
                || r.Source.DataSource != "STAT" || r.Source.Regular != "Full")
            || plan.Rows.Select(r => r.UniversityKey).Distinct(StringComparer.Ordinal).Count() != plan.Rows.Count)
            throw new InvalidDataException("教6 write plan is empty, mixed, or duplicated.");
        using var context = factory.Create();
        if (table.AnyExisting(context, plan.Rows))
            throw new InvalidDataException("教6同年度、來源、學校與專任類別已有 raw 資料；整批拒絕重匯。");
        var keys = sequence.GetsysKey(context, "SEQ_RPT", plan.Rows.Count);
        if (keys.Length != plan.Rows.Count) throw new InvalidOperationException("SEQ_RPT returned wrong key count.");
        var date = _clock().ToString("yyyy/MM/dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        table.Insert(context, plan.Rows, keys, date);
        context.Commit();
        return plan.Rows.Count;
    }
}
