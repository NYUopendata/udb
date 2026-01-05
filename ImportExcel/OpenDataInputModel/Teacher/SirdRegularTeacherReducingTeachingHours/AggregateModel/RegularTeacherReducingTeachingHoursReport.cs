using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherReducingTeachingHours.Entity;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.SirdRegularTeacherReducingTeachingHours.AggregateModel
{
    public class RegularTeacherReducingTeachingHoursReport : AbstractReport<RegularTeacherReducingTeachingHours>
    {
        internal RegularTeacherReducingTeachingHoursReport(string dataSource, string trxDate) : base(dataSource, trxDate)
        {
        }

        public static RegularTeacherReducingTeachingHoursReport CreateNew(string dataSource, string trxDate)
          => new RegularTeacherReducingTeachingHoursReport(dataSource, trxDate);
    }
}
