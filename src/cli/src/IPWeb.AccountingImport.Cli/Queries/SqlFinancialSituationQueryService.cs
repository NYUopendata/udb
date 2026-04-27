using Dapper;
using IPWeb.AccountingImport.Cli.Infrastructure.Database;
using IPWeb.AccountingImport.Contracts.Accounting;

namespace IPWeb.AccountingImport.Cli.Queries;

public sealed class SqlFinancialSituationQueryService : IFinancialSituationQueryService
{
    private const string FindSql = """
        SELECT
            FINANCIAL_SITUATION_KEY AS FinancialSituationKey,
            FINANCIAL_SITUATION_SERIAL_KEY AS SerialKey,
            RPT_SEQ AS RptSeq,
            [YEAR] AS [Year],
            DATA_SOURCE AS DataSource,
            UNIVERSITY_KEY AS UniversityKey,
            AUDIT_RANGE AS AuditRange,
            SITUATION AS Situation,
            FACTOR AS Factor,
            [COUNT] AS [Count],
            RESULT AS Result,
            COMMENT AS Comment,
            HAVE_DATA AS HaveData,
            ACTIVE AS Active,
            CONVERT(varchar(19), TRX_DATE, 111) + ' ' + CONVERT(varchar(8), TRX_DATE, 108) AS TrxDate,
            TRX_USER_KEY AS TrxUserKey,
            TRX_USER_SERIAL_KEY AS TrxUserSerialKey
        FROM dbo.ACCOUNTING_FINANCIAL_SITUATION
        WHERE [YEAR] = @Year
          AND UNIVERSITY_KEY = @UniversityKey
          AND ACTIVE = 'N';
        """;

    public IReadOnlyList<FinancialSituationExistingRecord> FindByYearAndUniversity(
        IAccountingDbContext context,
        int year,
        string universityKey)
        => context.Connection.Query<FinancialSituationExistingRecord>(
            FindSql,
            new { Year = year, UniversityKey = universityKey },
            transaction: context.Transaction).AsList();
}
