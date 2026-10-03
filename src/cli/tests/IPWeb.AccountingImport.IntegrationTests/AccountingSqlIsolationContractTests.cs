using System.Reflection;

namespace IPWeb.AccountingImport.IntegrationTests;

/// <summary>Technical guard for the accounting SQL regression suite's isolation gateway.</summary>
public sealed class AccountingSqlIsolationContractTests
{
    [Theory]
    [InlineData(typeof(RelatedRatioRollbackSqlTests))]
    [InlineData(typeof(PrivateAllIncomesRollbackSqlTests))]
    [InlineData(typeof(PrivateCurrentExpenditureRollbackSqlTests))]
    [InlineData(typeof(PrivateCapitalExpenditureRollbackSqlTests))]
    [InlineData(typeof(FinancialSituationDateSqlTests))]
    [InlineData(typeof(FinancialSituationMixedSqlTests))]
    [InlineData(typeof(FinancialSituationCapacitySqlTests))]
    [InlineData(typeof(FinancialIdentitySchemaSqlTests))]
    public void Sql_regressions_use_the_owned_database_opt_in(Type suite)
    {
        var facts = suite.GetMethods().Select(m => m.GetCustomAttribute<FactAttribute>()).OfType<FactAttribute>().ToArray();
        Assert.NotEmpty(facts);
        Assert.All(facts, fact => Assert.True(fact is LocalSqlFactAttribute or LocalSqlTheoryAttribute));
    }
}
