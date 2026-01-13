using System.Collections.Generic;
using System.Data;

namespace ImportExcel.Infrastructure.Abstractions
{
    public interface IBulkRepository<T> where T : class
    {
        void BulkInsert(IEnumerable<T> entities);
        void BulkInsert(DataTable dataTable);
    }
}
