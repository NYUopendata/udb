using System;
using System.Data;
using ImportExcel.Infrastructure.Data.SqlServer;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ImportExcel.UnitTests.Infrastructure
{
    [TestClass]
    public class SqlRepositoryValidationTests
    {
        private const string ValidButNonConnectingConnectionString = "Data Source=localhost;Initial Catalog=master;Integrated Security=True;Connect Timeout=1";

        [TestMethod]
        public void test_sqlunitofwork_ctor_blank_connection_string_throws()
        {
            Assert.ThrowsException<ArgumentException>(() => new SqlUnitOfWork(" "));
        }

        [TestMethod]
        public void test_sqlunitofwork_ctor_valid_nonconnecting_does_not_throw()
        {
            using (var uow = new SqlUnitOfWork(ValidButNonConnectingConnectionString))
            {
                // Intentionally do not touch ReportRepository / GetRepository to avoid triggering I/O.
            }
        }

        [TestMethod]
        public void test_sqlunitofwork_commit_without_use_does_not_throw()
        {
            using (var uow = new SqlUnitOfWork(ValidButNonConnectingConnectionString))
            {
                uow.Commit();
            }
        }

        [TestMethod]
        public void test_sqlreportrepository_ctor_blank_connection_string_throws()
        {
            Assert.ThrowsException<ArgumentException>(() => new SqlReportRepository(" "));
        }

        [TestMethod]
        public void test_sqlbulkrepository_ctor_blank_connection_string_throws()
        {
            Assert.ThrowsException<ArgumentException>(() => new SqlBulkRepository<DummyEntity>(" "));
        }

        [TestMethod]
        public void test_sqlbulkrepository_ctor_blank_table_name_throws()
        {
            Assert.ThrowsException<ArgumentException>(() => new SqlBulkRepository<DummyEntity>(ValidButNonConnectingConnectionString, " "));
        }

        [TestMethod]
        public void test_sqlreportrepository_bulkinsertreport_null_table_throws()
        {
            var repo = new SqlReportRepository(ValidButNonConnectingConnectionString);
            Assert.ThrowsException<ArgumentNullException>(() => repo.BulkInsertReport(null));
        }

        [TestMethod]
        public void test_sqlreportrepository_bulkinsertreport_blank_table_name_throws()
        {
            var repo = new SqlReportRepository(ValidButNonConnectingConnectionString);
            var table = new DataTable();

            Assert.ThrowsException<ArgumentException>(() => repo.BulkInsertReport(table));
        }

        [TestMethod]
        public void test_sqlbulkrepository_bulkinsertdatatable_null_table_throws()
        {
            var repo = new SqlBulkRepository<DummyEntity>(ValidButNonConnectingConnectionString, "TEST_TABLE");
            Assert.ThrowsException<ArgumentNullException>(() => repo.BulkInsert((DataTable)null));
        }

        [TestMethod]
        public void test_sqlbulkrepository_bulkinsertdatatable_blank_table_name_throws()
        {
            var repo = new SqlBulkRepository<DummyEntity>(ValidButNonConnectingConnectionString, "TEST_TABLE");
            var table = new DataTable();

            Assert.ThrowsException<ArgumentException>(() => repo.BulkInsert(table));
        }

        private sealed class DummyEntity
        {
            public int Id { get; set; }
        }
    }
}
