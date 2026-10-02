using System.Data;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public static class StudbStudentStatisticsDataTable
{
    public const string TableName="dbo.STUDB_STUDENT_STATISTICS";
    public static DataTable Create(IEnumerable<StudbStudentStatisticsDataModel> rows)
    {
        var table=CreateSchema();
        foreach(var row in rows) table.Rows.Add(row.RPT_SEQ, row.STUDB_STUDENT_KEY, row.STUDB_STUDENT_SERIAL_KEY, row.YEAR, row.DATA_SOURCE, row.UNIVERSITY_KEY, row.EDU_SYSTEM_ID, row.COUNT, row.HAVE_DATA, row.ACTIVE, row.TRX_DATE, row.TRX_USER_KEY, row.TRX_USER_SERIAL_KEY);
        return table;
    }
    private static DataTable CreateSchema()
    {
        var table=new DataTable(TableName);
        var rpt_seq=table.Columns.Add("RPT_SEQ",typeof(int));
        rpt_seq.AllowDBNull=false;
        var studb_student_key=table.Columns.Add("STUDB_STUDENT_KEY",typeof(string));
        studb_student_key.AllowDBNull=false;
        studb_student_key.MaxLength=12;
        var studb_student_serial_key=table.Columns.Add("STUDB_STUDENT_SERIAL_KEY",typeof(int));
        studb_student_serial_key.AllowDBNull=false;
        var year=table.Columns.Add("YEAR",typeof(int));
        year.AllowDBNull=false;
        var data_source=table.Columns.Add("DATA_SOURCE",typeof(string));
        data_source.AllowDBNull=false;
        data_source.MaxLength=12;
        var university_key=table.Columns.Add("UNIVERSITY_KEY",typeof(string));
        university_key.AllowDBNull=false;
        university_key.MaxLength=12;
        var edu_system_id=table.Columns.Add("EDU_SYSTEM_ID",typeof(string));
        edu_system_id.AllowDBNull=false;
        edu_system_id.MaxLength=12;
        var count=table.Columns.Add("COUNT",typeof(int));
        count.AllowDBNull=false;
        var have_data=table.Columns.Add("HAVE_DATA",typeof(string));
        have_data.AllowDBNull=false;
        have_data.MaxLength=1;
        var active=table.Columns.Add("ACTIVE",typeof(string));
        active.AllowDBNull=false;
        active.MaxLength=1;
        var trx_date=table.Columns.Add("TRX_DATE",typeof(string));
        trx_date.AllowDBNull=false;
        trx_date.MaxLength=19;
        var trx_user_key=table.Columns.Add("TRX_USER_KEY",typeof(string));
        trx_user_key.AllowDBNull=false;
        trx_user_key.MaxLength=12;
        var trx_user_serial_key=table.Columns.Add("TRX_USER_SERIAL_KEY",typeof(int));
        trx_user_serial_key.AllowDBNull=false;
        return table;
    }
}
