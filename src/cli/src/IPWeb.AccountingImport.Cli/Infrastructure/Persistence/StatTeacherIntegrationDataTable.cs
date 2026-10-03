using System.Data;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class StatTeacherIntegrationDataTable
{
    public static DataTable Create(IEnumerable<StatTeacherIntegrationDataModel> rows)
    {
        var table = new DataTable("dbo.STAT_TEACHER_INTEGATION_STATISTICS");
        var rpt_seq = table.Columns.Add("RPT_SEQ", typeof(int));
        rpt_seq.AllowDBNull = false;
        var stat_teacher_key = table.Columns.Add("STAT_TEACHER_KEY", typeof(string));
        stat_teacher_key.AllowDBNull = false;
        stat_teacher_key.MaxLength = 12;
        var stat_teacher_serial_key = table.Columns.Add("STAT_TEACHER_SERIAL_KEY", typeof(int));
        stat_teacher_serial_key.AllowDBNull = false;
        var rpt_mst_key = table.Columns.Add("RPT_MST_KEY", typeof(string));
        rpt_mst_key.AllowDBNull = false;
        rpt_mst_key.MaxLength = 12;
        var data_source = table.Columns.Add("DATA_SOURCE", typeof(string));
        data_source.AllowDBNull = false;
        data_source.MaxLength = 12;
        var university_key = table.Columns.Add("UNIVERSITY_KEY", typeof(string));
        university_key.AllowDBNull = false;
        university_key.MaxLength = 12;
        var department_id = table.Columns.Add("DEPARTMENT_ID", typeof(string));
        department_id.AllowDBNull = false;
        department_id.MaxLength = 12;
        var department_name = table.Columns.Add("DEPARTMENT_NAME", typeof(string));
        department_name.AllowDBNull = false;
        department_name.MaxLength = 150;
        var nation_id = table.Columns.Add("NATION_ID", typeof(string));
        nation_id.AllowDBNull = false;
        nation_id.MaxLength = 5;
        var official_post = table.Columns.Add("OFFICIAL_POST", typeof(string));
        official_post.AllowDBNull = false;
        official_post.MaxLength = 5;
        var age = table.Columns.Add("AGE", typeof(int));
        age.AllowDBNull = false;
        var regular = table.Columns.Add("REGULAR", typeof(string));
        regular.AllowDBNull = false;
        regular.MaxLength = 12;
        var education = table.Columns.Add("EDUCATION", typeof(string));
        education.AllowDBNull = false;
        education.MaxLength = 5;
        var teacher_kind = table.Columns.Add("TEACHER_KIND", typeof(string));
        teacher_kind.AllowDBNull = false;
        teacher_kind.MaxLength = 30;
        var contract_rank = table.Columns.Add("CONTRACT_RANK", typeof(string));
        contract_rank.AllowDBNull = false;
        contract_rank.MaxLength = 30;
        var gender = table.Columns.Add("GENDER", typeof(string));
        gender.AllowDBNull = false;
        gender.MaxLength = 10;
        var count = table.Columns.Add("COUNT", typeof(int));
        count.AllowDBNull = false;
        var have_data = table.Columns.Add("HAVE_DATA", typeof(string));
        have_data.AllowDBNull = false;
        have_data.MaxLength = 1;
        var active = table.Columns.Add("ACTIVE", typeof(string));
        active.AllowDBNull = false;
        active.MaxLength = 1;
        var trx_date = table.Columns.Add("TRX_DATE", typeof(string));
        trx_date.AllowDBNull = false;
        trx_date.MaxLength = 19;
        var trx_user_key = table.Columns.Add("TRX_USER_KEY", typeof(string));
        trx_user_key.AllowDBNull = false;
        trx_user_key.MaxLength = 12;
        var trx_user_serial_key = table.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
        trx_user_serial_key.AllowDBNull = false;
        foreach (var r in rows) table.Rows.Add(r.RPT_SEQ, r.STAT_TEACHER_KEY, r.STAT_TEACHER_SERIAL_KEY, r.RPT_MST_KEY, r.DATA_SOURCE, r.UNIVERSITY_KEY, r.DEPARTMENT_ID, r.DEPARTMENT_NAME, r.NATION_ID, r.OFFICIAL_POST, r.AGE, r.REGULAR, r.EDUCATION, r.TEACHER_KIND, r.CONTRACT_RANK, r.GENDER, r.COUNT, r.HAVE_DATA, r.ACTIVE, r.TRX_DATE, r.TRX_USER_KEY, r.TRX_USER_SERIAL_KEY);
        return table;
    }
}
