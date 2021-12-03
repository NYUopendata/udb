using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.AggregateModel
{
    public class DepartmentRegistrationRateReport: AbstractReport<DepartmentRegistrationRate>
    {
        public static DepartmentRegistrationRateReport CreateNew(string dataSource, string trxDate)
        {
            var aggregate = new DepartmentRegistrationRateReport();
            aggregate.SetDataSource(dataSource);
            aggregate.SetTrxDate(trxDate);
            return aggregate;
        }

        public void AddDataRow(DepartmentRegistrationRate entity) => _rows.Add(entity);
    }
}
