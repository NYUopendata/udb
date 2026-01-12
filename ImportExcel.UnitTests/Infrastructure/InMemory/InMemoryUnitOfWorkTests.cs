using ImportExcel.UnitTests.TestData;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ImportExcel.UnitTests.Infrastructure.InMemory
{
    [TestClass]
    public class InMemoryUnitOfWorkTests
    {
        [TestMethod]
        public void test_inmemoryunitofwork_commit_persists_tables()
        {
            var unitOfWork = new InMemoryUnitOfWork();
            var table = ReportDataTableBuilder.CreateSingleColumn("TEST_TABLE", "COL1", typeof(int), 1);

            unitOfWork.ReportRepository.BulkInsertReport(table);
            unitOfWork.Commit();

            Assert.AreEqual(1, unitOfWork.CommittedTables.Count);
            Assert.AreEqual("TEST_TABLE", unitOfWork.CommittedTables[0].TableName);
        }

        [TestMethod]
        public void test_inmemoryunitofwork_rollback_discards_tables()
        {
            var unitOfWork = new InMemoryUnitOfWork();
            var table = ReportDataTableBuilder.CreateSingleColumn("TEST_TABLE", "COL1", typeof(int), 1);

            unitOfWork.ReportRepository.BulkInsertReport(table);
            unitOfWork.Rollback();

            Assert.AreEqual(0, unitOfWork.CommittedTables.Count);
            Assert.AreEqual(0, unitOfWork.PendingTables.Count);
        }

        [TestMethod]
        public void test_inmemoryunitofwork_without_commit_does_not_persist()
        {
            var unitOfWork = new InMemoryUnitOfWork();
            var table = ReportDataTableBuilder.CreateSingleColumn("TEST_TABLE", "COL1", typeof(int), 1);

            unitOfWork.ReportRepository.BulkInsertReport(table);

            Assert.AreEqual(0, unitOfWork.CommittedTables.Count);
            Assert.AreEqual(1, unitOfWork.PendingTables.Count);
        }

    }
}
