using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class SirdDelayGraduationStatisticsDataTable
{
    public static DataTable Create(IEnumerable<SirdDelayGraduationStatisticsDataModel> rows)
    {
        var table = new DataTable("dbo.SIRD_DELAY_GRADUATION_STATISTICS");
        table.Columns.Add(new DataColumn("RPT_SEQ", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("DELAY_GRADUATION_KEY", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("DELAY_GRADUATION_SERIAL_KEY", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("RPT_MST_KEY", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("DATA_SOURCE", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("UNIVERSITY_KEY", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("COLLEGE_NAME", typeof(string)) { MaxLength = 100, AllowDBNull = false });
        table.Columns.Add(new DataColumn("ISCED_ID", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("DEPARTMENT_ID", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("DEPARTMENT_NAME", typeof(string)) { MaxLength = 100, AllowDBNull = false });
        table.Columns.Add(new DataColumn("SYSTEM_ID", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("GENDER", typeof(string)) { MaxLength = 10, AllowDBNull = false });
        table.Columns.Add(new DataColumn("STATUS", typeof(string)) { MaxLength = 1, AllowDBNull = false });
        table.Columns.Add(new DataColumn("DELAY_TIME", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("FACTOR", typeof(string)) { MaxLength = 2, AllowDBNull = false });
        table.Columns.Add(new DataColumn("COUNT", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("HAVE_DATA", typeof(string)) { MaxLength = 1, AllowDBNull = false });
        table.Columns.Add(new DataColumn("ACTIVE", typeof(string)) { MaxLength = 1, AllowDBNull = false });
        table.Columns.Add(new DataColumn("TRX_DATE", typeof(string)) { MaxLength = 19, AllowDBNull = false });
        table.Columns.Add(new DataColumn("TRX_USER_KEY", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("TRX_USER_SERIAL_KEY", typeof(int)) { AllowDBNull = false });

        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.DELAY_GRADUATION_KEY,
                row.DELAY_GRADUATION_SERIAL_KEY,
                row.RPT_MST_KEY,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.COLLEGE_NAME,
                row.ISCED_ID,
                row.DEPARTMENT_ID,
                row.DEPARTMENT_NAME,
                row.SYSTEM_ID,
                row.GENDER,
                row.STATUS,
                row.DELAY_TIME,
                row.FACTOR,
                row.COUNT,
                row.HAVE_DATA,
                row.ACTIVE,
                row.TRX_DATE,
                row.TRX_USER_KEY,
                row.TRX_USER_SERIAL_KEY);
        }

        return table;
    }
}
