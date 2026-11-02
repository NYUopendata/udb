using System.Data;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public static class SpinOutDataTable
{
 public const string MainTableName="dbo.sird_spin_out_and_cooperative_info";
 public const string EmployeeTableName="dbo.sird_spin_out_and_cooperative_employees";
 public static DataTable CreateMain(IEnumerable<SpinOutMainDataModel> rows)
 {
  var table=new DataTable(MainTableName);
  Add("rpt_seq",typeof(int),-1);
  Add("serial_number",typeof(int),-1);
  Add("year",typeof(int),-1);
  Add("id",typeof(string),20);
  Add("data_source",typeof(string),12);
  Add("university_key",typeof(string),12);
  Add("category",typeof(int),-1);
  Add("count",typeof(int),-1);
  Add("investment",typeof(decimal),-1);
  Add("feedback_fund",typeof(decimal),-1);
  Add("active",typeof(string),1);
  Add("trx_date",typeof(string),19);
  Add("trx_user",typeof(string),12);
  Add("trx_user_serial_key",typeof(int),-1);
  foreach(var r in rows)table.Rows.Add(r.rpt_seq,r.serial_number,r.year,r.id,r.data_source,r.university_key,r.category,r.count,r.investment,r.feedback_fund,r.active,r.trx_date,r.trx_user,r.trx_user_serial_key);
  return table;
  void Add(string name,Type type,int length){var c=table.Columns.Add(name,type);c.AllowDBNull=false;if(type==typeof(string))c.MaxLength=length;}
 }
 public static DataTable CreateEmployees(IEnumerable<SpinOutEmployeeDataModel> rows)
 {
  var table=new DataTable(EmployeeTableName);
  Add("rpt_seq",typeof(int),-1);
  Add("serial_number",typeof(int),-1);
  Add("info_id",typeof(string),25);
  Add("employees",typeof(string),15);
  Add("count",typeof(int),-1);
  Add("active",typeof(string),1);
  Add("trx_date",typeof(string),19);
  Add("trx_user",typeof(string),12);
  Add("trx_user_serial_key",typeof(int),-1);
  foreach(var r in rows)table.Rows.Add(r.rpt_seq,r.serial_number,r.info_id,r.employees,r.count,r.active,r.trx_date,r.trx_user,r.trx_user_serial_key);
  return table;
  void Add(string name,Type type,int length){var c=table.Columns.Add(name,type);c.AllowDBNull=false;if(type==typeof(string))c.MaxLength=length;}
 }
}
