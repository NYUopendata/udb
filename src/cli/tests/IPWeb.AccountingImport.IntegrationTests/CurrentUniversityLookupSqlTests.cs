using System.Data;
using System.Diagnostics.CodeAnalysis;
using Dapper;
using IPWeb.AccountingImport.Cli.Accounting;
using IPWeb.AccountingImport.Cli.Queries;
using IPWeb.AccountingImport.Contracts.Accounting;
using Microsoft.Data.SqlClient;

namespace IPWeb.AccountingImport.IntegrationTests;

public sealed class CurrentUniversityLookupSqlTests
{
    [LocalUniversitySqlFact]
    public void Formal_key_and_current_school_boundaries_hold_in_a_rolled_back_transaction()
    {
        var value = Environment.GetEnvironmentVariable("IPWEB_UNIVERSITY_TEST_CONNECTION")!;
        var settings = new SqlConnectionStringBuilder(value);
        Assert.Equal("127.0.0.1,14335", settings.DataSource);
        Assert.StartsWith("IPWEB_STUDENT_REAL_", settings.InitialCatalog);
        using var connection = new SqlConnection(value);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        try
        {
            var service = new DapperUniversityQueryService(new Factory(connection, transaction));
            Assert.Equal("00001820B2E6", service.GetUniversityKey("0007")?.UNIVERSITY_KEY);
            Assert.Equal(0, connection.ExecuteScalar<int>("SELECT COUNT(*) FROM SYS_B_UNIVERSITY WHERE UNIVERSITY_ID='Z901'", transaction: transaction));
            void Execute(string sql) => connection.Execute(sql, transaction: transaction);
            Execute("""
                INSERT INTO SYS_B_UNIVERSITY
                (UNIVERSITY_KEY, UNIVERSITY_SERIAL_KEY, UNIVERSITY_ID, UNIVERSITY_NAME,
                 UNIVERSITY_TYPE, UNIVERSITY_KIND, ACTIVE, TRX_DATE, TRX_USER_KEY, TRX_USER_SERIAL_KEY, IS_OLD)
                VALUES ('TESTNEW00001',1,'Z901',N'Lookup fixture','Reg','Public','Y','2026/10/02','Robot',1,'N'),
                       ('TESTOLD00001',1,'Z901',N'Historical fixture','Reg','Public','Y','2026/10/02','Robot',1,'Y');
                INSERT INTO OPENDATA_B_SBRD_UNIVERSITY_MTL
                (UNIVERSITY_KEY, UNIVERSITY_GROUP_KEY, BUILD_TYPE, UNIVERSITY_TYPE, STAT_UNIVERSITY_ID,
                 UNIVERSITY_CHT_NAME, UNIVERSITY_STATE, ACTIVE, IS_OLD)
                VALUES ('TESTNEW00001','TESTNEW00001','Public','Reg','Z901','Fixture',' Current ','Y','N'),
                       ('TESTNEW00001','TESTNEW00001','Public','Reg','Z901','Fixture','CURRENT','Y','N');
                """);
            Assert.Equal("TESTNEW00001", service.GetUniversityKey("Z901")?.UNIVERSITY_KEY);
            Execute("UPDATE OPENDATA_B_SBRD_UNIVERSITY_MTL SET UNIVERSITY_STATE='Closed' WHERE STAT_UNIVERSITY_ID='Z901'");
            Assert.Null(service.GetUniversityKey("Z901"));
            Execute("UPDATE OPENDATA_B_SBRD_UNIVERSITY_MTL SET UNIVERSITY_STATE='Current' WHERE STAT_UNIVERSITY_ID='Z901'");
            Execute("UPDATE SYS_B_UNIVERSITY SET ACTIVE='N' WHERE UNIVERSITY_KEY='TESTNEW00001'");
            Assert.Null(service.GetUniversityKey("Z901"));
            Execute("UPDATE SYS_B_UNIVERSITY SET ACTIVE='Y', IS_OLD='Y' WHERE UNIVERSITY_KEY='TESTNEW00001'");
            Assert.Null(service.GetUniversityKey("Z901"));
            Execute("UPDATE SYS_B_UNIVERSITY SET IS_OLD=NULL WHERE UNIVERSITY_KEY='TESTNEW00001'");
            Assert.Equal("TESTNEW00001", service.GetUniversityKey("Z901")?.UNIVERSITY_KEY);
            Execute("UPDATE SYS_B_UNIVERSITY SET IS_OLD='N' WHERE UNIVERSITY_KEY='TESTOLD00001'");
            Assert.Throws<InvalidOperationException>(() => service.GetUniversityKey("Z901"));
            var issue = Assert.Single(Assert.Throws<AccountingImportException>(() =>
                new LegacyUniversityKeyResolver(service).Resolve("Z901", 17)).Issues);
            Assert.Equal("UniversityLookupUnavailable", issue.Code);
            Execute("DELETE FROM OPENDATA_B_SBRD_UNIVERSITY_MTL WHERE STAT_UNIVERSITY_ID='Z901'");
            Assert.Null(service.GetUniversityKey("Z901"));
            Assert.Null(service.GetUniversityKey("ZZZZ"));
        }
        finally
        {
            transaction.Rollback();
        }
        Assert.Equal(0, connection.ExecuteScalar<int>("SELECT COUNT(*) FROM SYS_B_UNIVERSITY WHERE UNIVERSITY_ID='Z901'"));
        Assert.Equal(0, connection.ExecuteScalar<int>("SELECT COUNT(*) FROM OPENDATA_B_SBRD_UNIVERSITY_MTL WHERE STAT_UNIVERSITY_ID='Z901'"));
    }

    private sealed class Factory(SqlConnection connection, SqlTransaction transaction) : IDbConnectionFactory
    {
        public IDbConnection CreateConnection() => new BorrowedConnection(connection, transaction);
    }

    private sealed class BorrowedConnection(SqlConnection connection, SqlTransaction transaction) : IDbConnection
    {
        [AllowNull] public string ConnectionString { get => connection.ConnectionString; set => throw new NotSupportedException(); }
        public int ConnectionTimeout => connection.ConnectionTimeout;
        public string Database => connection.Database;
        public ConnectionState State => connection.State;
        public IDbTransaction BeginTransaction() => throw new NotSupportedException();
        public IDbTransaction BeginTransaction(IsolationLevel level) => throw new NotSupportedException();
        public void ChangeDatabase(string databaseName) => throw new NotSupportedException();
        public void Close() { }
        public void Dispose() { }
        public void Open() => throw new NotSupportedException();
        public IDbCommand CreateCommand()
        {
            var command = connection.CreateCommand();
            command.Transaction = transaction;
            return command;
        }
    }
}

public sealed class LocalUniversitySqlFactAttribute : FactAttribute
{
    public LocalUniversitySqlFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("IPWEB_UNIVERSITY_TEST_CONNECTION")))
            Skip = "Requires the isolated formal-reference container via IPWEB_UNIVERSITY_TEST_CONNECTION.";
    }
}
