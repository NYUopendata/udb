using System;
using System.Data;
using System.Data.SqlClient;
using ImportExcel.Infrastructure.Abstractions;
using ImportExcel.Infrastructure.Data.SqlServer;
using Xunit;

namespace ImportExcel.FunctionalTests.BulkComponentTests
{
    public class SqlBulkComponentLocalDbFunctionalTests
    {
        private const string LocalDbConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=tempdb;Integrated Security=True;Connect Timeout=2";

        [Fact(Skip = "Requires LocalDB; run manually when available.")]
        public void sqlreportrepository_bulkinsertreport_inserts_rows_when_localdb_available()
        {
            var tableName = "UT_Bulk_" + Guid.NewGuid().ToString("N");
            CreateTable(tableName);
            try
            {
                var repo = (IReportRepository)new SqlReportRepository(LocalDbConnectionString);

                var data = new DataTable { TableName = tableName };
                data.Columns.Add("Id", typeof(int));
                data.Columns.Add("Name", typeof(string));
                data.Rows.Add(1, "Alice");
                data.Rows.Add(2, DBNull.Value);

                repo.BulkInsertReport(data);

                Assert.Equal(2, CountRows(tableName));
            }
            finally
            {
                DropTable(tableName);
            }
        }

        [Fact(Skip = "Requires LocalDB; run manually when available.")]
        public void sqlunitofwork_reportrepository_commit_persists_rows_when_localdb_available()
        {
            var tableName = "UT_UoW_" + Guid.NewGuid().ToString("N");
            CreateTable(tableName);
            try
            {
                var data = new DataTable { TableName = tableName };
                data.Columns.Add("Id", typeof(int));
                data.Columns.Add("Name", typeof(string));
                data.Rows.Add(1, "Committed");

                using (var uow = new SqlUnitOfWork(LocalDbConnectionString))
                {
                    uow.ReportRepository.BulkInsertReport(data);
                    uow.Commit();
                }

                Assert.Equal(1, CountRows(tableName));
            }
            finally
            {
                DropTable(tableName);
            }
        }

        [Fact(Skip = "Requires LocalDB; run manually when available.")]
        public void sqlunitofwork_reportrepository_rollback_discards_rows_when_localdb_available()
        {
            var tableName = "UT_UoW_RB_" + Guid.NewGuid().ToString("N");
            CreateTable(tableName);
            try
            {
                var data = new DataTable { TableName = tableName };
                data.Columns.Add("Id", typeof(int));
                data.Columns.Add("Name", typeof(string));
                data.Rows.Add(1, "RolledBack");

                using (var uow = new SqlUnitOfWork(LocalDbConnectionString))
                {
                    uow.ReportRepository.BulkInsertReport(data);
                    uow.Rollback();
                }

                Assert.Equal(0, CountRows(tableName));
            }
            finally
            {
                DropTable(tableName);
            }
        }

        private static void CreateTable(string tableName)
        {
            using (var conn = new SqlConnection(LocalDbConnectionString))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                cmd.CommandText = $@"CREATE TABLE [dbo].[{tableName}] (
    [Id] INT NOT NULL,
    [Name] NVARCHAR(100) NULL
)";
                cmd.ExecuteNonQuery();
            }
        }

        private static void DropTable(string tableName)
        {
            using (var conn = new SqlConnection(LocalDbConnectionString))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                cmd.CommandText = $@"IF OBJECT_ID(N'[dbo].[{tableName}]', N'U') IS NOT NULL DROP TABLE [dbo].[{tableName}]";
                cmd.ExecuteNonQuery();
            }
        }

        private static int CountRows(string tableName)
        {
            using (var conn = new SqlConnection(LocalDbConnectionString))
            using (var cmd = conn.CreateCommand())
            {
                conn.Open();
                cmd.CommandText = $@"SELECT COUNT(1) FROM [dbo].[{tableName}]";
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
