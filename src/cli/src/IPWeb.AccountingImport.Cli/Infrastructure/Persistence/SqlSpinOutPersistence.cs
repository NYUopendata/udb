using System.Data;
using Dapper;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public sealed class SqlSpinOutPersistence(IAccountingDbContextFactory contextFactory) : ISpinOutPersistence
{
 public SpinOutPersistenceResult Commit(SpinOutWritePlan plan,ImportRequest request)
 {
  if(plan.DryRun||request.DryRun||request.Target!=ReportPersistenceTarget.Mssql)throw new AccountingImportException([new("PersistenceTargetMismatch","MSSQL requires explicit non-preview target.",null,null)]);
  using var context=contextFactory.Create();using var main=SpinOutDataTable.CreateMain(plan.Main);using var employees=SpinOutDataTable.CreateEmployees(plan.Employees);
  foreach(var table in new[]{main,employees})
  {
   var columns=context.Connection.Query<(string Name,string Type,short Length,byte Precision,byte Scale,bool Nullable,bool Identity,int CodePage)>("""
    SELECT c.name,t.name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,
           COALESCE(CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')),0)
    FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
    WHERE c.object_id=OBJECT_ID(@TableName) ORDER BY c.column_id
    """,new{TableName=table.TableName},context.Transaction).ToArray();
   if(columns.Length!=table.Columns.Count)Mismatch();
   for(int i=0;i<columns.Length;i++)
   {
    var expected=table.Columns[i];var actual=columns[i];var type=expected.DataType==typeof(int)?"int":expected.DataType==typeof(decimal)?"decimal":"varchar";
    if(actual.Name!=expected.ColumnName||actual.Type!=type||actual.Nullable||actual.Identity!=(i==0)||
       (type=="varchar"&&(actual.Length!=expected.MaxLength||actual.CodePage!=950))||
       (type=="decimal"&&(actual.Precision!=15||actual.Scale!=2)))Mismatch();
   }
  }
  context.BulkInsert(main);context.BulkInsert(employees);context.Commit();
  var count=plan.Main.Length+plan.Employees.Length;return new("mssql",count,count,null,true);
  static void Mismatch()=>throw new AccountingImportException([new("TargetSchemaMismatch","研6／研7共用目標須符合14/9欄ERD、decimal(15,2)、CP950及DB-owned identity。",null,null)]);
 }
}
