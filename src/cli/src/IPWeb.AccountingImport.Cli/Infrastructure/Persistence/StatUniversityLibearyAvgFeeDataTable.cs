using System.Data;

namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public static class StatUniversityLibearyAvgFeeDataTable
{
    public const string TableName = "dbo.STAT_UNIVERSITY_LIBEARY_AVG_FEE";
    public static DataTable Create(IEnumerable<StatUniversityLibearyAvgFeeDataModel> rows)
    {
        var table = new DataTable(TableName);
        Add("RPT_SEQ", typeof(int), 4, false);
        Add("LIBEARY_AVG_FEE_KEY", typeof(string), 12, false);
        Add("LIBEARY_AVG_FEE_SERIAL_KEY", typeof(int), 4, false);
        Add("YEAR", typeof(int), 4, false);
        Add("DATA_SOURCE", typeof(string), 12, false);
        Add("UNIVERSITY_KEY", typeof(string), 12, false);
        Add("CURRENT_BOOK_FEE", typeof(decimal), 9, true);
        Add("CURRENT_STUDENT_COUNT", typeof(int), 4, false);
        Add("CURRENT_STUDENT_AVG_FEE", typeof(decimal), 9, true);
        Add("NEARLY_1_BOOK_FEE", typeof(decimal), 9, true);
        Add("NEARLY_1_STUDENT_COUNT", typeof(int), 4, false);
        Add("NEARLY_1_STUDENT_AVG_FEE", typeof(decimal), 9, true);
        Add("NEARLY_2_BOOK_FEE", typeof(decimal), 9, true);
        Add("NEARLY_2_STUDENT_COUNT", typeof(int), 4, false);
        Add("NEARLY_2_STUDENT_AVG_FEE", typeof(decimal), 9, true);
        Add("NEARLY_3_BOOK_FEE", typeof(decimal), 9, true);
        Add("HAVE_DATA", typeof(string), 1, false);
        Add("ACTIVE", typeof(string), 1, false);
        Add("TRX_DATE", typeof(string), 19, false);
        Add("TRX_USER_KEY", typeof(string), 12, false);
        Add("TRX_USER_SERIAL_KEY", typeof(int), 4, false);
        foreach (var r in rows)
            table.Rows.Add(r.RPT_SEQ, r.LIBEARY_AVG_FEE_KEY, r.LIBEARY_AVG_FEE_SERIAL_KEY, r.YEAR, r.DATA_SOURCE, r.UNIVERSITY_KEY, r.CURRENT_BOOK_FEE, r.CURRENT_STUDENT_COUNT, r.CURRENT_STUDENT_AVG_FEE, r.NEARLY_1_BOOK_FEE, r.NEARLY_1_STUDENT_COUNT, r.NEARLY_1_STUDENT_AVG_FEE, r.NEARLY_2_BOOK_FEE, r.NEARLY_2_STUDENT_COUNT, r.NEARLY_2_STUDENT_AVG_FEE, r.NEARLY_3_BOOK_FEE, r.HAVE_DATA, r.ACTIVE, r.TRX_DATE, r.TRX_USER_KEY, r.TRX_USER_SERIAL_KEY);
        return table;
        void Add(string name, Type type, int length, bool nullable)
        {
            var c = table.Columns.Add(name, type);
            c.AllowDBNull = nullable;
            if (type == typeof(string))
                c.MaxLength = length;
        }
    }
}
