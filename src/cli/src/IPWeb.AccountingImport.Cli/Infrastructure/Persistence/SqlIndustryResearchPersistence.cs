using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;
using IPWeb.AccountingImport.Contracts.Research;
namespace IPWeb.AccountingImport.Cli.Infrastructure.Persistence;
public sealed class SqlIndustryResearchPersistence(IAccountingDbContextFactory contextFactory, ISysSequenceService sequence) : IIndustryResearchPersistence
{
    public IndustryResearchPersistenceResult Commit(IndustryResearchWritePlan plan, ImportRequest request)
    {
        using var context=contextFactory.Create();
        var keys=sequence.GetsysKey(context,"SEQ_RPT",plan.Rows.Count);
        var rows=plan.Rows.Select((r,i)=>r with { RESEARCH_PROJECT_KEY=keys[i] });
        using var table=IndustryResearchDataTable.Create(rows);
        context.BulkInsert(table);
        context.Commit();
        return new("mssql",IndustryResearchDataTable.TableName,plan.Rows.Count,plan.Rows.Count,null,true);
    }
}
