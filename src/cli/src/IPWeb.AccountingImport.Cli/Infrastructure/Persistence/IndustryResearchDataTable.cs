using System.Data;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public static class IndustryResearchDataTable
{
    public const string TableName = "dbo.SIRD_INDUSTRY_COOPERATIVE_RESEARCH_PROJECT";
    public static DataTable Create(IEnumerable<IndustryResearchDataModel> rows)
    {
        var table = new DataTable(TableName);
        Add("RPT_SEQ",typeof(int)); Add("RESEARCH_PROJECT_KEY",typeof(string),12); Add("RESEARCH_PROJECT_SERIAL_KEY",typeof(int));
        Add("DATA_SOURCE",typeof(string),12); Add("YEAR",typeof(int)); Add("UNIVERSITY_KEY",typeof(string),12);
        Add("FUND_CATEGORY",typeof(string),12); Add("PROJECT_CATEGORY",typeof(string),12); Add("NT",typeof(decimal));
        Add("HAVE_DATA",typeof(string),1); Add("ACTIVE",typeof(string),1); Add("TRX_DATE",typeof(string),19);
        Add("TRX_USER_KEY",typeof(string),12); Add("TRX_USER_SERIAL_KEY",typeof(int)); Add("REPRESENTATIVE_UNIT",typeof(string),100,true);
        foreach (var r in rows)
            table.Rows.Add(r.RPT_SEQ,r.RESEARCH_PROJECT_KEY,r.RESEARCH_PROJECT_SERIAL_KEY,r.DATA_SOURCE,r.YEAR,r.UNIVERSITY_KEY,
                r.FUND_CATEGORY,r.PROJECT_CATEGORY,r.NT,r.HAVE_DATA,r.ACTIVE,r.TRX_DATE,r.TRX_USER_KEY,r.TRX_USER_SERIAL_KEY,(object?)r.REPRESENTATIVE_UNIT ?? DBNull.Value);
        return table;

        void Add(string name,Type type,int length=-1,bool nullable=false)
        {
            var column=table.Columns.Add(name,type); column.AllowDBNull=nullable;
            if(type==typeof(string)) column.MaxLength=length;
        }
    }
}
