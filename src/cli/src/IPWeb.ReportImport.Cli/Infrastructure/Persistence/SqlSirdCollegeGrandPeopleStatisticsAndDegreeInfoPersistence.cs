using System.Data;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public sealed class SqlSirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence(
    IAccountingDbContextFactory contextFactory,
    Func<DateTime>? clock = null,
    IReportBatchService? batch = null) : ISirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceResult Commit(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan writePlan,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest request)
    {
        using var context = contextFactory.Create();
        // 表冊批次：已遷移（有 BATCH_ID 欄）的表，寫入前確認單一學年度與來源，並取得 manifest 來源追溯。
        ReportBatchStart? batchStart = null;
        if (batch is not null && writePlan.Rows.Count > 0 && batch.HasBatchColumn(context, writePlan.TableName))
        {
            var years = writePlan.Rows.Select(r => r.Year).Distinct().ToArray();
            var sources = writePlan.Rows.Select(r => r.DataSource).Distinct(StringComparer.Ordinal).ToArray();
            if (years.Length != 1 || sources.Length != 1)
                throw new AccountingImportException([new("BatchScopeMixed", "一批只能有單一學年度與單一資料來源。", null, null)]);
            var (fileName, sha) = ReportBatchSourceManifest.Read(request.SourceManifestPath);
            batchStart = new(writePlan.TableName, years[0], null, sources[0], fileName, sha);
        }
        var trxDate = _clock().ToString("yyyy/MM/dd HH:mm:ss");
        var rptSeqOffset = ReadNextRptSeq(context, writePlan.TableName);
        var rows = writePlan.Rows.Select(row => new SirdCollegeGrandPeopleStatisticsAndDegreeInfoDataModel(
            RPT_SEQ: checked(row.RptSeq + rptSeqOffset),
            ACADEMIC_YEAR: row.Year,
            UNIVERSITY_KEY: row.UniversityKey,
            COLLEGE_NAME: row.CollegeName,
            ISCED_ID: row.DepartmentId,
            DEPARTMENT_NAME: row.DepartmentName,
            EDU_SYSTEM_ID: row.EducationSystemId,
            DEPARTMENT_GROUP: row.DepartmentGroup,
            DEGREE_CHINESE_NAME: row.DegreeChineseName,
            DEGREE_ENGLISH_NAME: row.DegreeEnglishName,
            DEGREE_ENGLISH_SHORT_NAME: row.DegreeEnglishShortName,
            GRADUATION_MALE_COUNT: row.GraduationMaleCount,
            GRADUATION_FEMALE_COUNT: row.GraduationFemaleCount,
            HAVE_DATA: row.HaveData,
            ACTIVE: row.Active,
            TRX_DATE: trxDate,
            TRX_USER_KEY: row.TransactionUserKey,
            TRX_USER_SERIAL_KEY: row.TransactionUserSerialKey,
            DATA_SOURCE: row.DataSource));

        using var table = SirdCollegeGrandPeopleStatisticsAndDegreeInfoDataTable.Create(rows);
        ReportBatchHandle? handle = null;
        if (batchStart is not null)
        {
            handle = batch!.Begin(context, batchStart);
            var column = table.Columns.Add("BATCH_ID", typeof(long));
            foreach (DataRow row in table.Rows) row[column] = handle.BatchId;
        }
        context.BulkInsert(table);
        if (handle is not null) batch!.Complete(context, handle, writePlan.Rows.Count);
        context.Commit();

        return new SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceResult(
            Provider: "mssql",
            TableName: writePlan.TableName,
            PreparedRowCount: writePlan.Rows.Count,
            CommittedRowCount: writePlan.Rows.Count,
            ArtifactPath: null,
            HasDatabaseSideEffects: true);
    }

    private static int ReadNextRptSeq(IAccountingDbContext context, string tableName)
    {
        if (string.IsNullOrWhiteSpace(tableName) || tableName.Any(static ch => !(char.IsLetterOrDigit(ch) || ch == '_')))
        {
            throw new InvalidOperationException($"Unsupported table name '{tableName}'.");
        }

        using var command = context.Connection.CreateCommand();
        command.Transaction = context.Transaction;
        command.CommandText = $"SELECT ISNULL(MAX([rpt_seq]), -1) + 1 FROM [dbo].[{tableName}]";
        var scalar = command.ExecuteScalar();
        return scalar switch
        {
            null or DBNull => 0,
            int value => value,
            long value => checked((int)value),
            short value => value,
            byte value => value,
            _ => Convert.ToInt32(scalar, System.Globalization.CultureInfo.InvariantCulture),
        };
    }
}
