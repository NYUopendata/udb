using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.SirdWorkingAfterRetirement.Entity;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdWorkingAfterRetirement.AggregateModel
{
    public class WorkingAfterRetirementReport : AbstractReport<WorkingAfterRetirement>
    {
        public WorkingAfterRetirementReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }
    }
}
