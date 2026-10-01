using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class SirdStudySituationStatisticsDataTable
{
    public static DataTable Create(IEnumerable<SirdStudySituationStatisticsDataModel> rows)
    {
        var table = new DataTable("dbo.SIRD_STUDY_SITUATION_STATISTICS");
        table.Columns.Add(new DataColumn("RPT_SEQ", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("STUDY_SITUATION_KEY", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("STUDY_SITUATION_SERIAL_KEY", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("RPT_MST_KEY", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("DATA_SOURCE", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("UNIVERSITY_KEY", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("ISCED_ID", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("EXTERNAL_DEPARTMENT_ID", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("DEPARTMENT_ID", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("DEPARTMENT_NAME", typeof(string)) { MaxLength = 100, AllowDBNull = false });
        table.Columns.Add(new DataColumn("SYSTEM_ID", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("STUDEY_KIND", typeof(string)) { MaxLength = 30, AllowDBNull = false });
        table.Columns.Add(new DataColumn("GENDER", typeof(string)) { MaxLength = 30, AllowDBNull = false });
        table.Columns.Add(new DataColumn("COUNT", typeof(int)) { AllowDBNull = true });
        table.Columns.Add(new DataColumn("HAVE_DATA", typeof(string)) { MaxLength = 1, AllowDBNull = false });
        table.Columns.Add(new DataColumn("ACTIVE", typeof(string)) { MaxLength = 1, AllowDBNull = false });
        table.Columns.Add(new DataColumn("TRX_DATE", typeof(string)) { MaxLength = 19, AllowDBNull = false });
        table.Columns.Add(new DataColumn("TRX_USER_KEY", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("TRX_USER_SERIAL_KEY", typeof(int)) { AllowDBNull = false });

        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.STUDY_SITUATION_KEY,
                row.STUDY_SITUATION_SERIAL_KEY,
                row.RPT_MST_KEY,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.ISCED_ID,
                row.EXTERNAL_DEPARTMENT_ID,
                row.DEPARTMENT_ID,
                row.DEPARTMENT_NAME,
                row.SYSTEM_ID,
                row.STUDEY_KIND,
                row.GENDER,
                row.COUNT.HasValue ? row.COUNT.Value : DBNull.Value,
                row.HAVE_DATA,
                row.ACTIVE,
                row.TRX_DATE,
                row.TRX_USER_KEY,
                row.TRX_USER_SERIAL_KEY);
        }

        return table;
    }
}
