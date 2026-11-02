using System.Data;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public static class ResearchAuthorizationDataTable
{
 public const string TableName="dbo.SIRD_RESEARCH_AUTHORIZATION_STATISTICS";
 public static DataTable Create(IEnumerable<ResearchAuthorizationDataModel> rows)
 {
  var table=new DataTable(TableName);
  Add("RPT_SEQ",typeof(int));Add("RESEARCH_AUTH_KEY",typeof(string),12);Add("RESEARCH_AUTH_SERIAL_KEY",typeof(int));
  Add("DATA_SOURCE",typeof(string),12);Add("YEAR",typeof(int));Add("UNIVERSITY_KEY",typeof(string),12);
  Add("INVESTIGATE",typeof(string),12);Add("TYPE",typeof(string),12);Add("COUNT",typeof(int));
  Add("HAVE_DATA",typeof(string),1);Add("ACTIVE",typeof(string),1);Add("TRX_DATE",typeof(string),19);
  Add("TRX_USER_KEY",typeof(string),12);Add("TRX_USER_SERIAL_KEY",typeof(int));Add("REPRESENTATIVE_UNIT",typeof(string),100,true);
  foreach(var r in rows)table.Rows.Add(r.RPT_SEQ,r.RESEARCH_AUTH_KEY,r.RESEARCH_AUTH_SERIAL_KEY,r.DATA_SOURCE,r.YEAR,r.UNIVERSITY_KEY,
   r.INVESTIGATE,r.TYPE,r.COUNT,r.HAVE_DATA,r.ACTIVE,r.TRX_DATE,r.TRX_USER_KEY,r.TRX_USER_SERIAL_KEY,(object?)r.REPRESENTATIVE_UNIT??DBNull.Value);
  return table;
  void Add(string name,Type type,int length=-1,bool nullable=false)
  {var column=table.Columns.Add(name,type);column.AllowDBNull=nullable;if(type==typeof(string))column.MaxLength=length;}
 }
}
