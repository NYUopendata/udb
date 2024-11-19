using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHours.Entity;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherTeachingHours.AggregateModel
{
    public class RegularTeacherTeachingHoursReport : AbstractReport<RegularTeacherTeachingHours>
    {
        internal RegularTeacherTeachingHoursReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }

        public static RegularTeacherTeachingHoursReport CreateNew(string dataSource, string trxDate)
                => new RegularTeacherTeachingHoursReport(dataSource, trxDate);
    }
}
