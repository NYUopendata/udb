using Dapper;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;
public sealed class SqlResearchAuthorizationPersistence(IAccountingDbContextFactory contextFactory, ISysSequenceService sequence, IReportBatchService? batch = null) : IResearchAuthorizationPersistence
{
 public ResearchAuthorizationPersistenceResult Commit(ResearchAuthorizationWritePlan plan,ImportRequest request)
 {
  if(plan.DryRun||request.DryRun||request.Target!=ReportPersistenceTarget.Mssql)
   throw Failure("PersistenceTargetMismatch","MSSQL requires explicit non-preview target.");
  using var context=contextFactory.Create();using var schema=ResearchAuthorizationDataTable.Create([]);
  var columns=context.Connection.Query<(string Name,string Type,short Length,byte Precision,byte Scale,bool Nullable,bool Identity,int CodePage)>("""
   SELECT c.name,t.name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,
          COALESCE(CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')),0)
   FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
   WHERE c.object_id=OBJECT_ID(@TableName) AND NOT (c.name='BATCH_ID' AND t.name='bigint' AND c.is_nullable=1 AND c.is_identity=0) ORDER BY c.column_id
   """,new{TableName=schema.TableName},context.Transaction).ToArray();
  if(columns.Length!=schema.Columns.Count)throw Failure("TargetSchemaMismatch","研3目標必須符合15欄ERD、CP950及DB-owned identity。");
  for(int i=0;i<columns.Length;i++)
  {
   var expected=schema.Columns[i];var actual=columns[i];var integer=expected.DataType==typeof(int);
   if(actual.Name!=expected.ColumnName||actual.Type!=(integer?"int":"varchar")||actual.Nullable!=expected.AllowDBNull||actual.Identity!=(i==0)||
      actual.Length!=(integer?4:expected.MaxLength)||actual.Precision!=(integer?10:0)||actual.Scale!=0||actual.CodePage!=(integer?0:950))
    throw Failure("TargetSchemaMismatch","研3目標必須符合15欄ERD、CP950及DB-owned identity。");
  }
  var current=context.Connection.ExecuteScalar<int?>($"SELECT CAST(NOW_VALUE AS int) FROM {DapperSysSequenceService.TableFor(sequence)} WITH (UPDLOCK, ROWLOCK) WHERE ID = @SeqId",new{SeqId="SEQ_RPT"},context.Transaction);
  if(current is null)throw Failure("SequenceMissing","SEQ_RPT is required.");
  if(current.Value<0)throw Failure("InvalidSequence","SEQ_RPT must be nonnegative.");
  if(plan.Rows.Length>int.MaxValue-current.Value)throw Failure("SequenceExhausted","SEQ_RPT cannot allocate this batch within Int32.");
  // 表冊批次：已遷移時，配號前確認單一學年（年度型）與單一來源。
  var batchStart=ReportBatchScope.Prepare(batch,context,"SIRD_RESEARCH_AUTHORIZATION_STATISTICS",plan.Rows.Length,plan.Rows.Select(r=>(r.YEAR,(int?)null)),plan.Rows.Select(r=>r.DATA_SOURCE),request.SourceManifestPath);
  var keys=sequence.GetsysKey(context,"SEQ_RPT",plan.Rows.Length);
  if(keys.Length!=plan.Rows.Length)throw Failure("SequenceAllocationMismatch","Sequence allocation count mismatch.");
  using var table=ResearchAuthorizationDataTable.Create(plan.Rows.Select((row,i)=>row with{RESEARCH_AUTH_KEY=keys[i]}));
  var batchHandle=ReportBatchScope.Begin(batch,context,batchStart,table);
  context.BulkInsert(table);
  ReportBatchScope.Complete(batch,context,batchHandle,plan.Rows.Length);
  context.Commit();
  return new("mssql",plan.Rows.Length,plan.Rows.Length,null,true);
 }
 private static AccountingImportException Failure(string code,string message)=>new([new(code,message,null,null)]);
}
