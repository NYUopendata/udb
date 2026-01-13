using System;
using ImportExcel.Infrastructure;
using ImportExcel.Infrastructure.Abstractions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;

namespace ImportExcel.UnitTests.Infrastructure
{
    [TestClass]
    public class BulkOperationRunnerTests
    {
        [TestMethod]
        public void test_bulkoperationrunner_null_uow_throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => BulkOperationRunner.Execute(null, _ => { }));
        }

        [TestMethod]
        public void test_bulkoperationrunner_null_action_throws()
        {
            var unitOfWork = Substitute.For<IUnitOfWork>();
            Assert.ThrowsException<ArgumentNullException>(() => BulkOperationRunner.Execute(unitOfWork, null));
        }
    }
}
