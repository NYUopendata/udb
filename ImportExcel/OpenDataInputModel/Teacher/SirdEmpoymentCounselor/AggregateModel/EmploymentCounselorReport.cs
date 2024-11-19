using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.Entity;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.AggregateModel
{
    public class EmploymentCounselorReport:AbstractReport<EmploymentCounselor>
    {
        internal EmploymentCounselorReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }

        public static EmploymentCounselorReport CreateNew(string dataSource, string trxDate)
            => new EmploymentCounselorReport(dataSource, trxDate);
    }
}
