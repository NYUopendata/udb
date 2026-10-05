using System.Data;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class MemberOfTheBoardRelativesByBloodDataTable
{
    public const string TableName = "dbo.sird_member_of_the_board_relatives_by_blood";
    public static DataTable Create(IEnumerable<MemberOfTheBoardRelativesByBloodDataModel> rows)
    {
        var t = new DataTable(TableName); Add("rpt_seq", typeof(int), 4); Add("serial_number", typeof(int), 4); Add("data_source", typeof(string), 25); Add("year", typeof(int), 4); Add("university_key", typeof(string), 25); Add("count", typeof(int), 4); Add("active", typeof(string), 1); Add("trx_date", typeof(string), 19); Add("trx_user", typeof(string), 12); Add("trx_user_serial_key", typeof(int), 4);
        foreach (var x in rows) t.Rows.Add(x.rpt_seq, x.serial_number, x.data_source, x.year, x.university_key, x.count, x.active, x.trx_date, x.trx_user, x.trx_user_serial_key);
        return t;
        void Add(string name, Type type, int length) { var column = t.Columns.Add(name, type); column.AllowDBNull = false; if (type == typeof(string)) column.MaxLength = length; }
    }
}
