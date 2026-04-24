using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Queries;

public interface IFinancialSituationQueryService
{
    FinancialSituationExistingRecord? Find(
        IAccountingDbContext context,
        int year,
        string universityKey,
        string auditRange,
        string situation);
}
