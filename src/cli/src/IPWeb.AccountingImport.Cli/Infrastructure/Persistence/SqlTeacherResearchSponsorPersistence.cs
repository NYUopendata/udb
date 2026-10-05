using Dapper;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;

public sealed class SqlTeacherResearchSponsorPersistence(IAccountingDbContextFactory contextFactory, ISysSequenceService sequence) : ITeacherResearchSponsorPersistence
{
    public TeacherResearchSponsorPersistenceResult Commit(TeacherResearchSponsorWritePlan plan, ImportRequest request)
    {
        if(plan.DryRun||request.DryRun||request.Target!=ReportPersistenceTarget.Mssql)
            throw new AccountingImportException([new("PersistenceTargetMismatch","MSSQL requires explicit non-preview target.",null,null)]);
        using var context=contextFactory.Create();
        var identity=context.Connection.ExecuteScalar<int>("SELECT COALESCE(COLUMNPROPERTY(OBJECT_ID(@TableName), 'RPT_SEQ', 'IsIdentity'),0)",new{TableName=TeacherResearchSponsorDataTable.TableName},context.Transaction);
        var codepages=context.Connection.Query<int>("SELECT CONVERT(int,COLLATIONPROPERTY(collation_name,'CodePage')) FROM sys.columns WHERE object_id=OBJECT_ID(@TableName) AND collation_name IS NOT NULL",new{TableName=TeacherResearchSponsorDataTable.TableName},context.Transaction).ToArray();
        if(identity!=1||codepages.Length!=15||codepages.Any(c=>c!=950))
            throw new AccountingImportException([new("TargetSchemaMismatch","Verified identity and codepage 950 text columns are required.",null,null)]);
        var keys=sequence.GetsysKey(context,"SEQ_RPT",plan.Rows.Length);
        if(keys.Length!=plan.Rows.Length) throw new AccountingImportException([new("SequenceAllocationMismatch","Sequence allocation count mismatch.",null,null)]);
        using var table=TeacherResearchSponsorDataTable.Create(plan.Rows.Select((r,i)=>r with {RESEARCH_SPONSOR_KEY=keys[i]}));
        context.BulkInsert(table);context.Commit();
        return new("mssql",plan.Rows.Length,plan.Rows.Length,null,true);
    }
}
