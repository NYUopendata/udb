using System;
using ImportExcel.Infrastructure;
using ImportExcel.Infrastructure.Abstractions;
using NSubstitute;
using Xunit;

namespace ImportExcel.FunctionalTests.BulkComponentTests
{
    public class BulkOperationRunnerFunctionalTests
    {
        [Fact]
        public void Execute_NullUow_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => BulkOperationRunner.Execute(null, _ => { }));
        }

        [Fact]
        public void Execute_NullAction_Throws()
        {
            var uow = Substitute.For<IUnitOfWork>();
            Assert.Throws<ArgumentNullException>(() => BulkOperationRunner.Execute(uow, null));
        }

        [Fact]
        public void Execute_Success_CommitsAndDisposes()
        {
            var repo = Substitute.For<IReportRepository>();
            var uow = Substitute.For<IUnitOfWork>();
            uow.ReportRepository.Returns(repo);

            BulkOperationRunner.Execute(uow, _ => { });

            uow.Received(1).Commit();
            uow.DidNotReceive().Rollback();
            uow.Received(1).Dispose();
        }

        [Fact]
        public void Execute_Success_PassesRepositoryToAction()
        {
            var repo = Substitute.For<IReportRepository>();
            var uow = Substitute.For<IUnitOfWork>();
            uow.ReportRepository.Returns(repo);

            IReportRepository observed = null;

            BulkOperationRunner.Execute(uow, r => observed = r);

            Assert.Same(repo, observed);
        }

        [Fact]
        public void Execute_WhenActionThrows_RollsBackAndDisposes()
        {
            var repo = Substitute.For<IReportRepository>();
            var uow = Substitute.For<IUnitOfWork>();
            uow.ReportRepository.Returns(repo);

            Assert.Throws<InvalidOperationException>(() =>
                BulkOperationRunner.Execute(uow, _ => throw new InvalidOperationException("boom")));

            uow.DidNotReceive().Commit();
            uow.Received(1).Rollback();
            uow.Received(1).Dispose();
        }

        [Fact]
        public void Execute_WhenActionThrows_RethrowsOriginalException()
        {
            var repo = Substitute.For<IReportRepository>();
            var uow = Substitute.For<IUnitOfWork>();
            uow.ReportRepository.Returns(repo);
            var expected = new InvalidOperationException("boom");

            var thrown = Assert.Throws<InvalidOperationException>(() =>
                BulkOperationRunner.Execute(uow, _ => throw expected));

            Assert.Same(expected, thrown);
        }
    }
}
