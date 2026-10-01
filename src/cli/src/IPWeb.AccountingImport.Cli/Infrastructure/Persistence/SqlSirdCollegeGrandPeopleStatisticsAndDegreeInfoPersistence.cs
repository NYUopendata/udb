using System.Data;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Student;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlSirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence(
    IAccountingDbContextFactory contextFactory,
    Func<DateTime>? clock = null) : ISirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistence
{
    private readonly Func<DateTime> _clock = clock ?? (() => DateTime.Now);

    public SirdCollegeGrandPeopleStatisticsAndDegreeInfoPersistenceResult Commit(
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoWritePlan writePlan,
        SirdCollegeGrandPeopleStatisticsAndDegreeInfoImportRequest request)
    {
        using var context = contextFactory.Create();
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

        context.BulkInsert(SirdCollegeGrandPeopleStatisticsAndDegreeInfoDataTable.Create(rows));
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
