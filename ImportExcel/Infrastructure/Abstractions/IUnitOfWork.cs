using System;

namespace ImportExcel.Infrastructure.Abstractions
{
    public interface IUnitOfWork : IDisposable
    {
        IReportRepository ReportRepository { get; }
        IBulkRepository<T> GetRepository<T>() where T : class;
        void Commit();
        void Rollback();
    }
}
