using System.Data;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class IntellectualPropertyDataTable
{
    public const string TableName = "dbo.SIRD_INTELLECTUAL_PROPERTY_STATISTICS";
    public static DataTable Create(IEnumerable<IntellectualPropertyDataModel> rows)
    {
        var table=new DataTable(TableName);
        Add("RPT_SEQ",typeof(int));Add("INTELLECTUAL_KEY",typeof(string),12);Add("INTELLECTUAL_SERIAL_KEY",typeof(int));
        Add("DATA_SOURCE",typeof(string),12);Add("YEAR",typeof(int));Add("UNIVERSITY_KEY",typeof(string),12);
        Add("ORGANIZE",typeof(string),12,true);Add("DOLLAR",typeof(decimal));Add("HAVE_DATA",typeof(string),1);
        Add("ACTIVE",typeof(string),1);Add("TRX_DATE",typeof(string),19);Add("TRX_USER_KEY",typeof(string),12);
        Add("TRX_USER_SERIAL_KEY",typeof(int));Add("KIND",typeof(string),50);Add("COMMENT",typeof(string),400,true);
        Add("REPRESENTATIVE_UNIT",typeof(string),100,true);
        foreach(var r in rows) table.Rows.Add(r.RPT_SEQ,r.INTELLECTUAL_KEY,r.INTELLECTUAL_SERIAL_KEY,r.DATA_SOURCE,r.YEAR,r.UNIVERSITY_KEY,
            (object?)r.ORGANIZE??DBNull.Value,r.DOLLAR,r.HAVE_DATA,r.ACTIVE,r.TRX_DATE,r.TRX_USER_KEY,r.TRX_USER_SERIAL_KEY,r.KIND,
            (object?)r.COMMENT??DBNull.Value,(object?)r.REPRESENTATIVE_UNIT??DBNull.Value);
        return table;
        void Add(string name,Type type,int length=-1,bool nullable=false)
        {var c=table.Columns.Add(name,type);c.AllowDBNull=nullable;if(type==typeof(string))c.MaxLength=length;}
    }
}
