using Dapper;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public sealed class SqlIndustryResearchPersistence(IAccountingDbContextFactory contextFactory, ISysSequenceService sequence) : IIndustryResearchPersistence
{
    public IndustryResearchPersistenceResult Commit(IndustryResearchWritePlan plan, ImportRequest request)
    {
        if(plan.DryRun || request.DryRun || request.Target!=ReportPersistenceTarget.Mssql)
            throw new AccountingImportException([new("PersistenceTargetMismatch","MSSQL requires explicit non-preview target.",null,null)]);
        using var context=contextFactory.Create();
        ValidateSchema(context);
        var keys=sequence.GetsysKey(context,"SEQ_RPT",plan.Rows.Count);
        var rows=plan.Rows.Select((r,i)=>r with { RESEARCH_PROJECT_KEY=keys[i] });
        using var table=IndustryResearchDataTable.Create(rows);
        context.BulkInsert(table);
        context.Commit();
        return new("mssql",IndustryResearchDataTable.TableName,plan.Rows.Count,plan.Rows.Count,null,true);
    }

    private static void ValidateSchema(IAccountingDbContext context)
    {
        using var schema=IndustryResearchDataTable.Create([]);
        var columns=context.Connection.Query<(string Name,string Type,short Length,byte Precision,byte Scale,bool Nullable,bool Identity,int CodePage,bool Computed)>("""
            SELECT c.name,t.name,c.max_length,c.precision,c.scale,c.is_nullable,c.is_identity,
                   COALESCE(CONVERT(int,COLLATIONPROPERTY(c.collation_name,'CodePage')),0),c.is_computed
            FROM sys.columns c JOIN sys.types t ON c.user_type_id=t.user_type_id
            WHERE c.object_id=OBJECT_ID(@TableName) ORDER BY c.column_id
            """,new { TableName=schema.TableName },context.Transaction).ToArray();
        if(columns.Length!=schema.Columns.Count) throw SchemaMismatch();
        for(var i=0;i<columns.Length;i++)
        {
            var expected=schema.Columns[i];var actual=columns[i];
            var integer=expected.DataType==typeof(int);
            var amount=expected.DataType==typeof(decimal);
            if(actual.Name!=expected.ColumnName || actual.Type!=(integer?"int":amount?"decimal":"varchar") ||
               actual.Length!=(integer?4:amount?9:expected.MaxLength) || actual.Precision!=(integer?10:amount?12:0) ||
               actual.Scale!=0 || actual.Nullable!=expected.AllowDBNull || actual.Identity!=(i==0) ||
               actual.CodePage!=(integer||amount?0:950) || actual.Computed)
                throw SchemaMismatch();
        }
    }

    private static AccountingImportException SchemaMismatch() =>
        new([new("TargetSchemaMismatch","研1目標須符合15欄schema、decimal(12,0)、CP950與DB-owned identity。",null,null)]);
}
