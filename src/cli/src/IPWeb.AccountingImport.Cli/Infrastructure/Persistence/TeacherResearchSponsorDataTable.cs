using System.Data;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public static class TeacherResearchSponsorDataTable
{
    public const string TableName="dbo.SIRD_TEACHER_RESEARCH_SPONSOR";
    public static DataTable Create(IEnumerable<TeacherResearchSponsorDataModel> rows)
    {
        var table=new DataTable(TableName);
        Add("RPT_SEQ",typeof(int));Add("RESEARCH_SPONSOR_KEY",typeof(string),12);Add("RESEARCH_SPONSOR_SERIAL_KEY",typeof(int));
        Add("YEAR",typeof(int));Add("DATA_SOURCE",typeof(string),12);Add("UNIVERSITY_KEY",typeof(string),12);
        Add("DEPARTMENT_ID",typeof(string),12,true);Add("ISCED_ID",typeof(string),12,true);Add("DEPARTMENT_NAME",typeof(string),150);
        Add("DIRECTOR_TYPE",typeof(string),20);Add("DIRECTOR",typeof(string),50,true);Add("PROJECT_ID",typeof(string),100,true);
        Add("PROJECT_NAME",typeof(string),800);Add("SPONSOR",typeof(string),12);Add("DOLLAR",typeof(int));
        Add("HAVE_DATA",typeof(string),1);Add("ACTIVE",typeof(string),1);Add("TRX_DATE",typeof(string),19);
        Add("TRX_USER_KEY",typeof(string),12);Add("TRX_USER_SERIAL_KEY",typeof(int));
        foreach(var r in rows)table.Rows.Add(r.RPT_SEQ,r.RESEARCH_SPONSOR_KEY,r.RESEARCH_SPONSOR_SERIAL_KEY,r.YEAR,r.DATA_SOURCE,r.UNIVERSITY_KEY,
            (object?)r.DEPARTMENT_ID??DBNull.Value,(object?)r.ISCED_ID??DBNull.Value,r.DEPARTMENT_NAME,r.DIRECTOR_TYPE,
            (object?)r.DIRECTOR??DBNull.Value,(object?)r.PROJECT_ID??DBNull.Value,r.PROJECT_NAME,r.SPONSOR,r.DOLLAR,r.HAVE_DATA,r.ACTIVE,r.TRX_DATE,r.TRX_USER_KEY,r.TRX_USER_SERIAL_KEY);
        return table;
        void Add(string name,Type type,int length=-1,bool nullable=false)
        {var column=table.Columns.Add(name,type);column.AllowDBNull=nullable;if(type==typeof(string))column.MaxLength=length;}
    }
}
