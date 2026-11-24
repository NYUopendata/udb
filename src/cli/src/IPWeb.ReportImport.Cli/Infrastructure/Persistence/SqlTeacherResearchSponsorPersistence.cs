using Dapper;
using IPWeb.ReportImport.Cli.Accounting;
using IPWeb.ReportImport.Cli.Infrastructure.Batch;
using IPWeb.ReportImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.ReportImport.Cli.Infrastructure.Persistence;

public sealed class SqlTeacherResearchSponsorPersistence(IAccountingDbContextFactory contextFactory, ISysSequenceService sequence, IReportBatchService? batch = null) : ITeacherResearchSponsorPersistence
{
    public TeacherResearchSponsorPersistenceResult Commit(TeacherResearchSponsorWritePlan plan, ImportRequest request)
    {
        if(plan.DryRun||request.DryRun||request.Target!=ReportPersistenceTarget.Mssql)
            throw new AccountingImportException([new("PersistenceTargetMismatch","MSSQL requires explicit non-preview target.",null,null)]);
        using var context=contextFactory.Create();
        ValidateSchema(context);
        // 表冊批次：已遷移時，配號前確認單一學年（年度型）與單一來源。
        var batchStart=ReportBatchScope.Prepare(batch,context,"SIRD_TEACHER_RESEARCH_SPONSOR",plan.Rows.Length,plan.Rows.Select(r=>(r.YEAR,(int?)null)),plan.Rows.Select(r=>r.DATA_SOURCE),request.SourceManifestPath);
        var keys=sequence.GetsysKey(context,"SEQ_RPT",plan.Rows.Length);
        if(keys.Length!=plan.Rows.Length) throw new AccountingImportException([new("SequenceAllocationMismatch","Sequence allocation count mismatch.",null,null)]);
        using var table=TeacherResearchSponsorDataTable.Create(plan.Rows.Select((r,i)=>r with {RESEARCH_SPONSOR_KEY=keys[i]}));
        var batchHandle=ReportBatchScope.Begin(batch,context,batchStart,table);
        context.BulkInsert(table);
        ReportBatchScope.Complete(batch,context,batchHandle,plan.Rows.Length);
        context.Commit();
        return new("mssql",plan.Rows.Length,plan.Rows.Length,null,true);
    }

    private static void ValidateSchema(IAccountingDbContext context)
    {
        using var schema=TeacherResearchSponsorDataTable.Create([]);
        var columns=context.Connection.Query<(string Name,string Type,short Length,byte Precision,byte Scale,bool Nullable,bool Identity,int CodePage,bool Computed)>("""
            SELECT c.name,t.name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,
                   COALESCE(CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')),0),c.is_computed
            FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
            WHERE c.object_id=OBJECT_ID(@TableName) AND NOT (c.name='BATCH_ID' AND t.name='bigint' AND c.is_nullable=1 AND c.is_identity=0) ORDER BY c.column_id
            """,new { TableName=schema.TableName },context.Transaction).ToArray();
        if(columns.Length!=schema.Columns.Count) throw SchemaMismatch();
        for(var i=0;i<columns.Length;i++)
        {
            var expected=schema.Columns[i];var actual=columns[i];
            var integer=expected.DataType==typeof(int);
            var unicode=expected.ColumnName is "DATA_SOURCE" or "UNIVERSITY_KEY" or "DEPARTMENT_ID" or "ISCED_ID" or "DEPARTMENT_NAME" or "PROJECT_NAME";
            if(actual.Name!=expected.ColumnName || actual.Type!=(integer?"int":unicode?"nvarchar":"varchar") ||
               actual.Length!=(integer?4:expected.MaxLength*(unicode?2:1)) || actual.Precision!=(integer?10:0) ||
               actual.Scale!=0 || actual.Nullable!=expected.AllowDBNull || actual.Identity!=(i==0) ||
               actual.CodePage!=(integer?0:950) || actual.Computed)
                throw SchemaMismatch();
        }
    }

    private static AccountingImportException SchemaMismatch() =>
        new([new("TargetSchemaMismatch","研5目標須符合20欄schema、Int32金額、既定Unicode欄位、CP950與DB-owned identity。",null,null)]);
}
