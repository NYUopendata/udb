using System;
using System.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace ImportExcel.UnitTests.Infrastructure.InMemory
{
    [TestClass]
    public class InMemoryDataWriterTests
    {
        [TestMethod]
        public void test_inmemorydatawriter_null_datatable_throws()
        {
            var writer = new InMemoryDataWriter(new InMemoryUnitOfWorkState());
            Assert.ThrowsException<ArgumentNullException>(() => writer.BulkInsertReport(null));
        }

        [TestMethod]
        public void test_inmemorydatawriter_missing_tablename_throws()
        {
            var writer = new InMemoryDataWriter(new InMemoryUnitOfWorkState());
            var table = new DataTable();

            Assert.ThrowsException<ArgumentException>(() => writer.BulkInsertReport(table));
        }
    }
}
