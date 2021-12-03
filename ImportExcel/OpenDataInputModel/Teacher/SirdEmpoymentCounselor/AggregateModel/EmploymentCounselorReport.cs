using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.AggregateModel
{
    public class EmploymentCounselorReport:AbstractReport<EmploymentCounselor>
    {
        public static EmploymentCounselorReport CreateNew(string dataSource,string trxDate)
        {
            var aggregate = new EmploymentCounselorReport();
            aggregate.SetDataSource(dataSource);
            aggregate.SetTrxDate(trxDate);
            return aggregate;
        }

        public void AddDataRow(EmploymentCounselor entity) => _rows.Add(entity);
    }
}
