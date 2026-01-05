using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.SirdWorkingAfterRetirement.Entity;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherSN.Entity;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.StatTeacherSN.AggregateModel
{
    public class StatTeacherSerialNumberReport : AbstractReport<StatTeacherSerialNumber>
    {
        public StatTeacherSerialNumberReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }
    }
}