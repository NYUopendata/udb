using System.Data;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public static class StudbSuspensionDataTable
{
    public const string TableName="dbo.STUDB_FOLLOW_UP_THE_STATUS_OF_CHINESE_DEGREE_SUSPENSION_STUDENT";
    public static DataTable Create(IEnumerable<StudbSuspensionDataModel> rows)
    {
        var table = CreateSchema();
        foreach (var row in rows) table.Rows.Add(row.RPT_SEQ, row.YEAR, row.DATA_SOURCE, row.UNIVERSITY_KEY, row.EDU_SYSTEM_ID, row.TOTAL_SUSPENSION_BY_YEAR, row.STUDY_IN_ORIGINAL_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR, row.STUDY_IN_OTHER_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR, row.NOT_STUDY_ON_FIRST_SEMISTER_OF_NEXT_YEAR, row.STUDY_IN_ORIGINAL_SAME_SYSTEM, row.STUDY_IN_ORIGINAL_DIFF_SYSTEM, row.STUDY_IN_OTHER_SAME_SYSTEM, row.STUDY_IN_OTHER_DIFF_SYSTEM, row.ACTIVE, row.TRX_DATE, row.TRX_USER_KEY, row.TRX_USER_SERIAL_KEY);
        return table;
    }
    private static DataTable CreateSchema()
    {
        var table=new DataTable(TableName);
        var rpt_seq = table.Columns.Add("RPT_SEQ", typeof(int));
        rpt_seq.AllowDBNull=false;
        var year = table.Columns.Add("YEAR", typeof(int));
        year.AllowDBNull=false;
        var data_source = table.Columns.Add("DATA_SOURCE", typeof(string));
        data_source.AllowDBNull=false;
        data_source.MaxLength=12;
        var university_key = table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        university_key.AllowDBNull=false;
        university_key.MaxLength=12;
        var edu_system_id = table.Columns.Add("EDU_SYSTEM_ID", typeof(string));
        edu_system_id.AllowDBNull=false;
        edu_system_id.MaxLength=12;
        var total_suspension_by_year = table.Columns.Add("TOTAL_SUSPENSION_BY_YEAR", typeof(int));
        total_suspension_by_year.AllowDBNull=false;
        var study_in_original_school_on_first_semister_of_next_year = table.Columns.Add("STUDY_IN_ORIGINAL_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR", typeof(int));
        study_in_original_school_on_first_semister_of_next_year.AllowDBNull=false;
        var study_in_other_school_on_first_semister_of_next_year = table.Columns.Add("STUDY_IN_OTHER_SCHOOL_ON_FIRST_SEMISTER_OF_NEXT_YEAR", typeof(int));
        study_in_other_school_on_first_semister_of_next_year.AllowDBNull=false;
        var not_study_on_first_semister_of_next_year = table.Columns.Add("NOT_STUDY_ON_FIRST_SEMISTER_OF_NEXT_YEAR", typeof(int));
        not_study_on_first_semister_of_next_year.AllowDBNull=false;
        var study_in_original_same_system = table.Columns.Add("STUDY_IN_ORIGINAL_SAME_SYSTEM", typeof(int));
        study_in_original_same_system.AllowDBNull=false;
        var study_in_original_diff_system = table.Columns.Add("STUDY_IN_ORIGINAL_DIFF_SYSTEM", typeof(int));
        study_in_original_diff_system.AllowDBNull=false;
        var study_in_other_same_system = table.Columns.Add("STUDY_IN_OTHER_SAME_SYSTEM", typeof(int));
        study_in_other_same_system.AllowDBNull=false;
        var study_in_other_diff_system = table.Columns.Add("STUDY_IN_OTHER_DIFF_SYSTEM", typeof(int));
        study_in_other_diff_system.AllowDBNull=false;
        var active = table.Columns.Add("ACTIVE", typeof(string));
        active.AllowDBNull=false;
        active.MaxLength=1;
        var trx_date = table.Columns.Add("TRX_DATE", typeof(string));
        trx_date.AllowDBNull=false;
        trx_date.MaxLength=19;
        var trx_user_key = table.Columns.Add("TRX_USER_KEY", typeof(string));
        trx_user_key.AllowDBNull=false;
        trx_user_key.MaxLength=12;
        var trx_user_serial_key = table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        trx_user_serial_key.AllowDBNull=false;
        return table;
    }
}
