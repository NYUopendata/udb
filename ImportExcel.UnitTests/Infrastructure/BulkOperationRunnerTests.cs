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

        [TestMethod]
        public void test_bulkoperationrunner_success_commits()
        {
            var unitOfWork = Substitute.For<IUnitOfWork>();
            var repository = Substitute.For<IReportRepository>();
            unitOfWork.ReportRepository.Returns(repository);

            BulkOperationRunner.Execute(unitOfWork, _ => { });

            unitOfWork.Received(1).Commit();
            unitOfWork.DidNotReceive().Rollback();
        }

        [TestMethod]
        public void test_bulkoperationrunner_exception_rollbacks_and_rethrows()
        {
            var unitOfWork = Substitute.For<IUnitOfWork>();
            var repository = Substitute.For<IReportRepository>();
            unitOfWork.ReportRepository.Returns(repository);

            Assert.ThrowsException<InvalidOperationException>(() =>
                BulkOperationRunner.Execute(unitOfWork, _ => throw new InvalidOperationException("boom")));

            unitOfWork.Received(1).Rollback();
            unitOfWork.DidNotReceive().Commit();
        }
    }
}
