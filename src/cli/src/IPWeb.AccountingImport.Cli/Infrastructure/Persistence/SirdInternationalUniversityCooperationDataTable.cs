using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class SirdInternationalUniversityCooperationDataTable
{
    public static DataTable Create(IEnumerable<SirdInternationalUniversityCooperationDataModel> rows)
    {
        var table = new DataTable("dbo.SIRD_INTERNATIONAL_UNIVERSITY_COOPERATION");
        table.Columns.Add(new DataColumn("RPT_SEQ", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("COOPERATION_KEY", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("COOPERATION_SERIAL_KEY", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("YEAR", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("DATA_SOURCE", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("UNIVERSITY_KEY", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("NATION_ID", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("COUNT", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("HAVE_DATA", typeof(string)) { MaxLength = 1, AllowDBNull = false });
        table.Columns.Add(new DataColumn("ACTIVE", typeof(string)) { MaxLength = 1, AllowDBNull = false });
        table.Columns.Add(new DataColumn("TRX_DATE", typeof(string)) { MaxLength = 19, AllowDBNull = false });
        table.Columns.Add(new DataColumn("TRX_USER_KEY", typeof(string)) { MaxLength = 12, AllowDBNull = false });
        table.Columns.Add(new DataColumn("TRX_USER_SERIAL_KEY", typeof(int)) { AllowDBNull = false });
        table.Columns.Add(new DataColumn("ITEM_TYPE", typeof(string)) { MaxLength = 50, AllowDBNull = false });

        foreach (var row in rows)
        {
            table.Rows.Add(
                row.RPT_SEQ,
                row.COOPERATION_KEY,
                row.COOPERATION_SERIAL_KEY,
                row.YEAR,
                row.DATA_SOURCE,
                row.UNIVERSITY_KEY,
                row.NATION_ID,
                row.COUNT,
                row.HAVE_DATA,
                row.ACTIVE,
                row.TRX_DATE,
                row.TRX_USER_KEY,
                row.TRX_USER_SERIAL_KEY,
                row.ITEM_TYPE);
        }

        return table;
    }
}
