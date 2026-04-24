using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Queries;

public interface IFinancialSituationQueryService
{
    /// <summary>
    /// 以 (YEAR, UNIVERSITY_KEY) 為存在性判斷鍵，回傳該學校該年度所有 ACTIVE='Y' 的既有資料。
    /// 若回傳空集合表示無既有資料（INSERT 模式），否則為 UPDATE 模式。
    /// </summary>
    IReadOnlyList<FinancialSituationExistingRecord> FindByYearAndUniversity(
        IAccountingDbContext context,
        int year,
        string universityKey);
}
