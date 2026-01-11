using System;
using ImportExcel.Infrastructure.Abstractions;

namespace ImportExcel.Infrastructure
{
    public static class BulkOperationRunner
    {
        public static void Execute(IUnitOfWork unitOfWork, Action<IReportRepository> action)
        {
            if (unitOfWork == null)
                throw new ArgumentNullException(nameof(unitOfWork));
            if (action == null)
                throw new ArgumentNullException(nameof(action));

            using (unitOfWork)
            {
                try
                {
                    action(unitOfWork.ReportRepository);
                    unitOfWork.Commit();
                }
                catch
                {
                    unitOfWork.Rollback();
                    throw;
                }
            }
        }
    }
}
