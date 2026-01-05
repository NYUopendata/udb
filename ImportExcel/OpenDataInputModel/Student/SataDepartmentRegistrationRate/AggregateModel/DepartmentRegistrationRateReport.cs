using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.Entity;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.AggregateModel
{
    public class DepartmentRegistrationRateReport: AbstractReport<DepartmentRegistrationRate>
    {
        internal DepartmentRegistrationRateReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }

        public static DepartmentRegistrationRateReport CreateNew(string dataSource, string trxDate)
            =>new DepartmentRegistrationRateReport(dataSource, trxDate);
    }
}
