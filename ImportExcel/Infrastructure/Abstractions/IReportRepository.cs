using System.Collections.Generic;
using System.Data;

namespace ImportExcel.Infrastructure.Abstractions
{
    public interface IReportRepository
    {
        void BulkInsertReport(DataTable dataTable);
        void BulkInsertReport<T>(IEnumerable<T> entities, string tableName) where T : class;
    }
}
